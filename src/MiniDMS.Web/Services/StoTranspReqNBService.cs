using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm StoTranspReqNB — port 1:1 StoTranspReqNBController.Search (strWhereClause_Sto_TranspReqNB).</summary>
public class StoTranspReqNBSearchFilter
{
    public string? TranspReqNo { get; set; } // LIKE
    public string? VIN { get; set; } // LIKE
    public string? TranspReqDtlStatus { get; set; } // == / LIKE
    public string? RefOrdNo { get; set; } // IN (comma-separated StorageRearrangeNo)
    public string? TransporterCode { get; set; } // IN (comma-separated)
    public string? TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.StorageRearrange;
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoTranspReqNBDtlInput
{
    public string VIN { get; set; } = "";
    public string RefOrdNo { get; set; } = ""; // StorageRearrangeNo
    public string? StorageCodeFrom { get; set; }
    public string? StorageCodeTo { get; set; }
    public DateTime? ExpectedStartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public string? CVLoaiThung { get; set; }
}

public class StoTranspReqNBCreateReq
{
    public string? TranspReqNo { get; set; }
    public string DealerCode { get; set; } = "HTCVN";
    public string TransporterCode { get; set; } = "";
    public string? TransporterName { get; set; }
    public string? TransportContractNo { get; set; }
    public string? FDealerCode { get; set; } = "HTCVN";
    public string? Remark { get; set; }
    public List<StoTranspReqNBDtlInput> Details { get; set; } = [];
}

public interface IStoTranspReqNBService
{
    Task<PagedResult<StoTranspReq>> SearchAsync(StoTranspReqNBSearchFilter filter);
    Task<StoTranspReq?> GetByIdAsync(int id);
    Task<StoTranspReq?> GetByTranspReqNoAsync(string transpReqNo);
    Task<string> GetSeqAsync();
    Task<StoTranspReq> CreateHQAsync(StoTranspReqNBCreateReq req, string user);
    Task<StoTranspReq> ApproveHQAsync(string transpReqNo, string user);
    Task<StoTranspReq> RejectHQAsync(string transpReqNo, string user);
    Task DeleteDtlHQAsync(string transpReqNo, string vin, string user);
    Task<StoTranspReqLoadForBBGNRes> LoadForBBGNHQAsync(string transpReqNo, string vin);
    Task<byte[]> ExportExcelAsync(StoTranspReqNBSearchFilter filter);
}

public class StoTranspReqNBService(AppDbContext db) : IStoTranspReqNBService
{
    static StoTranspReqNBService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<StoTranspReq>> SearchAsync(StoTranspReqNBSearchFilter f)
    {
        var q = db.StoTranspReqs.AsNoTracking().Include(x => x.Details).AsQueryable();

        var ttRaw = string.IsNullOrWhiteSpace(f.TranspReqType)
            ? StoTranspReqConst.TranspReqType.StorageRearrange
            : f.TranspReqType.Trim();
        var ttList = ttRaw.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (ttList.Length > 0 && !ttRaw.Equals("ALL", StringComparison.OrdinalIgnoreCase))
            q = q.Where(x => ttList.Contains(x.TranspReqType));

        if (!string.IsNullOrWhiteSpace(f.TranspReqNo))
        {
            var pat = LikePat(f.TranspReqNo);
            q = q.Where(x => EF.Functions.Like(x.TranspReqNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.TransporterCode))
        {
            var list = f.TransporterCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (list.Length > 0) q = q.Where(x => list.Contains(x.TransporterCode));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate < f.CreatedDateTo.Value.Date.AddDays(1));
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = LikePat(f.VIN);
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.RefOrdNo))
        {
            var list = f.RefOrdNo.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (list.Length > 0) q = q.Where(x => x.Details.Any(d => list.Contains(d.RefOrdNo)));
        }
        if (!string.IsNullOrWhiteSpace(f.TranspReqDtlStatus))
        {
            var st = f.TranspReqDtlStatus.Trim();
            q = q.Where(x => x.Details.Any(d => d.TranspReqDtlStatus == st));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<StoTranspReq>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<StoTranspReq?> GetByIdAsync(int id)
        => await db.StoTranspReqs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == id && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrange);

