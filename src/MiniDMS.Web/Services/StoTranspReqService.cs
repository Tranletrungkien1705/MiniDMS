using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc tìm kiếm Sto_TranspReq — port 1:1 từ StoTranspReqController.Search (strWhereClause_Sto_TranspReq).
/// </summary>
public class StoTranspReqSearchFilter
{
    public string? TranspReqNo { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? TranspReqDtlStatus { get; set; }
    public string? RefOrdNo { get; set; }
    public string? TransporterCode { get; set; }
    public string? TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.CarTransport;
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoTranspReqDtlInputItem
{
    public string VIN { get; set; } = "";
    public string CarId { get; set; } = "";
    public string RefOrdNo { get; set; } = "";
    public string? TranspReqType { get; set; }
    public string? TStorageCode { get; set; }
    public string? FProvinceCode { get; set; }
    public string? TProvinceCode { get; set; }
}

public class StoTranspReqCreateReq
{
    public string? TranspReqNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string TransporterCode { get; set; } = "";
    public string? TransporterName { get; set; }
    public string? TransportContractNo { get; set; }
    public string? TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.CarTransport;
    public string? FDealerCode { get; set; } = "HTCVN";
    public string? Remark { get; set; }
    public List<StoTranspReqDtlInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Sto_TranspReq (nullable chống wipe cột khi partial PUT / MVC Edit).</summary>
public class StoTranspReqUpdateReq
{
    public string? TransporterCode { get; set; }
    public string? TransporterName { get; set; }
    public string? TransportContractNo { get; set; }
    public string? MTSTransportContractNo { get; set; }
    public string? FDealerCode { get; set; }
    public string? Remark { get; set; }
}

public record StoTranspReqLoadForBBGNRes(StoTranspReq Master, List<StoTranspReqDtl> Details);

public class StoTranspReqImportCarItem
{
    public string VIN { get; set; } = "";
    public string CarId { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? AC_SpecDescription { get; set; }
    public string? SerialNo { get; set; }
    public string? CVEngineNo { get; set; }
    public string? ColorCode { get; set; }
    public string? CVStorageCodeCurrent { get; set; }
    public string DeliveryOrderNo { get; set; } = "";
    public string? StorageCode { get; set; }
}

public interface IStoTranspReqService
{
    Task<string> GetSeqForStoTranspReqAsync();
    Task<PagedResult<StoTranspReq>> SearchAsync(StoTranspReqSearchFilter filter);
    Task<StoTranspReq?> GetByIdAsync(int id);
    Task<StoTranspReq?> GetByTranspReqNoAsync(string transpReqNo);
    Task<StoTranspReq> CreateHQAsync(StoTranspReqCreateReq req, string user);
    Task<StoTranspReq> UpdateHQAsync(string transpReqNo, StoTranspReqUpdateReq req, string user);
    Task<StoTranspReq> ApproveHQAsync(string transpReqNo, string user);
    Task<StoTranspReq> RejectHQAsync(string transpReqNo, string user);
    Task DeleteDtlHQAsync(string transpReqNo, string vin, string user);
    Task<StoTranspReqLoadForBBGNRes> LoadForBBGNHQAsync(string transpReqNo, string vin);
    Task<byte[]> ExportExcelAsync(StoTranspReqSearchFilter filter);
    byte[] ExportTemplateCarHQ();
    Task<List<StoTranspReqImportCarItem>> ImportCarHQAsync(Stream stream);
}

public class StoTranspReqService(AppDbContext db) : IStoTranspReqService
{
    static StoTranspReqService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqForStoTranspReqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}YCVT";
        var existing = await db.StoTranspReqs.AsNoTracking()
            .Where(x => EF.Functions.Like(x.TranspReqNo, $"{prefix}%"))
            .Select(x => x.TranspReqNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max)
                max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<StoTranspReq>> SearchAsync(StoTranspReqSearchFilter f)
    {
        var q = db.StoTranspReqs.AsNoTracking()
            .Include(x => x.Details)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.TranspReqNo))
        {
            var pat = $"%{f.TranspReqNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TranspReqNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.TransporterCode))
        {
            var codes = f.TransporterCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (codes.Length > 0)
                q = q.Where(x => codes.Contains(x.TransporterCode));
        }
        if (!string.IsNullOrWhiteSpace(f.TranspReqType) && !f.TranspReqType.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var tt = f.TranspReqType.Trim();
            q = q.Where(x => x.TranspReqType == tt);
        }
        if (f.CreatedDateFrom.HasValue)
        {
            var d = f.CreatedDateFrom.Value.Date;
            q = q.Where(x => x.CreatedDate >= d);
        }
        if (f.CreatedDateTo.HasValue)
        {
            var d = f.CreatedDateTo.Value.Date.AddDays(1);
            q = q.Where(x => x.CreatedDate < d);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim().ToUpper()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.RefOrdNo))
        {
            var refs = f.RefOrdNo.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (refs.Length > 0)
                q = q.Where(x => x.Details.Any(d => refs.Contains(d.RefOrdNo)));
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var carIds = f.CarId.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (carIds.Length > 0)
                q = q.Where(x => x.Details.Any(d => d.CarId != null && carIds.Contains(d.CarId)));
        }
        if (!string.IsNullOrWhiteSpace(f.TranspReqDtlStatus))
        {
            var pat = $"%{f.TranspReqDtlStatus.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.TranspReqDtlStatus, pat)));
        }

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
        => db.StoTranspReqs.AsNoTracking()
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == id);

    public Task<StoTranspReq?> GetByTranspReqNoAsync(string transpReqNo)
    {
        var key = transpReqNo.Trim();
        return db.StoTranspReqs.AsNoTracking()
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.TranspReqNo == key);
    }

