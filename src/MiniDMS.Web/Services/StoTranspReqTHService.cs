using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm StoTranspReqTH — port 1:1 StoTranspReqTHController.Search (strWhereClause_Sto_TranspReqTH).</summary>
public class StoTranspReqTHSearchFilter
{
    public string? TranspReqNo { get; set; } // LIKE
    public string? VIN { get; set; } // LIKE
    public string? CarId { get; set; } // IN
    public string? TranspReqDtlStatus { get; set; } // ==
    public string? RefOrdNo { get; set; } // IN (comma-separated RetrieveOrderNo)
    public string? TransporterCode { get; set; } // IN
    public string? TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.CarRetrieve;
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoTranspReqTHDtlInput
{
    public string CarId { get; set; } = "";
    public string? VIN { get; set; }
    public string RefOrdNo { get; set; } = ""; // RetrieveOrderNo
    public string? StorageCodeFrom { get; set; }
    public string? StorageCodeTo { get; set; }
    public DateTime? ExpectedStartDate { get; set; }
    public DateTime? ExpectedEndDate { get; set; }
    public string? CVLoaiThung { get; set; }
}

public class StoTranspReqTHCreateReq
{
    public string? TranspReqNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string TransporterCode { get; set; } = "";
    public string? TransporterName { get; set; }
    public string? TransportContractNo { get; set; }
    public string? FDealerCode { get; set; }
    public string? Remark { get; set; }
    public List<StoTranspReqTHDtlInput> Details { get; set; } = [];
}

public interface IStoTranspReqTHService
{
    Task<PagedResult<StoTranspReq>> SearchAsync(StoTranspReqTHSearchFilter filter);
    Task<StoTranspReq?> GetByIdAsync(int id);
    Task<StoTranspReq?> GetByTranspReqNoAsync(string transpReqNo);
    Task<string> GetSeqAsync();
    Task<StoTranspReq> CreateHQAsync(StoTranspReqTHCreateReq req, string user);
    Task<StoTranspReq> ApproveHQAsync(string transpReqNo, string user);
    Task<StoTranspReq> RejectHQAsync(string transpReqNo, string user);
    Task DeleteDtlHQAsync(string transpReqNo, string vinOrCarId, string user);
    Task<StoTranspReqLoadForBBGNRes> LoadForBBGNHQAsync(string transpReqNo, string vin);
    Task<byte[]> ExportExcelAsync(StoTranspReqTHSearchFilter filter);
}

public class StoTranspReqTHService(AppDbContext db) : IStoTranspReqTHService
{
    static StoTranspReqTHService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<StoTranspReq>> SearchAsync(StoTranspReqTHSearchFilter f)
    {
        var q = db.StoTranspReqs.AsNoTracking().Include(x => x.Details).AsQueryable();

        var ttRaw = string.IsNullOrWhiteSpace(f.TranspReqType)
            ? StoTranspReqConst.TranspReqType.CarRetrieve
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
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var list = f.CarId.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (list.Length > 0) q = q.Where(x => x.Details.Any(d => d.CarId != null && list.Contains(d.CarId)));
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
            .FirstOrDefaultAsync(x => x.Id == id && x.TranspReqType == StoTranspReqConst.TranspReqType.CarRetrieve);

    public async Task<StoTranspReq?> GetByTranspReqNoAsync(string transpReqNo)
    {
        var key = transpReqNo.Trim();
        return await db.StoTranspReqs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.CarRetrieve);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"YCVTTH-{DateTime.Now:yyMMdd}-";
        var count = await db.StoTranspReqs.CountAsync(x => EF.Functions.Like(x.TranspReqNo, $"{prefix}%", "\\"));
        return $"{prefix}{count + 1:D3}";
    }

