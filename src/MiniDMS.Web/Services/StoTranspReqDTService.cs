using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm StoTranspReqDT — port 1:1 StoTranspReqDTController.Search (strWhereClause_Sto_TranspReq_DongThung).</summary>
public class StoTranspReqDTSearchFilter
{
    public string? TranspReqNo { get; set; } // LIKE
    public string? VIN { get; set; } // LIKE
    public string? TranspReqDtlStatus { get; set; } // ==
    public string? RefOrdNo { get; set; } // IN (comma-separated StoRearCBNo)
    public string? TransporterCode { get; set; } // IN (comma-separated)
    public string? TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.StorageRearrCB; // IN
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoTranspReqDTDtlInput
{
    public string VIN { get; set; } = "";
    public string RefOrdNo { get; set; } = ""; // StoRearCBNo
    public string? StorageCodeFrom { get; set; }
    public string? StorageCodeTo { get; set; }
    public DateTime? ExpectedStartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public string? SCDLoaiThung { get; set; }
    public string? TypeCB { get; set; }
}

public class StoTranspReqDTCreateReq
{
    public string? TranspReqNo { get; set; }
    public string DealerCode { get; set; } = "HTCVN";
    public string TransporterCode { get; set; } = "";
    public string? TransporterName { get; set; }
    public string? TransportContractNo { get; set; }
    public string? FDealerCode { get; set; } = "HTCVN";
    public string? Remark { get; set; }
    public List<StoTranspReqDTDtlInput> Details { get; set; } = [];
}

public interface IStoTranspReqDTService
{
    Task<PagedResult<StoTranspReq>> SearchAsync(StoTranspReqDTSearchFilter filter);
    Task<StoTranspReq?> GetByIdAsync(int id);
    Task<StoTranspReq?> GetByTranspReqNoAsync(string transpReqNo);
    Task<string> GetSeqAsync();
    Task<StoTranspReq> CreateHQAsync(StoTranspReqDTCreateReq req, string user);
    Task<StoTranspReq> ApproveHQAsync(string transpReqNo, string user);
    Task<StoTranspReq> RejectHQAsync(string transpReqNo, string user);
    Task DeleteDtlHQAsync(string transpReqNo, string vin, string user);
    Task<StoTranspReqLoadForBBGNRes> LoadForBBGNHQAsync(string transpReqNo, string vin);
    Task<byte[]> ExportExcelAsync(StoTranspReqDTSearchFilter filter);
}

public class StoTranspReqDTService(AppDbContext db) : IStoTranspReqDTService
{
    static StoTranspReqDTService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<StoTranspReq>> SearchAsync(StoTranspReqDTSearchFilter f)
    {
        var q = db.StoTranspReqs.AsNoTracking().Include(x => x.Details).AsQueryable();

        var ttRaw = string.IsNullOrWhiteSpace(f.TranspReqType)
            ? StoTranspReqConst.TranspReqType.StorageRearrCB
            : f.TranspReqType.Trim();
        var ttList = ttRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (ttList.Length > 0 && !ttRaw.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            q = q.Where(x => ttList.Contains(x.TranspReqType));

        if (!string.IsNullOrWhiteSpace(f.TranspReqNo))
        {
            var pat = $"%{f.TranspReqNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TranspReqNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim().ToUpper()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.TranspReqDtlStatus))
        {
            var st = f.TranspReqDtlStatus.Trim();
            q = q.Where(x => x.Details.Any(d => d.TranspReqDtlStatus == st));
        }
        if (!string.IsNullOrWhiteSpace(f.RefOrdNo))
        {
            var refs = f.RefOrdNo.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (refs.Length > 0) q = q.Where(x => x.Details.Any(d => refs.Contains(d.RefOrdNo)));
        }
        if (!string.IsNullOrWhiteSpace(f.TransporterCode))
        {
            var codes = f.TransporterCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (codes.Length > 0) q = q.Where(x => codes.Contains(x.TransporterCode));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<StoTranspReq>(items, total, pageIndex, pageSize);
    }

    public Task<StoTranspReq?> GetByIdAsync(int id)
        => db.StoTranspReqs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == id && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB);

    public Task<StoTranspReq?> GetByTranspReqNoAsync(string transpReqNo)
    {
        var key = transpReqNo.Trim();
        return db.StoTranspReqs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}VTDT";
        var existing = await db.StoTranspReqs.AsNoTracking()
            .Where(x => EF.Functions.Like(x.TranspReqNo, $"{prefix}%"))
            .Select(x => x.TranspReqNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<StoTranspReq> CreateHQAsync(StoTranspReqDTCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidJson", "Dữ liệu đầu vào StoTranspReqDT không hợp lệ.");

        var transpReqNo = (req.TranspReqNo ?? "").Trim();
        var transporterCode = (req.TransporterCode ?? "").Trim();
        var dealerCode = string.IsNullOrWhiteSpace(req.DealerCode) ? "HTCVN" : req.DealerCode.Trim();

        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTranspReqNo", "Số YCVT đóng thùng (TranspReqNo) không được rỗng.");
        if (string.IsNullOrWhiteSpace(transporterCode))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTransporterCode", "Đơn vị vận tải (TransporterCode) không được rỗng.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidDetail", "Danh sách chi tiết xe đóng thùng không được rỗng.");

        if (await db.StoTranspReqs.AnyAsync(x => x.TranspReqNo == transpReqNo))
            throw new CarDomainException("ErridNDMSSales.Sto_RearrangeTranspReq_Create_CheckOnDB_Master", $"Số YCVT '{transpReqNo}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var seenVins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var details = new List<StoTranspReqDtl>();

        foreach (var item in req.Details)
        {
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
            var refOrdNo = (item.RefOrdNo ?? "").Trim();

            if (string.IsNullOrWhiteSpace(vin))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidVIN", "VIN không được rỗng.");
            if (string.IsNullOrWhiteSpace(refOrdNo))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidRefOrdNo", $"Số lệnh điều chuyển đóng thùng (RefOrdNo) cho VIN '{vin}' không được rỗng.");
            if (!seenVins.Add(vin))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_InvalidVINDuplicate", $"VIN '{vin}' bị trùng lặp trong YCVT đóng thùng.");

            var cbRearDtl = await db.StoRearrangeCBDetails.AsNoTracking()
                .FirstOrDefaultAsync(r => r.StoRearCBNo == refOrdNo && r.VIN == vin);
            if (cbRearDtl == null || cbRearDtl.RearCBDtlStatus != StoRearrangeCBConst.Status.Approved)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_RearCBStatusNotMatched", $"Lệnh điều chuyển đóng thùng '{refOrdNo}' (VIN '{vin}') chưa tồn tại hoặc chưa ở trạng thái duyệt (A).", 409);

            var activeDup = await db.StoTranspReqDetails.AsNoTracking().AnyAsync(d =>
                d.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB
                && d.RefOrdNo == refOrdNo
                && d.VIN == vin
                && (d.TranspReqDtlStatus == StoTranspReqConst.Status.Pending || d.TranspReqDtlStatus == StoTranspReqConst.Status.Approved || d.TranspReqDtlStatus == StoTranspReqConst.Status.Finished));
            if (activeDup)
                throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Create_FinishedOther", $"VIN '{vin}' với lệnh '{refOrdNo}' đã có YCVT đóng thùng đang hiệu lực.", 409);

            var vinEntity = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);

            details.Add(new StoTranspReqDtl
            {
                TranspReqNo = transpReqNo,
                TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrCB,
                RefOrdNo = refOrdNo,
                StoRearCBNo = refOrdNo,
                VIN = vin,
                CarId = null,
                SpecDescription = cbRearDtl?.SpecDescription,
                AC_SpecDescription = cbRearDtl?.AC_SpecDescription,
                SerialNo = cbRearDtl?.SerialNo ?? vinEntity?.SerialNo,
                CVEngineNo = cbRearDtl?.EngineNo ?? vinEntity?.EngineNo,
                CVColorCode = cbRearDtl?.ColorCode ?? vinEntity?.ColorCode,
                CCDealerCode = dealerCode,
                CDODStorageCode = item.StorageCodeFrom?.Trim() ?? cbRearDtl?.StorageCodeFrom ?? vinEntity?.StorageCodeCurrent ?? "KHO-NB",
                TStorageCode = item.StorageCodeTo?.Trim() ?? cbRearDtl?.StorageCodeTo ?? "KHO-DT",
                CVSpecCode = cbRearDtl?.SpecCode ?? vinEntity?.SpecCode,
                CVModelCode = cbRearDtl?.ModelCode ?? vinEntity?.ModelCode,
                SCDLoaiThung = item.SCDLoaiThung?.Trim() ?? cbRearDtl?.LoaiThung,
                TypeCB = item.TypeCB?.Trim() ?? cbRearDtl?.TypeCB,
                ColorExtNameVN = cbRearDtl?.ColorExtNameVN,
                ExpectedStartDate = item.ExpectedStartDate ?? cbRearDtl?.ExpectedStartDate ?? DateTime.Today,
                ExpectedEndDate = item.ExpectedEndDate ?? cbRearDtl?.ExpectedEndDate ?? DateTime.Today.AddDays(2),
                TranspReqDtlStatus = StoTranspReqConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var entity = new StoTranspReq
            {
                TranspReqNo = transpReqNo,
                DealerCode = dealerCode,
                TransporterCode = transporterCode,
                TransporterName = string.IsNullOrWhiteSpace(req.TransporterName) ? transporterCode : req.TransporterName.Trim(),
                TransportContractNo = req.TransportContractNo?.Trim(),
                MTSTransportContractNo = req.TransportContractNo?.Trim(),
                TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrCB,
                TranspReqStatus = StoTranspReqConst.Status.Pending,
                FDealerCode = string.IsNullOrWhiteSpace(req.FDealerCode) ? "HTCVN" : req.FDealerCode.Trim(),
                Remark = req.Remark?.Trim(),
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.StoTranspReqs.Add(entity);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (await GetByTranspReqNoAsync(transpReqNo))!;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<StoTranspReq> ApproveHQAsync(string transpReqNo, string user)
    {
        var key = transpReqNo.Trim();
        var entity = await db.StoTranspReqs.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT đóng thùng '{key}'.", 404);
        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidSRTReqStatus", $"YCVT '{key}' phải ở trạng thái P để duyệt.", 409);

        foreach (var d in entity.Details)
        {
            var cbRearDtl = await db.StoRearrangeCBDetails.AsNoTracking()
                .FirstOrDefaultAsync(r => r.StoRearCBNo == d.RefOrdNo && r.VIN == d.VIN);
            if (cbRearDtl == null || cbRearDtl.RearCBDtlStatus != StoRearrangeCBConst.Status.Approved)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_RearCBStatusNotMatched", $"Lệnh điều chuyển đóng thùng '{d.RefOrdNo}' (VIN '{d.VIN}') chưa tồn tại hoặc chưa ở trạng thái duyệt (A).", 409);
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.TranspReqStatus = StoTranspReqConst.Status.Approved;
            entity.ApprovedDate = now;
            entity.ApprovedBy = user;
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
            foreach (var d in entity.Details)
            {
                d.TranspReqDtlStatus = StoTranspReqConst.Status.Approved;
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

    public async Task<StoTranspReq> RejectHQAsync(string transpReqNo, string user)
    {
        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqRejectHQ_InvalidTranspReqNo", "Số YCVT đóng thùng không được rỗng.");

        var key = transpReqNo.Trim();
        var entity = await db.StoTranspReqs.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT đóng thùng '{key}'.", 404);
        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending && entity.TranspReqStatus != StoTranspReqConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidSRTReqStatus", $"Không thể từ chối YCVT ở trạng thái '{entity.TranspReqStatus}'.", 409);

        var hasActiveDlv = await db.StoDlvMinutes.AsNoTracking().AnyAsync(m =>
            m.TranspReqNo == key && (m.FDlvMnStatus == StoDlvMinutesConst.Status.Pending || m.FDlvMnStatus == StoDlvMinutesConst.Status.Approved));
        if (hasActiveDlv)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidStoDLV", $"YCVT '{key}' đã có biên bản giao nhận (BBGN) đang hiệu lực (P/A), không được từ chối.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.TranspReqStatus = StoTranspReqConst.Status.Rejected;
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
            foreach (var d in entity.Details)
            {
                d.TranspReqDtlStatus = StoTranspReqConst.Status.Rejected;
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

    public async Task DeleteDtlHQAsync(string transpReqNo, string vin, string user)
    {
        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqDtlDeleteHQ_InvalidTranspReqNo", "Số YCVT không được rỗng.");

        var key = transpReqNo.Trim();
        var cleanVin = vin.Trim().ToUpperInvariant();
        var entity = await db.StoTranspReqs.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT '{key}'.", 404);
        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Del_InvalidTransReq", $"Chỉ được xóa chi tiết khi YCVT ở trạng thái P.", 409);

        var dtl = entity.Details.FirstOrDefault(d => string.Equals(d.VIN, cleanVin, StringComparison.OrdinalIgnoreCase));
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqDtlNotFound", $"Không tìm thấy VIN '{cleanVin}' trong YCVT '{key}'.", 404);

        var hasMinutes = await db.StoDlvMinutes.AsNoTracking().AnyAsync(m =>
            m.TranspReqNo == key && m.VIN == dtl.VIN
            && m.FDlvMnStatus != StoDlvMinutesConst.Status.Rejected && m.FDlvMnStatus != "C"
            && m.TDlvMnStatus != StoDlvMinutesConst.Status.Rejected && m.TDlvMnStatus != "C");
        if (hasMinutes)
            throw new CarDomainException("ErridNDMSSales.Car_TransportReqDetail_Del_TransportMinutesExist", $"Xe VIN '{cleanVin}' đã tồn tại biên bản giao nhận trong YCVT '{key}', không được xóa.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.StoTranspReqDetails.Remove(dtl);
            if (entity.Details.Count == 1)
                db.StoTranspReqs.Remove(entity);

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

    public async Task<StoTranspReqLoadForBBGNRes> LoadForBBGNHQAsync(string transpReqNo, string vin)
    {
        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_InvalidTranspReqNo", "Số YCVT không được rỗng.");
        if (string.IsNullOrWhiteSpace(vin))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_InvalidVIN", "VIN không được rỗng.");

        var key = transpReqNo.Trim();
        var cleanVin = vin.Trim().ToUpperInvariant();
        var entity = await db.StoTranspReqs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrCB);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_TranspReqNotFound", $"Không tìm thấy YCVT '{key}'.", 404);
        if (entity.TranspReqStatus != StoTranspReqConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_InvalidTranspReqStatus", $"YCVT '{key}' chưa được duyệt (A).", 409);

        var dtls = entity.Details.Where(d => string.Equals(d.VIN, cleanVin, StringComparison.OrdinalIgnoreCase)).ToList();
        if (dtls.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_TranspReqDtlNotFound", $"Không tìm thấy VIN '{cleanVin}' trong YCVT '{key}'.", 404);

        return new StoTranspReqLoadForBBGNRes(entity, dtls);
    }

    public async Task<byte[]> ExportExcelAsync(StoTranspReqDTSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Sto_TranspReqDT");
        var headers = new[] { "Số YCVT ĐT", "ĐV Vận tải", "Trạng thái", "Ngày tạo", "VIN", "Số lệnh ĐC ĐT", "Kho xuất", "Kho đến", "Loại thùng" };
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int row = 2;
        foreach (var item in res.Items)
        {
            foreach (var d in item.Details)
            {
                ws.Cells[row, 1].Value = item.TranspReqNo;
                ws.Cells[row, 2].Value = item.TransporterName ?? item.TransporterCode;
                ws.Cells[row, 3].Value = item.TranspReqStatus;
                ws.Cells[row, 4].Value = item.CreatedDate.ToString("yyyy-MM-dd");
                ws.Cells[row, 5].Value = d.VIN;
                ws.Cells[row, 6].Value = d.RefOrdNo;
                ws.Cells[row, 7].Value = d.CDODStorageCode;
                ws.Cells[row, 8].Value = d.TStorageCode;
                ws.Cells[row, 9].Value = d.SCDLoaiThung;
                row++;
            }
        }
        return pkg.GetAsByteArray();
    }
}