    public async Task<StoTranspReq> CreateHQAsync(StoTranspReqCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidJson", "Dữ liệu đầu vào Sto_TranspReq không hợp lệ.");

        var transpReqNo = (req.TranspReqNo ?? "").Trim();
        var transporterCode = (req.TransporterCode ?? "").Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTranspReqNo", "Số YCVT (TranspReqNo) không được để trống.");

        if (transpReqNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.Sto_RearrangeTranspReq_Create_InvalidSRTReqNo", $"Số YCVT '{transpReqNo}' phải từ 5 ký tự trở lên.");

        if (string.IsNullOrWhiteSpace(transporterCode))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidTransporterCode", "Đơn vị vận tải (TransporterCode) không được để trống.");

        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidDealerCode", "Mã đại lý (DealerCode) không được để trống.");

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidDetail", "Danh sách chi tiết YCVT (Sto_TranspReqDtl) không được để trống.");

        if (await db.StoTranspReqs.AnyAsync(x => x.TranspReqNo == transpReqNo))
            throw new CarDomainException("ErridNDMSSales.Sto_RearrangeTranspReq_Create_CheckOnDB_Master", $"Số YCVT '{transpReqNo}' đã tồn tại.", 409);

        var now = DateTime.Now;
        var seenVins = new HashSet<string>(StringComparer.Ordinal);
        var details = new List<StoTranspReqDtl>();

        foreach (var item in req.Details)
        {
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
            var carId = (item.CarId ?? "").Trim();
            var refOrdNo = (item.RefOrdNo ?? "").Trim();

            if (string.IsNullOrWhiteSpace(vin))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidVIN", "Số VIN trong chi tiết YCVT không được để trống.");

            if (string.IsNullOrWhiteSpace(carId))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidCarId", $"Mã xe (CarId) cho VIN '{vin}' không được để trống.");

            if (string.IsNullOrWhiteSpace(refOrdNo))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqCreateHQ_InvalidRefOrdNo", $"Số lệnh xuất xe (RefOrdNo) cho VIN '{vin}' không được để trống.");

            if (!seenVins.Add(vin))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_InvalidVINDuplicate", $"Số VIN '{vin}' bị trùng lặp trong YCVT.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
            if (car != null && car.DealerCode != dealerCode)
                throw new CarDomainException("ErridNDMSSales.Car_TransportReq_Create_CarIdBelongToAnotherDealer", $"Xe '{carId}' thuộc đại lý '{car.DealerCode}', không khớp đại lý '{dealerCode}'.");

            var vinEntity = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);

            // Guard: CarDeliveryOrderDetail phải đã duyệt LXX (A2/A/F) và chưa giao xong (DeliveryEndDate == null) (Storage.cs:2400-2406, 2822-2853)
            var lxxDtl = await db.CarDeliveryOrderDetails.AsNoTracking()
                .Include(d => d.DeliveryOrder)
                .FirstOrDefaultAsync(d =>
                    d.DeliveryOrderNo == refOrdNo
                    && d.CarId == carId
                    && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F")
                    && d.DeliveryOrder != null
                    && (d.DeliveryOrder.DeliveryOrderStatus == "A" || d.DeliveryOrder.DeliveryOrderStatus == "A2" || d.DeliveryOrder.DeliveryOrderStatus == "F"));

            if (lxxDtl == null || lxxDtl.DeliveryEndDate != null || lxxDtl.DeliveryOutDate != null)
            {
                // Storage.cs:2829-2831: CDODDeliveryOrderNo is null OR CDODDeliveryOutDate is not null OR CDODDeliveryEndDate is not null
                throw new CarDomainException("ErridNDMSSales.Car_TransportReq_Create_InvalidDeliveryDtlStatus_orInvalidDate", $"Lệnh xuất xe '{refOrdNo}' cho xe '{carId}' chưa được duyệt cấp 2 hoặc đã xuất/giao hoàn tất.");
            }

            // Guard: VIN/CarId đang thuộc YCVT khác ở trạng thái P/A/F (Storage.cs:2548-2582, 2763-2791)
            var activeYcvtSameLxx = await db.StoTranspReqDetails.AsNoTracking()
                .FirstOrDefaultAsync(t => t.CarId == carId
                    && t.RefOrdNo == refOrdNo
                    && (t.TranspReqDtlStatus == "P" || t.TranspReqDtlStatus == "A" || t.TranspReqDtlStatus == "F"));
            if (activeYcvtSameLxx != null)
                throw new CarDomainException("ErridNDMSSales.Car_TransportReq_Create_CarIdInUse_CDOD", $"Xe '{carId}' với LXX '{refOrdNo}' đã tồn tại trong YCVT '{activeYcvtSameLxx.TranspReqNo}'.", 409);

            var activeYcvtOtherLxx = await db.StoTranspReqDetails.AsNoTracking()
                .FirstOrDefaultAsync(t => t.VIN == vin
                    && t.RefOrdNo != refOrdNo
                    && (t.TranspReqDtlStatus == "P" || t.TranspReqDtlStatus == "A" || t.TranspReqDtlStatus == "F"));
            if (activeYcvtOtherLxx != null)
            {
                var oldLxxOpen = await db.CarDeliveryOrderDetails.AsNoTracking()
                    .AnyAsync(d => d.DeliveryOrderNo == activeYcvtOtherLxx.RefOrdNo
                        && d.CarId == activeYcvtOtherLxx.CarId
                        && d.ConfirmStatus != "R" && d.ConfirmStatus != "C"
                        && d.DeliveryEndDate == null);
                if (oldLxxOpen)
                    throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Create_FinishedOther", $"VIN '{vin}' còn luồng vận tải cũ '{activeYcvtOtherLxx.TranspReqNo}' chưa kết thúc.", 409);
            }

            details.Add(new StoTranspReqDtl
            {
                TranspReqNo = transpReqNo,
                TranspReqType = StoTranspReqConst.TranspReqType.CarTransport,
                RefOrdNo = refOrdNo,
                VIN = vin,
                CarId = carId,
                SpecDescription = lxxDtl.SpecDescription ?? car?.SpecDescription,
                AC_SpecDescription = lxxDtl.AC_SpecDescription ?? lxxDtl.SpecDescription,
                SerialNo = vinEntity?.SerialNo,
                CVEngineNo = lxxDtl.CVEngineNo ?? vinEntity?.EngineNo,
                CVColorCode = lxxDtl.VINColorCode ?? vinEntity?.ColorCode ?? car?.ColorCode,
                CCDealerCode = car?.DealerCode ?? dealerCode,
                CDODStorageCode = lxxDtl.StorageCode ?? vinEntity?.StorageCodeCurrent,
                TranspReqDtlStatus = StoTranspReqConst.Status.Pending,
                CVSpecCode = vinEntity?.SpecCode ?? car?.SpecCode,
                CVModelCode = vinEntity?.ModelCode ?? car?.ModelCode,
                TStorageCode = string.IsNullOrWhiteSpace(item.TStorageCode) ? "OTHER" : item.TStorageCode.Trim(),
                FProvinceCode = item.FProvinceCode?.Trim(),
                TProvinceCode = item.TProvinceCode?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        var entity = new StoTranspReq
        {
            TranspReqNo = transpReqNo,
            DealerCode = dealerCode,
            TransporterCode = transporterCode,
            TransporterName = string.IsNullOrWhiteSpace(req.TransporterName) ? transporterCode : req.TransporterName.Trim(),
            TransportContractNo = req.TransportContractNo?.Trim() ?? "",
            MTSTransportContractNo = req.TransportContractNo?.Trim() ?? "",
            TranspReqType = StoTranspReqConst.TranspReqType.CarTransport,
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
        return (await GetByTranspReqNoAsync(transpReqNo))!;
    }

    public async Task<StoTranspReq> UpdateHQAsync(string transpReqNo, StoTranspReqUpdateReq req, string user)
    {
        var key = transpReqNo.Trim();
        var entity = await db.StoTranspReqs.Include(x => x.Details).FirstOrDefaultAsync(x => x.TranspReqNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT '{key}'.", 404);

        if (entity.TranspReqStatus != StoTranspReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidSRTReqStatus", $"Chỉ được sửa YCVT ở trạng thái 'P' (hiện tại '{entity.TranspReqStatus}').", 409);

        var now = DateTime.Now;
        if (req.TransporterCode != null) entity.TransporterCode = req.TransporterCode.Trim();
        if (req.TransporterName != null) entity.TransporterName = req.TransporterName.Trim();
        if (req.TransportContractNo != null) entity.TransportContractNo = req.TransportContractNo.Trim();
        if (req.MTSTransportContractNo != null) entity.MTSTransportContractNo = req.MTSTransportContractNo.Trim();
        if (req.FDealerCode != null) entity.FDealerCode = req.FDealerCode.Trim();
        if (req.Remark != null) entity.Remark = req.Remark.Trim();
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return (await GetByTranspReqNoAsync(key))!;
    }

    public async Task<StoTranspReq> ApproveHQAsync(string transpReqNo, string user)
    {
        var key = (transpReqNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqApproveHQ_InvalidTranspReqNo", "Số YCVT không được để trống.");

        var entity = await db.StoTranspReqs.Include(x => x.Details).FirstOrDefaultAsync(x => x.TranspReqNo == key);
        if (entity == null || entity.TranspReqStatus != StoTranspReqConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidSRTReqStatus", $"YCVT '{key}' không tồn tại hoặc không ở trạng thái 'P'.", entity == null ? 404 : 409);

        if (entity.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidNo", $"YCVT '{key}' không có chi tiết xe.");

        // Guard: kiểm tra Car_DeliveryOrderDetail cho luồng CARTRANSPORT (Storage.cs:1783-1818)
        foreach (var d in entity.Details.Where(x => x.TranspReqType == StoTranspReqConst.TranspReqType.CarTransport))
        {
            var validLxx = await db.CarDeliveryOrderDetails.AsNoTracking()
                .Include(l => l.DeliveryOrder)
                .FirstOrDefaultAsync(l =>
                    l.DeliveryOrderNo == d.RefOrdNo
                    && l.CarId == d.CarId
                    && (l.ConfirmStatus == "A" || l.ConfirmStatus == "F")
                    && l.DeliveryOrder != null
                    && (l.DeliveryOrder.DeliveryOrderStatus == "A" || l.DeliveryOrder.DeliveryOrderStatus == "A2" || l.DeliveryOrder.DeliveryOrderStatus == "F"));

            if (validLxx == null || validLxx.DeliveryEndDate != null || validLxx.DeliveryOutDate != null)
                throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidDeliveryDtlStatus_OrInvalidDate_XuatXe", $"Xe '{d.CarId}' trên LXX '{d.RefOrdNo}' không hợp lệ hoặc đã xuất/nhận xe, không thể duyệt YCVT.", 409);
        }

        var now = DateTime.Now;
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
        return (await GetByTranspReqNoAsync(key))!;
    }

    public async Task<StoTranspReq> RejectHQAsync(string transpReqNo, string user)
    {
        var key = (transpReqNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqRejectHQ_InvalidTranspReqNo", "Số YCVT không được để trống.");

        var entity = await db.StoTranspReqs.Include(x => x.Details).FirstOrDefaultAsync(x => x.TranspReqNo == key);
        if (entity == null || (entity.TranspReqStatus != StoTranspReqConst.Status.Pending && entity.TranspReqStatus != StoTranspReqConst.Status.Approved))
            throw new CarDomainException("ErridNDMSSales.Sto_TranspReq_Approve_InvalidSRTReqStatus", $"YCVT '{key}' không tồn tại hoặc không ở trạng thái P/A để hủy duyệt.", entity == null ? 404 : 409);

        var now = DateTime.Now;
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
        return (await GetByTranspReqNoAsync(key))!;
    }

    public async Task DeleteDtlHQAsync(string transpReqNo, string vin, string user)
    {
        var key = (transpReqNo ?? "").Trim();
        var vinNorm = (vin ?? "").Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqDtlDeleteHQ_InvalidTranspReqNo", "Số YCVT không được để trống.");

        if (string.IsNullOrWhiteSpace(vinNorm))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqDtlDeleteHQ_InvalidVIN", "Số VIN không được để trống.");

        var entity = await db.StoTranspReqs.Include(x => x.Details).FirstOrDefaultAsync(x => x.TranspReqNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqNotFound", $"Không tìm thấy YCVT '{key}'.", 404);

        var dtl = entity.Details.FirstOrDefault(d => d.VIN == vinNorm);
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqGetHQByTranspReqNo_TranspReqDtlNotFound", $"Không tìm thấy VIN '{vinNorm}' trong YCVT '{key}'.", 404);

        // Guard: đã giao xe tại Car_DeliveryOrderDetail (DeliveryEndDate != null) → chặn xóa (Storage.cs:1045-1082)
        if (dtl.TranspReqType == StoTranspReqConst.TranspReqType.CarTransport)
        {
            var finishedLxx = await db.CarDeliveryOrderDetails.AsNoTracking()
                .AnyAsync(l => l.DeliveryOrderNo == dtl.RefOrdNo && l.CarId == dtl.CarId && l.DeliveryEndDate != null);
            if (finishedLxx)
                throw new CarDomainException("ErridNDMSSales.Car_TransportReqDetail_Del_DeliveryFinished", $"Xe '{dtl.CarId}' đã giao tới đại lý trên LXX '{dtl.RefOrdNo}', không được xóa.", 409);
        }

        db.StoTranspReqDetails.Remove(dtl);
        entity.Details.Remove(dtl);
        if (entity.Details.Count == 0)
            db.StoTranspReqs.Remove(entity);

        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
    }

    public async Task<StoTranspReqLoadForBBGNRes> LoadForBBGNHQAsync(string transpReqNo, string vin)
    {
        var key = (transpReqNo ?? "").Trim();
        var vinNorm = (vin ?? "").Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_InvalidTranspReqNo", "Số YCVT không được để trống.");

        if (string.IsNullOrWhiteSpace(vinNorm))
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_InvalidVIN", "Số VIN không được để trống.");

        var entity = await GetByTranspReqNoAsync(key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_TranspReqNotFound", $"Không tìm thấy YCVT '{key}'.", 404);

        if (entity.TranspReqStatus != StoTranspReqConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_InvalidTranspReqStatus", $"YCVT '{key}' có trạng thái '{entity.TranspReqStatus}', phải ở 'A' mới tải sang BBGN.", 409);

        var matched = entity.Details.Where(d => d.VIN == vinNorm).ToList();
        if (matched.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqLoadForBBGNHQ_TranspReqDtlNotFound", $"Không tìm thấy VIN '{vinNorm}' trong YCVT '{key}'.", 404);

        entity.TranspReqType = StoTranspReqConst.TranspReqType.CarTransport;
        entity.FDealerCode = string.IsNullOrWhiteSpace(entity.FDealerCode) ? "HTCVN" : entity.FDealerCode;
        foreach (var d in matched)
            d.TStorageCode = string.IsNullOrWhiteSpace(d.TStorageCode) ? "OTHER" : d.TStorageCode;

        return new StoTranspReqLoadForBBGNRes(entity, matched);
    }

    public async Task<byte[]> ExportExcelAsync(StoTranspReqSearchFilter filter)
    {
        var data = await SearchAsync(new StoTranspReqSearchFilter
        {
            TranspReqNo = filter.TranspReqNo,
            CarId = filter.CarId,
            VIN = filter.VIN,
            TranspReqDtlStatus = filter.TranspReqDtlStatus,
            RefOrdNo = filter.RefOrdNo,
            TransporterCode = filter.TransporterCode,
            CreatedDateFrom = filter.CreatedDateFrom,
            CreatedDateTo = filter.CreatedDateTo,
            PageIndex = 0,
            PageSize = 5000
        });

        using var pkg = new ExcelPackage();
        var wsM = pkg.Workbook.Worksheets.Add("Sto_TranspReq");
        string[] hM = ["Số YCVT", "Đơn vị vận tải", "Ngày tạo", "Ngày xác nhận", "Trạng thái", "Đại lý"];
        for (int c = 0; c < hM.Length; c++)
        {
            wsM.Cells[1, c + 1].Value = hM[c];
            wsM.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var m in data.Items)
        {
            wsM.Cells[r, 1].Value = m.TranspReqNo;
            wsM.Cells[r, 2].Value = m.TransporterCode;
            wsM.Cells[r, 3].Value = m.CreatedDate.ToString("yyyy-MM-dd");
            wsM.Cells[r, 4].Value = m.ApprovedDate?.ToString("yyyy-MM-dd") ?? "";
            wsM.Cells[r, 5].Value = m.TranspReqStatus;
            wsM.Cells[r, 6].Value = m.DealerCode;
            r++;
        }
        wsM.Cells.AutoFitColumns();

        var wsD = pkg.Workbook.Worksheets.Add("Sto_TranspReqDtl");
        string[] hD = ["Mã xe", "VIN", "Đặc tả xe", "Đặc tả thực tế", "Số Serial", "Số máy", "Mã màu", "Mã đại lý", "Số lệnh xuất xe", "Mã kho xuất", "Số YCVT", "Loại YCVT", "Trạng thái"];
        for (int c = 0; c < hD.Length; c++)
        {
            wsD.Cells[1, c + 1].Value = hD[c];
            wsD.Cells[1, c + 1].Style.Font.Bold = true;
        }
        r = 2;
        foreach (var m in data.Items)
        {
            foreach (var d in m.Details)
            {
                wsD.Cells[r, 1].Value = d.CarId;
                wsD.Cells[r, 2].Value = d.VIN;
                wsD.Cells[r, 3].Value = d.SpecDescription;
                wsD.Cells[r, 4].Value = d.AC_SpecDescription;
                wsD.Cells[r, 5].Value = d.SerialNo;
                wsD.Cells[r, 6].Value = d.CVEngineNo;
                wsD.Cells[r, 7].Value = d.CVColorCode;
                wsD.Cells[r, 8].Value = d.CCDealerCode;
                wsD.Cells[r, 9].Value = d.RefOrdNo;
                wsD.Cells[r, 10].Value = d.CDODStorageCode;
                wsD.Cells[r, 11].Value = d.TranspReqNo;
                wsD.Cells[r, 12].Value = d.TranspReqType;
                wsD.Cells[r, 13].Value = d.TranspReqDtlStatus;
                r++;
            }
        }
        wsD.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    public byte[] ExportTemplateCarHQ()
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_Car");
        ws.Cells[1, 1].Value = "Số VIN (*)";
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    public async Task<List<StoTranspReqImportCarItem>> ImportCarHQAsync(Stream stream)
    {
        using var pkg = new ExcelPackage(stream);
        var ws = pkg.Workbook.Worksheets.FirstOrDefault()
            ?? throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_InvalidExcelFileEmpty", "File Excel rỗng.");

        var rowCount = ws.Dimension?.Rows ?? 0;
        if (rowCount < 2)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_InvalidExcelFileEmpty", "File Excel không có dữ liệu VIN.");

        var vins = new List<string>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        for (int r = 2; r <= rowCount; r++)
        {
            var v = ws.Cells[r, 1].Text.Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(v)) continue;
            if (!seen.Add(v))
                throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_InvalidVINDuplicate", $"Số VIN '{v}' bị trùng trong file import.");
            vins.Add(v);
        }

        if (vins.Count == 0)
            throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_InvalidVIN", "Không tìm thấy số VIN hợp lệ trong file Excel.");

        var result = new List<StoTranspReqImportCarItem>();
        foreach (var v in vins)
        {
            var vinRow = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == v)
                ?? throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_VINNotFound", $"Không tìm thấy VIN '{v}'.", 404);
            var carRow = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == v)
                ?? throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_CarIDNotFound", $"VIN '{v}' chưa ghép CarId.", 404);
            var lxxDtl = await db.CarDeliveryOrderDetails.AsNoTracking()
                .Include(d => d.DeliveryOrder)
                .Where(d => d.CarId == carRow.CarId
                    && (d.ConfirmStatus == "A" || d.ConfirmStatus == "A1" || d.ConfirmStatus == "A2" || d.ConfirmStatus == "F")
                    && d.DeliveryOrder != null
                    && (d.DeliveryOrder.DeliveryOrderStatus == "P" || d.DeliveryOrder.DeliveryOrderStatus == "A" || d.DeliveryOrder.DeliveryOrderStatus == "A1" || d.DeliveryOrder.DeliveryOrderStatus == "A2" || d.DeliveryOrder.DeliveryOrderStatus == "F"))
                .OrderByDescending(d => d.DeliveryOrderNo)
                .FirstOrDefaultAsync()
                ?? throw new CarDomainException("ErridNDMSSales.StoTranspReqImportCarHQ_DeliveryOrderDetailNotFound", $"Xe '{carRow.CarId}' chưa có lệnh xuất xe hợp lệ.", 404);

            result.Add(new StoTranspReqImportCarItem
            {
                VIN = v,
                CarId = carRow.CarId,
                DealerCode = carRow.DealerCode,
                ModelCode = carRow.ModelCode,
                SpecCode = vinRow.SpecCode,
                SpecDescription = carRow.SpecDescription,
                AC_SpecDescription = lxxDtl.AC_SpecDescription,
                SerialNo = vinRow.SerialNo,
                CVEngineNo = vinRow.EngineNo,
                ColorCode = vinRow.ColorCode,
                CVStorageCodeCurrent = vinRow.StorageCodeCurrent,
                DeliveryOrderNo = lxxDtl.DeliveryOrderNo,
                StorageCode = lxxDtl.StorageCode
            });
        }

        return result;
    }
}