    public async Task<StoTranspReq> CreateHQAsync(StoTranspReqTHCreateReq req, string user)
    {
        var transpReqNo = string.IsNullOrWhiteSpace(req.TranspReqNo) ? await GetSeqAsync() : req.TranspReqNo.Trim();
        var transporterCode = (req.TransporterCode ?? "").Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTranspReqNo", "Số YCVT thu hồi (TranspReqNo) không được rỗng.");
        if (string.IsNullOrWhiteSpace(transporterCode))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTransporterCode", "Đơn vị vận tải (TransporterCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidDealerCode", "Mã đại lý thu hồi (DealerCode) không được rỗng.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidDetail", "Danh sách chi tiết xe thu hồi không được rỗng.");

        if (await db.StoTranspReqs.AnyAsync(x => x.TranspReqNo == transpReqNo))
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Create_CheckInputMaster", $"Số YCVT thu hồi '{transpReqNo}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var details = new List<StoTranspReqDtl>();

        foreach (var item in req.Details)
        {
            var carId = (item.CarId ?? "").Trim();
            var refOrdNo = (item.RefOrdNo ?? "").Trim();
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrWhiteSpace(carId))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidCarId", "Mã xe (CarId) không được rỗng.");
            if (string.IsNullOrWhiteSpace(refOrdNo))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidRefOrdNo", $"Số lệnh thu hồi (RefOrdNo) cho xe '{carId}' không được rỗng.");
            if (!seenKeys.Add($"{carId}|{refOrdNo}"))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_InvalidVINDuplicate", $"Xe '{carId}' bị trùng lặp trong YCVT thu hồi.");

            var retDtl = await db.StoCarRetrieveDetails.AsNoTracking()
                .FirstOrDefaultAsync(r => r.RetrieveOrderNo == refOrdNo && r.CarId == carId);
            if (retDtl == null
                || retDtl.RetrieveDtlStatus != StoCarRetrieveConst.Status.Approved
                || retDtl.RetrieveOutDate != null
                || retDtl.RetrieveEndDate != null)
            {
                throw new CarDomainException("ErridNDMSSales.Car_TransportReq_Create_InvalidDeliveryDtlStatus_OrInvalidDate",
                    $"Lệnh thu hồi '{refOrdNo}' (CarId '{carId}') chưa tồn tại, chưa duyệt (A) hoặc đã lập BBGN.", 409);
            }

            if (string.IsNullOrWhiteSpace(vin))
                vin = (retDtl.VIN ?? carId).Trim().ToUpperInvariant();

            var carEntity = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
            if (carEntity != null && !string.Equals(carEntity.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase))
            {
                throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Create_CarIdBelongToAnotherDealer",
                    $"Xe '{carId}' thuộc đại lý '{carEntity.DealerCode}', không khớp đại lý '{dealerCode}'.", 409);
            }

            var activeDup = await db.StoTranspReqDetails.AsNoTracking().AnyAsync(d =>
                d.TranspReqType == StoTranspReqConst.TranspReqType.CarRetrieve
                && d.RefOrdNo == refOrdNo
                && d.CarId == carId
                && (d.TranspReqDtlStatus == StoTranspReqConst.Status.Pending
                    || d.TranspReqDtlStatus == StoTranspReqConst.Status.Approved
                    || d.TranspReqDtlStatus == StoTranspReqConst.Status.Finished));
            if (activeDup)
                throw new CarDomainException("ErridNDMSSales.Car_TransportReq_Create_CarIdInUse_Retrieve",
                    $"Xe '{carId}' với lệnh thu hồi '{refOrdNo}' đã có YCVT thu hồi đang hiệu lực.", 409);

            var vinEntity = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);