    public async Task<StoTranspReq?> GetByTranspReqNoAsync(string transpReqNo)
    {
        var key = transpReqNo.Trim();
        return await db.StoTranspReqs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrange);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"YCVTNB-{DateTime.Now:yyMMdd}-";
        var count = await db.StoTranspReqs.CountAsync(x => EF.Functions.Like(x.TranspReqNo, $"{prefix}%", "\\"));
        return $"{prefix}{count + 1:D3}";
    }

    public async Task<StoTranspReq> CreateHQAsync(StoTranspReqNBCreateReq req, string user)
    {
        var transpReqNo = string.IsNullOrWhiteSpace(req.TranspReqNo) ? await GetSeqAsync() : req.TranspReqNo.Trim();
        var transporterCode = (req.TransporterCode ?? "").Trim();
        var dealerCode = string.IsNullOrWhiteSpace(req.DealerCode) ? "HTCVN" : req.DealerCode.Trim();

        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTranspReqNo", "Số YCVT nội bộ (TranspReqNo) không được rỗng.");
        if (string.IsNullOrWhiteSpace(transporterCode))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTransporterCode", "Đơn vị vận tải (TransporterCode) không được rỗng.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidDetail", "Danh sách chi tiết xe điều chuyển nội bộ không được rỗng.");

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
                throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidRefOrdNo", $"Số lệnh điều chuyển kho (RefOrdNo) cho VIN '{vin}' không được rỗng.");
            if (!seenVins.Add(vin))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_InvalidVINDuplicate", $"VIN '{vin}' bị trùng lặp trong YCVT nội bộ.");

            var rearDtl = await db.StoStorageRearrangeDetails.AsNoTracking()
                .FirstOrDefaultAsync(r => r.StorageRearrangeNo == refOrdNo && r.VIN == vin);
            if (rearDtl == null
                || (rearDtl.RearrangeDtlStatus != StoStorageRearrangeConst.Status.Approved2 && rearDtl.RearrangeDtlStatus != "A")
                || rearDtl.RearrangeOutDate != null
                || rearDtl.RearrangeEndDate != null)
            {
                throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Create_InvalidDeliveryDtlStatus_OrInvalidDate",
                    $"Lệnh điều chuyển '{refOrdNo}' (VIN '{vin}') chưa tồn tại, chưa duyệt A2 hoặc đã lập BBGN.", 409);
            }

            var pendingVin = await db.StoTranspReqDetails.AsNoTracking().AnyAsync(d =>
                d.VIN == vin && d.TranspReqDtlStatus == StoTranspReqConst.Status.Pending);
            if (pendingVin)
                throw new CarDomainException("ErridNDMSSales.Sto_RearrangeTranspReq_Create_InvalidStatus",
                    $"VIN '{vin}' đã có YCVT đang chờ duyệt (P).", 409);