            details.Add(new StoTranspReqDtl
            {
                TranspReqNo = transpReqNo,
                TranspReqType = StoTranspReqConst.TranspReqType.CarRetrieve,
                RefOrdNo = refOrdNo,
                VIN = vin,
                CarId = carId,
                SpecDescription = retDtl.SpecDescription ?? carEntity?.SpecDescription,
                AC_SpecDescription = retDtl.AC_SpecDescription,
                SerialNo = vinEntity?.SerialNo,
                CVEngineNo = retDtl.EngineNo ?? vinEntity?.EngineNo,
                CVColorCode = carEntity?.ColorCode ?? vinEntity?.ColorCode,
                CCDealerCode = retDtl.DealerCode ?? dealerCode,
                CDODStorageCode = item.StorageCodeFrom?.Trim() ?? retDtl.LastStorageCode ?? "KHO-DL",
                TStorageCode = item.StorageCodeTo?.Trim() ?? retDtl.StorageCode ?? "KHO-HTC",
                CVSpecCode = carEntity?.SpecCode ?? vinEntity?.SpecCode,
                CVModelCode = retDtl.ModelCode ?? carEntity?.ModelCode ?? vinEntity?.ModelCode,
                SCDLoaiThung = item.CVLoaiThung?.Trim() ?? vinEntity?.LoaiThung,
                ColorExtNameVN = retDtl.ColorExtNameVn,
                ExpectedStartDate = item.ExpectedStartDate ?? retDtl.ExpectedStartDate ?? DateTime.Today,
                ExpectedEndDate = item.ExpectedEndDate ?? retDtl.ExpectedEndDate ?? DateTime.Today.AddDays(3),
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
                TranspReqType = StoTranspReqConst.TranspReqType.CarRetrieve,
                TranspReqStatus = StoTranspReqConst.Status.Pending,
                FDealerCode = string.IsNullOrWhiteSpace(req.FDealerCode) ? dealerCode : req.FDealerCode.Trim(),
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
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.CarRetrieve);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT thu hồi '{key}'.", 404);
        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidSRTReqStatus", $"YCVT thu hồi '{key}' phải ở trạng thái P để duyệt.", 409);

        foreach (var d in entity.Details)
        {
            var retDtl = await db.StoCarRetrieveDetails.AsNoTracking()
                .FirstOrDefaultAsync(r => r.RetrieveOrderNo == d.RefOrdNo && r.CarId == d.CarId);
            if (retDtl == null
                || retDtl.RetrieveDtlStatus != StoCarRetrieveConst.Status.Approved
                || retDtl.RetrieveOutDate != null
                || retDtl.RetrieveEndDate != null)
            {
                throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidDeliveryDtlStatus_OrInvalidDate_ThuHoi",
                    $"Lệnh thu hồi '{d.RefOrdNo}' (CarId '{d.CarId}') không hợp lệ hoặc đã xuất/nhận BBGN.", 409);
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
            throw new CarDomainException("ErridNDMSSales.StoTranspReqRejectHQ_InvalidTranspReqNo", "Số YCVT thu hồi không được rỗng.");

        var key = transpReqNo.Trim();
        var entity = await db.StoTranspReqs.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.CarRetrieve);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT thu hồi '{key}'.", 404);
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

    public async Task DeleteDtlHQAsync(string transpReqNo, string vinOrCarId, string user)
    {
        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqDtlDeleteHQ_InvalidTranspReqNo", "Số YCVT không được rỗng.");
        if (string.IsNullOrWhiteSpace(vinOrCarId))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqDtlDeleteHQ_InvalidVIN", "VIN/CarId không được rỗng.");

        var key = transpReqNo.Trim();
        var clean = vinOrCarId.Trim().ToUpperInvariant();
        var entity = await db.StoTranspReqs.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.CarRetrieve);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT thu hồi '{key}'.", 404);

        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Del_InvalidTransReq", $"YCVT '{key}' đang ở trạng thái '{entity.TranspReqStatus}', chỉ được xóa dòng khi YCVT ở trạng thái P (chưa duyệt).", 409);

        var dtl = entity.Details.FirstOrDefault(d =>
            d.VIN.Equals(clean, StringComparison.OrdinalIgnoreCase)
            || (d.CarId != null && d.CarId.Equals(clean, StringComparison.OrdinalIgnoreCase)));
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqDtlNotFound", $"Không tìm thấy xe '{clean}' trong YCVT '{key}'.", 404);

        var retDtl = await db.StoCarRetrieveDetails.AsNoTracking()
            .FirstOrDefaultAsync(r => r.RetrieveOrderNo == dtl.RefOrdNo && r.CarId == dtl.CarId);
        if (retDtl != null && (retDtl.RetrieveOutDate != null || retDtl.RetrieveEndDate != null))
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReqDtl_RetrieveFinished", $"Xe '{clean}' đã lập BBGN thu hồi, không thể xóa.", 409);

        var hasMinutes = await db.StoDlvMinutes.AsNoTracking().AnyAsync(m =>
            m.TranspReqNo == key && m.VIN == dtl.VIN
            && m.FDlvMnStatus != StoDlvMinutesConst.Status.Rejected && m.FDlvMnStatus != "C"
            && m.TDlvMnStatus != StoDlvMinutesConst.Status.Rejected && m.TDlvMnStatus != "C");
        if (hasMinutes)
            throw new CarDomainException("ErridNDMSSales.Car_TransportReqDetail_Del_TransportMinutesExist", $"Xe '{clean}' đã tồn tại biên bản giao nhận trong YCVT '{key}'.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.StoTranspReqDetails.Remove(dtl);
            if (entity.Details.Count <= 1)
                db.StoTranspReqs.Remove(entity);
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
            .FirstOrDefaultAsync(x => x.TranspReqNo == key && x.TranspReqType == StoTranspReqConst.TranspReqType.CarRetrieve);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT thu hồi '{key}'.", 404);

        var dtl = entity.Details.FirstOrDefault(d => d.VIN.Equals(cleanVin, StringComparison.OrdinalIgnoreCase));
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqDtlNotFound", $"Không tìm thấy VIN '{cleanVin}' trong YCVT '{key}'.", 404);

        return new StoTranspReqLoadForBBGNRes(entity, [dtl]);
    }

    public async Task<byte[]> ExportExcelAsync(StoTranspReqTHSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 2000;
        var res = await SearchAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Sto_TranspReqTH");
        string[] headers = ["TranspReqNo", "TransporterCode", "CreatedDate", "ApprovedDate", "TranspReqStatus", "DealerCode", "CarCount"];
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