            var activeDup = await db.StoTranspReqDetails.AsNoTracking().AnyAsync(d =>
                d.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrange
                && d.RefOrdNo == refOrdNo
                && d.VIN == vin
                && (d.TranspReqDtlStatus == StoTranspReqConst.Status.Pending
                    || d.TranspReqDtlStatus == StoTranspReqConst.Status.Approved
                    || d.TranspReqDtlStatus == StoTranspReqConst.Status.Finished));
            if (activeDup)
                throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Create_VINInUse_DC",
                    $"VIN '{vin}' với lệnh điều chuyển '{refOrdNo}' đã có YCVT nội bộ hiệu lực.", 409);

            var vinEntity = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);

            details.Add(new StoTranspReqDtl
            {
                TranspReqNo = transpReqNo,
                TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrange,
                RefOrdNo = refOrdNo,
                StorageRearrangeNo = refOrdNo,
                VIN = vin,
                CarId = null,
                SpecDescription = rearDtl.SpecDescription,
                AC_SpecDescription = rearDtl.AC_SpecDescription,
                SerialNo = rearDtl.SerialNo ?? vinEntity?.SerialNo,
                CVEngineNo = rearDtl.EngineNo ?? vinEntity?.EngineNo,
                CVColorCode = rearDtl.ColorCode ?? vinEntity?.ColorCode,
                CCDealerCode = dealerCode,
                CDODStorageCode = item.StorageCodeFrom?.Trim() ?? rearDtl.StorageCodeFrom ?? vinEntity?.StorageCodeCurrent ?? "KHO-NB",
                TStorageCode = item.StorageCodeTo?.Trim() ?? rearDtl.StorageCodeTo,
                CVSpecCode = rearDtl.SpecCode ?? vinEntity?.SpecCode,
                CVModelCode = rearDtl.ModelCode ?? vinEntity?.ModelCode,
                SCDLoaiThung = item.CVLoaiThung?.Trim() ?? vinEntity?.LoaiThung,
                ColorExtNameVN = rearDtl.Color_Name_TV,
                ExpectedStartDate = item.ExpectedStartDate ?? rearDtl.ExpectedStartDate ?? DateTime.Today,
                ExpectedEndDate = item.ExpectedEndDate ?? rearDtl.ExpectedEndDate ?? DateTime.Today.AddDays(2),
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
                TranspReqType = StoTranspReqConst.TranspReqType.StorageRearrange,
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
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrange);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT nội bộ '{key}'.", 404);
        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidSRTReqStatus", $"YCVT '{key}' phải ở trạng thái P để duyệt.", 409);

        foreach (var d in entity.Details)
        {
            var rearDtl = await db.StoStorageRearrangeDetails.AsNoTracking()
                .FirstOrDefaultAsync(r => r.StorageRearrangeNo == d.RefOrdNo && r.VIN == d.VIN);
            if (rearDtl == null
                || (rearDtl.RearrangeDtlStatus != StoStorageRearrangeConst.Status.Approved2 && rearDtl.RearrangeDtlStatus != "A")
                || rearDtl.RearrangeOutDate != null
                || rearDtl.RearrangeEndDate != null)
            {
                throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidDeliveryDtlStatus_OrInvalidDate_DieuChuyen",
                    $"Lệnh điều chuyển '{d.RefOrdNo}' (VIN '{d.VIN}') không hợp lệ hoặc đã xuất/nhận BBGN.", 409);
            }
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
            throw new CarDomainException("ErridNDMSSales.StoTranspReqRejectHQ_InvalidTranspReqNo", "Số YCVT nội bộ không được rỗng.");

        var key = transpReqNo.Trim();
        var entity = await db.StoTranspReqs.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrange);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT nội bộ '{key}'.", 404);
        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending && entity.TranspReqStatus != StoTranspReqConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidSRTReqStatus", $"Không thể từ chối YCVT ở trạng thái '{entity.TranspReqStatus}'.", 409);

        var hasActiveDlv = await db.StoDlvMinutes.AsNoTracking().AnyAsync(m =>
            m.TranspReqNo == key && (m.FDlvMnStatus == StoDlvMinutesConst.Status.Pending || m.FDlvMnStatus == StoDlvMinutesConst.Status.Approved));
        if (hasActiveDlv)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidStoDLV", $"YCVT '{key}' đã có biên bản giao nhận (BBGN) đang hiệu lực (P/A).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.TranspReqStatus = StoTranspReqConst.Status.Rejected;
            entity.ApprovedDate = now;
            entity.ApprovedBy = user;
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
        if (string.IsNullOrWhiteSpace(vin))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqDtlDeleteHQ_InvalidVIN", "Số VIN không được rỗng.");

        var key = transpReqNo.Trim();
        var cleanVin = vin.Trim().ToUpperInvariant();
        var entity = await db.StoTranspReqs.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrange);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT nội bộ '{key}'.", 404);

        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Del_InvalidTransReq", $"YCVT '{key}' đang ở trạng thái '{entity.TranspReqStatus}', chỉ được xóa dòng khi YCVT ở trạng thái P (chưa duyệt).", 409);

        var dtl = entity.Details.FirstOrDefault(d => d.VIN.Equals(cleanVin, StringComparison.OrdinalIgnoreCase));
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqDtlNotFound", $"Không tìm thấy VIN '{cleanVin}' trong YCVT '{key}'.", 404);

        var rearDtl = await db.StoStorageRearrangeDetails.AsNoTracking()
            .FirstOrDefaultAsync(r => r.StorageRearrangeNo == dtl.RefOrdNo && r.VIN == dtl.VIN);
        if (rearDtl != null && (rearDtl.RearrangeOutDate != null || rearDtl.RearrangeEndDate != null))
            throw new CarDomainException("ErridNDMSSales.Sto_RearrangeTranspReqDtl_Del_RearFinished", $"Xe VIN '{cleanVin}' đã lập BBGN điều chuyển, không thể xóa.", 409);

        var hasMinutes = await db.StoDlvMinutes.AsNoTracking().AnyAsync(m =>
            m.TranspReqNo == key && m.VIN == cleanVin
            && m.FDlvMnStatus != StoDlvMinutesConst.Status.Rejected && m.FDlvMnStatus != "C"
            && m.TDlvMnStatus != StoDlvMinutesConst.Status.Rejected && m.TDlvMnStatus != "C");
        if (hasMinutes)
            throw new CarDomainException("ErridNDMSSales.Car_TransportReqDetail_Del_TransportMinutesExist", $"Xe VIN '{cleanVin}' đã tồn tại biên bản giao nhận trong YCVT '{key}'.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.StoTranspReqDetails.Remove(dtl);
            if (entity.Details.Count <= 1)
            {
                db.StoTranspReqs.Remove(entity);
            }
            else
            {
                entity.LogLUDateTime = DateTime.UtcNow;
                entity.LogLUBy = user;
            }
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
        var key = transpReqNo.Trim();
        var cleanVin = vin.Trim().ToUpperInvariant();
        var entity = await db.StoTranspReqs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.StorageRearrange);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT nội bộ '{key}'.", 404);

        var dtl = entity.Details.FirstOrDefault(d => d.VIN.Equals(cleanVin, StringComparison.OrdinalIgnoreCase));
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqDtlNotFound", $"Không tìm thấy VIN '{cleanVin}' trong YCVT '{key}'.", 404);

        return new StoTranspReqLoadForBBGNRes(entity, [dtl]);
    }

    public async Task<byte[]> ExportExcelAsync(StoTranspReqNBSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 2000;
        var res = await SearchAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Sto_TranspReqNB");
        string[] headers = ["TranspReqNo", "TransporterCode", "CreatedDate", "ApprovedDate", "TranspReqStatus", "DealerCode", "VINCount"];
        for (int c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
        for (int r = 0; r < res.Items.Count; r++)
        {
            var x = res.Items[r];
            ws.Cells[r + 2, 1].Value = x.TranspReqNo;
            ws.Cells[r + 2, 2].Value = x.TransporterCode;
            ws.Cells[r + 2, 3].Value = x.CreatedDate.ToString("yyyy-MM-dd");
            ws.Cells[r + 2, 4].Value = x.ApprovedDate?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r + 2, 5].Value = x.TranspReqStatus;
            ws.Cells[r + 2, 6].Value = x.DealerCode;
            ws.Cells[r + 2, 7].Value = x.Details.Count;
        }
        return pkg.GetAsByteArray();
    }
}
