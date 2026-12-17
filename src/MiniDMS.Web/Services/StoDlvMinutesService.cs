using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Sto_DlvMinutes — port 1:1 StoDlvMinutesController.Search.</summary>
public class StoDlvMinutesSearchFilter
{
    public string? DlvMnNo { get; set; }
    public string? DealerCode { get; set; }
    public string? VIN { get; set; }
    public string? TranspReqNo { get; set; }
    public string? RefOrdNo { get; set; }
    public string? TransporterCode { get; set; }
    public string? PlateNo { get; set; }
    public string? FDlvMnStatus { get; set; }
    public string? TDlvMnStatus { get; set; }
    public string? TranspReqType { get; set; }
    public string? ModelCode { get; set; }
    public string? FStorageCode { get; set; }
    public string? TStorageCode { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? DlvStartDateFrom { get; set; }
    public DateTime? DlvStartDateTo { get; set; }
    public DateTime? DlvEndDateFrom { get; set; }
    public DateTime? DlvEndDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class StoDlvMinutesCreateReq
{
    public string? DlvMnNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? FDealerCode { get; set; } = "HTCVN";
    public string VIN { get; set; } = "";
    public string TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.CarTransport;
    public string RefOrdNo { get; set; } = "";
    public string TranspReqNo { get; set; } = "";
    public string TransporterCode { get; set; } = "";
    public string? TransporterName { get; set; }
    public string PlateNo { get; set; } = "";
    public string DriverId { get; set; } = "";
    public string? DriverName { get; set; }
    public DateTime? DlvStartDate { get; set; } = DateTime.Today;
    public string FStorageCode { get; set; } = "";
    public string TStorageCode { get; set; } = "OTHER";
    public string? FProvinceCode { get; set; }
    public string? FDistrictCode { get; set; }
    public string? TProvinceCode { get; set; }
    public string? TDistrictCode { get; set; }
    public string? FAddress { get; set; }
    public string? TAddress { get; set; }

    // Checklist nơi giao (chuẩn hóa "1"/"0")
    public string FStatus_OS_Chassis { get; set; } = "1";
    public string FStatus_OS_Paint { get; set; } = "1";
    public string FStatus_OS_Glass { get; set; } = "1";
    public string FStatus_OS_Wipers { get; set; } = "1";
    public string FStatus_OS_Mirrors { get; set; } = "1";
    public string FStatus_OS_LightSystem { get; set; } = "1";
    public string FStatus_OS_Antenna { get; set; } = "1";
    public string FStatus_OS_Logo { get; set; } = "1";
    public string FStatus_OS_Moulding { get; set; } = "1";
    public string FStatus_OS_CementDust { get; set; } = "1";
    public string FStatus_IS_InstrumentPanel { get; set; } = "1";
    public string FStatus_IS_Switchs { get; set; } = "1";
    public string FStatus_IS_Sunvisor { get; set; } = "1";
    public string FStatus_IS_CigarLighter { get; set; } = "1";
    public string FStatus_IS_Mirror { get; set; } = "1";
    public string FStatus_IS_RadioCD { get; set; } = "1";
    public string FStatus_IS_AirCondition { get; set; } = "1";
    public string FStatus_IS_Seats { get; set; } = "1";
    public string FStatus_IS_RoofLamps { get; set; } = "1";
    public string FStatus_IS_RoofMat { get; set; } = "1";
    public string FStatus_IS_FloorPanel { get; set; } = "1";
    public string FStatus_IS_TrimPanel { get; set; } = "1";
    public string FStatus_IS_KeyAndRemote { get; set; } = "1";
    public string FStatus_IS_Filter { get; set; } = "1";
    public string FStatus_SP_SpareWheel { get; set; } = "1";
    public string FStatus_SP_WheelCover { get; set; } = "1";
    public string FStatus_SP_ToolBag { get; set; } = "1";
    public string FStatus_SP_KeyEnvelope { get; set; } = "1";
    public string? FStatus_IA_Km { get; set; } = "0";
    public string FStatus_DA_OriginalCertificate { get; set; } = "0";
    public string FStatus_DA_UserManual { get; set; } = "1";
    public string FStatus_DA_CDGuaranty { get; set; } = "0";
    public string FStatus_DA_GuarantyBooklet { get; set; } = "1";
    public string FStatus_DA_OriginalInvoice { get; set; } = "0";
    public string FStatus_DA_StampedInvoice { get; set; } = "0";
    public string FGPSDvStatus { get; set; } = "1";
    public string? FRemark { get; set; }
    public string? FStatus_IA_Remark { get; set; }
}

/// <summary>DTO cập nhật từng phần Sto_DlvMinutes (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class StoDlvMinutesUpdateReq
{
    public string? PlateNo { get; set; }
    public string? DriverId { get; set; }
    public string? DriverName { get; set; }
    public DateTime? DlvStartDate { get; set; }
    public string? FAddress { get; set; }
    public string? TAddress { get; set; }
    public string? FRemark { get; set; }
    public string? FStatus_IA_Km { get; set; }
    public string? FStatus_IA_Remark { get; set; }
    public string? FGPSDvStatus { get; set; }
    public string? FStatus_OS_Chassis { get; set; }
    public string? FStatus_OS_Paint { get; set; }
    public string? FStatus_OS_Glass { get; set; }
    public string? FStatus_OS_Wipers { get; set; }
    public string? FStatus_OS_Mirrors { get; set; }
    public string? FStatus_OS_LightSystem { get; set; }
    public string? FStatus_OS_Antenna { get; set; }
    public string? FStatus_OS_Logo { get; set; }
    public string? FStatus_OS_Moulding { get; set; }
    public string? FStatus_OS_CementDust { get; set; }
    public string? FStatus_IS_InstrumentPanel { get; set; }
    public string? FStatus_IS_Switchs { get; set; }
    public string? FStatus_IS_Sunvisor { get; set; }
    public string? FStatus_IS_CigarLighter { get; set; }
    public string? FStatus_IS_Mirror { get; set; }
    public string? FStatus_IS_RadioCD { get; set; }
    public string? FStatus_IS_AirCondition { get; set; }
    public string? FStatus_IS_Seats { get; set; }
    public string? FStatus_IS_RoofLamps { get; set; }
    public string? FStatus_IS_RoofMat { get; set; }
    public string? FStatus_IS_FloorPanel { get; set; }
    public string? FStatus_IS_TrimPanel { get; set; }
    public string? FStatus_IS_KeyAndRemote { get; set; }
    public string? FStatus_IS_Filter { get; set; }
    public string? FStatus_SP_SpareWheel { get; set; }
    public string? FStatus_SP_WheelCover { get; set; }
    public string? FStatus_SP_ToolBag { get; set; }
    public string? FStatus_SP_KeyEnvelope { get; set; }
    public string? FStatus_DA_OriginalCertificate { get; set; }
    public string? FStatus_DA_UserManual { get; set; }
    public string? FStatus_DA_CDGuaranty { get; set; }
    public string? FStatus_DA_GuarantyBooklet { get; set; }
    public string? FStatus_DA_OriginalInvoice { get; set; }
    public string? FStatus_DA_StampedInvoice { get; set; }
}

public class StoDlvMinutesConfirmReq
{
    public DateTime DlvEndDate { get; set; } = DateTime.Today;
    public string? TPlateNo { get; set; }
    public string? TDriverId { get; set; }
    public string? TDriverName { get; set; }
    public string? TStatus_IA_Km { get; set; } = "0";
    public string? TRemark { get; set; }
    public string? TStatus_IA_Remark { get; set; }
    public string? TGPSDvStatus { get; set; } = "1";
    public string? GPSDvNo { get; set; }
    public string? GPSDvAddress { get; set; }
    public string? GPSDvResponse { get; set; }
    public string? TStatus_OS_Chassis { get; set; } = "1";
    public string? TStatus_OS_Paint { get; set; } = "1";
    public string? TStatus_OS_Glass { get; set; } = "1";
    public string? TStatus_OS_Wipers { get; set; } = "1";
    public string? TStatus_OS_Mirrors { get; set; } = "1";
    public string? TStatus_OS_LightSystem { get; set; } = "1";
    public string? TStatus_OS_Antenna { get; set; } = "1";
    public string? TStatus_OS_Logo { get; set; } = "1";
    public string? TStatus_OS_Moulding { get; set; } = "1";
    public string? TStatus_OS_CementDust { get; set; } = "1";
    public string? TStatus_IS_InstrumentPanel { get; set; } = "1";
    public string? TStatus_IS_Switchs { get; set; } = "1";
    public string? TStatus_IS_Sunvisor { get; set; } = "1";
    public string? TStatus_IS_CigarLighter { get; set; } = "1";
    public string? TStatus_IS_Mirror { get; set; } = "1";
    public string? TStatus_IS_RadioCD { get; set; } = "1";
    public string? TStatus_IS_AirCondition { get; set; } = "1";
    public string? TStatus_IS_Seats { get; set; } = "1";
    public string? TStatus_IS_RoofLamps { get; set; } = "1";
    public string? TStatus_IS_RoofMat { get; set; } = "1";
    public string? TStatus_IS_FloorPanel { get; set; } = "1";
    public string? TStatus_IS_TrimPanel { get; set; } = "1";
    public string? TStatus_IS_KeyAndRemote { get; set; } = "1";
    public string? TStatus_IS_Filter { get; set; } = "1";
    public string? TStatus_SP_SpareWheel { get; set; } = "1";
    public string? TStatus_SP_WheelCover { get; set; } = "1";
    public string? TStatus_SP_ToolBag { get; set; } = "1";
    public string? TStatus_SP_KeyEnvelope { get; set; } = "1";
    public string? TStatus_DA_OriginalCertificate { get; set; } = "0";
    public string? TStatus_DA_UserManual { get; set; } = "1";
    public string? TStatus_DA_CDGuaranty { get; set; } = "0";
    public string? TStatus_DA_GuarantyBooklet { get; set; } = "1";
    public string? TStatus_DA_OriginalInvoice { get; set; } = "0";
    public string? TStatus_DA_StampedInvoice { get; set; } = "0";
}

public record StoDlvMinutesFeeReq(decimal? TFValReal, decimal? TPValReal, string? TFRemark, string FlagFeeOrPer = "FEE");

public interface IStoDlvMinutesService
{
    Task<string> GetSeqForStoDlvMinutesAsync();
    Task<PagedResult<StoDlvMinutes>> SearchAsync(StoDlvMinutesSearchFilter filter);
    Task<StoDlvMinutes?> GetByIdAsync(int id);
    Task<StoDlvMinutes?> GetByDlvMnNoAsync(string dlvMnNo);
    Task<StoDlvMinutes> CreateHQAsync(StoDlvMinutesCreateReq req, string user);
    Task<StoDlvMinutes> UpdateHQAsync(string dlvMnNo, StoDlvMinutesUpdateReq req, string user);
    Task<StoDlvMinutes> UpdateAfterApproveHQAsync(string dlvMnNo, StoDlvMinutesUpdateReq req, string user);
    Task<StoDlvMinutes> ApproveHQAsync(string dlvMnNo, string user);
    Task<StoDlvMinutes> RejectHQAsync(string dlvMnNo, string user);
    Task<StoDlvMinutes> UpdateFeeOrFineHQAsync(string dlvMnNo, StoDlvMinutesFeeReq req, string user);
    Task<StoDlvMinutes> ConfirmDLAsync(string dlvMnNo, StoDlvMinutesConfirmReq req, string user);
    Task<byte[]> ExportExcelAsync(StoDlvMinutesSearchFilter filter, bool isHq = true);
}

public class StoDlvMinutesService(AppDbContext db) : IStoDlvMinutesService
{
    static StoDlvMinutesService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqForStoDlvMinutesAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}BBGN";
        var existing = await db.StoDlvMinutes.AsNoTracking()
            .Where(x => EF.Functions.Like(x.DlvMnNo, $"{prefix}%"))
            .Select(x => x.DlvMnNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<StoDlvMinutes>> SearchAsync(StoDlvMinutesSearchFilter f)
    {
        var q = db.StoDlvMinutes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DlvMnNo))
        {
            var pat = $"%{f.DlvMnNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DlvMnNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var pat = $"%{f.DealerCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.VIN, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.TranspReqNo))
        {
            var pat = $"%{f.TranspReqNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TranspReqNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.RefOrdNo))
        {
            var pat = $"%{f.RefOrdNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.RefOrdNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.TransporterCode))
        {
            var tcs = f.TransporterCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (tcs.Length > 0) q = q.Where(x => tcs.Contains(x.TransporterCode));
        }
        if (!string.IsNullOrWhiteSpace(f.PlateNo))
        {
            var pat = $"%{f.PlateNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.PlateNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.FDlvMnStatus))
        {
            var sts = f.FDlvMnStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => sts.Contains(x.FDlvMnStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.TDlvMnStatus))
        {
            var sts = f.TDlvMnStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => x.TDlvMnStatus != null && sts.Contains(x.TDlvMnStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.TranspReqType))
        {
            var t = f.TranspReqType.Trim();
            q = q.Where(x => x.TranspReqType == t);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = $"%{f.ModelCode.Trim()}%";
            q = q.Where(x => x.ModelCode != null && EF.Functions.Like(x.ModelCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.FStorageCode))
        {
            var fs = f.FStorageCode.Trim();
            q = q.Where(x => x.FStorageCode == fs);
        }
        if (!string.IsNullOrWhiteSpace(f.TStorageCode))
        {
            var ts = f.TStorageCode.Trim();
            q = q.Where(x => x.TStorageCode == ts);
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
        if (f.DlvStartDateFrom.HasValue)
        {
            var d = f.DlvStartDateFrom.Value.Date;
            q = q.Where(x => x.DlvStartDate >= d);
        }
        if (f.DlvStartDateTo.HasValue)
        {
            var d = f.DlvStartDateTo.Value.Date.AddDays(1);
            q = q.Where(x => x.DlvStartDate < d);
        }
        if (f.DlvEndDateFrom.HasValue)
        {
            var d = f.DlvEndDateFrom.Value.Date;
            q = q.Where(x => x.DlvEndDate >= d);
        }
        if (f.DlvEndDateTo.HasValue)
        {
            var d = f.DlvEndDateTo.Value.Date.AddDays(1);
            q = q.Where(x => x.DlvEndDate < d);
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(pageIndex * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new PagedResult<StoDlvMinutes>(items, total, pageIndex, pageSize);
    }

    public Task<StoDlvMinutes?> GetByIdAsync(int id)
        => db.StoDlvMinutes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<StoDlvMinutes?> GetByDlvMnNoAsync(string dlvMnNo)
    {
        if (string.IsNullOrWhiteSpace(dlvMnNo))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesGetByDlvMnNo_InvalidDlvMnNo", "Số BBGN DlvMnNo không được để trống.");
        var key = dlvMnNo.Trim();
        return db.StoDlvMinutes.AsNoTracking().FirstOrDefaultAsync(x => x.DlvMnNo == key);
    }

    public async Task<StoDlvMinutes> CreateHQAsync(StoDlvMinutesCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidMaster", "Dữ liệu đầu vào Sto_DlvMinutes không hợp lệ.");

        var dlvMnNo = (req.DlvMnNo ?? "").Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();
        var vin = (req.VIN ?? "").Trim();
        var transpReqNo = (req.TranspReqNo ?? "").Trim();
        var transpReqType = (req.TranspReqType ?? "").Trim();
        var refOrdNo = (req.RefOrdNo ?? "").Trim();
        var transporterCode = (req.TransporterCode ?? "").Trim();
        var plateNo = (req.PlateNo ?? "").Trim();
        var driverId = (req.DriverId ?? "").Trim();
        var fStorage = (req.FStorageCode ?? "").Trim();
        var tStorage = (req.TStorageCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(dlvMnNo) || dlvMnNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidDlvMnNo", "Số BBGN (DlvMnNo) không hợp lệ (tối thiểu 5 ký tự).");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidDealerCode", "Mã đại lý DealerCode không được để trống.");
        if (string.IsNullOrWhiteSpace(vin))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidVIN", "Số VIN không được để trống.");
        if (string.IsNullOrWhiteSpace(transpReqNo))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidTranspReqNo", "Số YCVT (TranspReqNo) không được để trống.");
        if (string.IsNullOrWhiteSpace(transpReqType))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidTranspReqType", "Loại YCVT không được để trống.");
        if (string.IsNullOrWhiteSpace(refOrdNo))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidRefOrdNo", "Số lệnh xuất xe RefOrdNo không được để trống.");
        if (string.IsNullOrWhiteSpace(transporterCode))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidTransporterCode", "Mã ĐVVT TransporterCode không được để trống.");
        if (string.IsNullOrWhiteSpace(plateNo))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidPlateNo", "Biển số xe PlateNo không được để trống.");
        if (string.IsNullOrWhiteSpace(driverId))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidDriverId", "Số CCCD lái xe DriverId không được để trống.");
        if (string.IsNullOrWhiteSpace(fStorage) || string.IsNullOrWhiteSpace(tStorage))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidStorageCode", "Kho giao (FStorageCode) và kho nhận (TStorageCode) không được để trống.");

        if (await db.StoDlvMinutes.AnyAsync(x => x.DlvMnNo == dlvMnNo))
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Create_CheckInputMaster", $"Số BBGN '{dlvMnNo}' đã tồn tại.", 409);

        if (await db.StoDlvMinutes.AnyAsync(x => x.VIN == vin && x.TranspReqNo == transpReqNo && x.FDlvMnStatus != StoDlvMinutesConst.Status.Rejected))
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Create_ExistVIN_TranReqNo", $"VIN '{vin}' trong YCVT '{transpReqNo}' đã có BBGN đang mở.", 409);

        var ycvt = await db.StoTranspReqs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.TranspReqNo == transpReqNo);
        if (ycvt != null)
        {
            if (ycvt.TranspReqStatus != StoTranspReqConst.Status.Approved)
                throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Confirm_TransportReqNotFoundOrNotApproved", $"YCVT '{transpReqNo}' chưa được phê duyệt (hiện tại '{ycvt.TranspReqStatus}').", 409);
            if (!ycvt.Details.Any(d => d.VIN == vin))
                throw new CarDomainException("ErridNDMSSales.StoDlvMinutesCreateHQ_InvalidVIN", $"VIN '{vin}' không nằm trong YCVT '{transpReqNo}'.", 409);
        }

        var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == vin);
        var carCar = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == vin);
        var now = DateTime.Now;

        var entity = new StoDlvMinutes
        {
            DlvMnNo = dlvMnNo,
            DealerCode = dealerCode,
            FDealerCode = string.IsNullOrWhiteSpace(req.FDealerCode) ? "HTCVN" : req.FDealerCode.Trim(),
            VIN = vin,
            CarId = carCar?.CarId,
            TranspReqType = transpReqType,
            RefOrdNo = refOrdNo,
            TranspReqNo = transpReqNo,
            TransporterCode = transporterCode,
            TransporterName = req.TransporterName?.Trim() ?? ycvt?.TransporterName,
            PlateNo = plateNo,
            DriverId = driverId,
            DriverName = req.DriverName?.Trim(),
            DriverFullName = req.DriverName?.Trim(),
            DlvStartDate = req.DlvStartDate ?? now.Date,
            ExpectedDlvEndDate = (req.DlvStartDate ?? now.Date).AddDays(3),
            FDlvMnStatus = StoDlvMinutesConst.Status.Pending,
            TDlvMnStatus = StoDlvMinutesConst.Status.Pending,
            FStorageCode = fStorage,
            TStorageCode = tStorage,
            FProvinceCode = req.FProvinceCode?.Trim(),
            FDistrictCode = req.FDistrictCode?.Trim(),
            TProvinceCode = req.TProvinceCode?.Trim(),
            TDistrictCode = req.TDistrictCode?.Trim(),
            FAddress = req.FAddress?.Trim(),
            TAddress = req.TAddress?.Trim(),
            ModelCode = carVin?.ModelCode ?? carCar?.ModelCode,
            SpecCode = carVin?.SpecCode ?? carCar?.SpecCode,
            SpecDescription = carCar?.SpecDescription,
            CVActualSpec = carVin?.ActualSpec,
            EngineNo = carVin?.EngineNo,
            SerialNo = carVin?.SerialNo,
            CVSerialNo = carVin?.SerialNo,
            ColorCode = carVin?.ColorCode ?? carCar?.ColorCode,
            FStatus_OS_Chassis = StdFlag(req.FStatus_OS_Chassis),
            FStatus_OS_Paint = StdFlag(req.FStatus_OS_Paint),
            FStatus_OS_Glass = StdFlag(req.FStatus_OS_Glass),
            FStatus_OS_Wipers = StdFlag(req.FStatus_OS_Wipers),
            FStatus_OS_Mirrors = StdFlag(req.FStatus_OS_Mirrors),
            FStatus_OS_LightSystem = StdFlag(req.FStatus_OS_LightSystem),
            FStatus_OS_Antenna = StdFlag(req.FStatus_OS_Antenna),
            FStatus_OS_Logo = StdFlag(req.FStatus_OS_Logo),
            FStatus_OS_Moulding = StdFlag(req.FStatus_OS_Moulding),
            FStatus_OS_CementDust = StdFlag(req.FStatus_OS_CementDust),
            FStatus_IS_InstrumentPanel = StdFlag(req.FStatus_IS_InstrumentPanel),
            FStatus_IS_Switchs = StdFlag(req.FStatus_IS_Switchs),
            FStatus_IS_Sunvisor = StdFlag(req.FStatus_IS_Sunvisor),
            FStatus_IS_CigarLighter = StdFlag(req.FStatus_IS_CigarLighter),
            FStatus_IS_Mirror = StdFlag(req.FStatus_IS_Mirror),
            FStatus_IS_RadioCD = StdFlag(req.FStatus_IS_RadioCD),
            FStatus_IS_AirCondition = StdFlag(req.FStatus_IS_AirCondition),
            FStatus_IS_Seats = StdFlag(req.FStatus_IS_Seats),
            FStatus_IS_RoofLamps = StdFlag(req.FStatus_IS_RoofLamps),
            FStatus_IS_RoofMat = StdFlag(req.FStatus_IS_RoofMat),
            FStatus_IS_FloorPanel = StdFlag(req.FStatus_IS_FloorPanel),
            FStatus_IS_TrimPanel = StdFlag(req.FStatus_IS_TrimPanel),
            FStatus_IS_KeyAndRemote = StdFlag(req.FStatus_IS_KeyAndRemote),
            FStatus_IS_Filter = StdFlag(req.FStatus_IS_Filter),
            FStatus_SP_SpareWheel = StdFlag(req.FStatus_SP_SpareWheel),
            FStatus_SP_WheelCover = StdFlag(req.FStatus_SP_WheelCover),
            FStatus_SP_ToolBag = StdFlag(req.FStatus_SP_ToolBag),
            FStatus_SP_KeyEnvelope = StdFlag(req.FStatus_SP_KeyEnvelope),
            FStatus_IA_Km = string.IsNullOrWhiteSpace(req.FStatus_IA_Km) ? "0" : req.FStatus_IA_Km.Trim(),
            FStatus_DA_OriginalCertificate = StdFlag(req.FStatus_DA_OriginalCertificate, "0"),
            FStatus_DA_UserManual = StdFlag(req.FStatus_DA_UserManual),
            FStatus_DA_CDGuaranty = StdFlag(req.FStatus_DA_CDGuaranty, "0"),
            FStatus_DA_GuarantyBooklet = StdFlag(req.FStatus_DA_GuarantyBooklet),
            FStatus_DA_OriginalInvoice = StdFlag(req.FStatus_DA_OriginalInvoice, "0"),
            FStatus_DA_StampedInvoice = StdFlag(req.FStatus_DA_StampedInvoice, "0"),
            FGPSDvStatus = StdFlag(req.FGPSDvStatus),
            FRemark = req.FRemark?.Trim(),
            FStatus_IA_Remark = req.FStatus_IA_Remark?.Trim(),
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };

        db.StoDlvMinutes.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public Task<StoDlvMinutes> UpdateHQAsync(string dlvMnNo, StoDlvMinutesUpdateReq req, string user)
        => UpdateCoreAsync(dlvMnNo, req, isCorrectAfterApprove: false, user);

    public Task<StoDlvMinutes> UpdateAfterApproveHQAsync(string dlvMnNo, StoDlvMinutesUpdateReq req, string user)
        => UpdateCoreAsync(dlvMnNo, req, isCorrectAfterApprove: true, user);

    private async Task<StoDlvMinutes> UpdateCoreAsync(string dlvMnNo, StoDlvMinutesUpdateReq req, bool isCorrectAfterApprove, string user)
    {
        var key = (dlvMnNo ?? "").Trim();
        var entity = await db.StoDlvMinutes.FirstOrDefaultAsync(x => x.DlvMnNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesGetByDlvMnNo_DlvMinutesNotFound", $"Không tìm thấy BBGN '{key}'.", 404);

        var expectedStatus = isCorrectAfterApprove ? StoDlvMinutesConst.Status.Approved : StoDlvMinutesConst.Status.Pending;
        if (entity.FDlvMnStatus != expectedStatus)
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Confirm_InvalidStatus", $"BBGN '{key}' có trạng thái '{entity.FDlvMnStatus}', yêu cầu '{expectedStatus}'.", 409);

        var now = DateTime.Now;
        entity.PlateNo = string.IsNullOrWhiteSpace(req.PlateNo) ? entity.PlateNo : req.PlateNo.Trim();
        entity.DriverId = string.IsNullOrWhiteSpace(req.DriverId) ? entity.DriverId : req.DriverId.Trim();
        entity.DriverName = req.DriverName ?? entity.DriverName;
        entity.DriverFullName = req.DriverName ?? entity.DriverFullName;
        entity.DlvStartDate = req.DlvStartDate ?? entity.DlvStartDate;
        entity.FAddress = req.FAddress ?? entity.FAddress;
        entity.TAddress = req.TAddress ?? entity.TAddress;
        entity.FRemark = req.FRemark ?? entity.FRemark;
        entity.FStatus_IA_Km = req.FStatus_IA_Km ?? entity.FStatus_IA_Km;
        entity.FStatus_IA_Remark = req.FStatus_IA_Remark ?? entity.FStatus_IA_Remark;
        if (!string.IsNullOrWhiteSpace(req.FGPSDvStatus)) entity.FGPSDvStatus = StdFlag(req.FGPSDvStatus);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_Chassis)) entity.FStatus_OS_Chassis = StdFlag(req.FStatus_OS_Chassis);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_Paint)) entity.FStatus_OS_Paint = StdFlag(req.FStatus_OS_Paint);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_Glass)) entity.FStatus_OS_Glass = StdFlag(req.FStatus_OS_Glass);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_Wipers)) entity.FStatus_OS_Wipers = StdFlag(req.FStatus_OS_Wipers);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_Mirrors)) entity.FStatus_OS_Mirrors = StdFlag(req.FStatus_OS_Mirrors);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_LightSystem)) entity.FStatus_OS_LightSystem = StdFlag(req.FStatus_OS_LightSystem);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_Antenna)) entity.FStatus_OS_Antenna = StdFlag(req.FStatus_OS_Antenna);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_Logo)) entity.FStatus_OS_Logo = StdFlag(req.FStatus_OS_Logo);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_Moulding)) entity.FStatus_OS_Moulding = StdFlag(req.FStatus_OS_Moulding);
        if (!string.IsNullOrWhiteSpace(req.FStatus_OS_CementDust)) entity.FStatus_OS_CementDust = StdFlag(req.FStatus_OS_CementDust);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_InstrumentPanel)) entity.FStatus_IS_InstrumentPanel = StdFlag(req.FStatus_IS_InstrumentPanel);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_Switchs)) entity.FStatus_IS_Switchs = StdFlag(req.FStatus_IS_Switchs);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_Sunvisor)) entity.FStatus_IS_Sunvisor = StdFlag(req.FStatus_IS_Sunvisor);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_CigarLighter)) entity.FStatus_IS_CigarLighter = StdFlag(req.FStatus_IS_CigarLighter);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_Mirror)) entity.FStatus_IS_Mirror = StdFlag(req.FStatus_IS_Mirror);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_RadioCD)) entity.FStatus_IS_RadioCD = StdFlag(req.FStatus_IS_RadioCD);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_AirCondition)) entity.FStatus_IS_AirCondition = StdFlag(req.FStatus_IS_AirCondition);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_Seats)) entity.FStatus_IS_Seats = StdFlag(req.FStatus_IS_Seats);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_RoofLamps)) entity.FStatus_IS_RoofLamps = StdFlag(req.FStatus_IS_RoofLamps);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_RoofMat)) entity.FStatus_IS_RoofMat = StdFlag(req.FStatus_IS_RoofMat);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_FloorPanel)) entity.FStatus_IS_FloorPanel = StdFlag(req.FStatus_IS_FloorPanel);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_TrimPanel)) entity.FStatus_IS_TrimPanel = StdFlag(req.FStatus_IS_TrimPanel);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_KeyAndRemote)) entity.FStatus_IS_KeyAndRemote = StdFlag(req.FStatus_IS_KeyAndRemote);
        if (!string.IsNullOrWhiteSpace(req.FStatus_IS_Filter)) entity.FStatus_IS_Filter = StdFlag(req.FStatus_IS_Filter);
        if (!string.IsNullOrWhiteSpace(req.FStatus_SP_SpareWheel)) entity.FStatus_SP_SpareWheel = StdFlag(req.FStatus_SP_SpareWheel);
        if (!string.IsNullOrWhiteSpace(req.FStatus_SP_WheelCover)) entity.FStatus_SP_WheelCover = StdFlag(req.FStatus_SP_WheelCover);
        if (!string.IsNullOrWhiteSpace(req.FStatus_SP_ToolBag)) entity.FStatus_SP_ToolBag = StdFlag(req.FStatus_SP_ToolBag);
        if (!string.IsNullOrWhiteSpace(req.FStatus_SP_KeyEnvelope)) entity.FStatus_SP_KeyEnvelope = StdFlag(req.FStatus_SP_KeyEnvelope);
        if (!string.IsNullOrWhiteSpace(req.FStatus_DA_OriginalCertificate)) entity.FStatus_DA_OriginalCertificate = StdFlag(req.FStatus_DA_OriginalCertificate, "0");
        if (!string.IsNullOrWhiteSpace(req.FStatus_DA_UserManual)) entity.FStatus_DA_UserManual = StdFlag(req.FStatus_DA_UserManual);
        if (!string.IsNullOrWhiteSpace(req.FStatus_DA_CDGuaranty)) entity.FStatus_DA_CDGuaranty = StdFlag(req.FStatus_DA_CDGuaranty, "0");
        if (!string.IsNullOrWhiteSpace(req.FStatus_DA_GuarantyBooklet)) entity.FStatus_DA_GuarantyBooklet = StdFlag(req.FStatus_DA_GuarantyBooklet);
        if (!string.IsNullOrWhiteSpace(req.FStatus_DA_OriginalInvoice)) entity.FStatus_DA_OriginalInvoice = StdFlag(req.FStatus_DA_OriginalInvoice, "0");
        if (!string.IsNullOrWhiteSpace(req.FStatus_DA_StampedInvoice)) entity.FStatus_DA_StampedInvoice = StdFlag(req.FStatus_DA_StampedInvoice, "0");

        if (isCorrectAfterApprove)
        {
            entity.CorrectDate = now;
            entity.CorrectBy = user;
        }
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<StoDlvMinutes> ApproveHQAsync(string dlvMnNo, string user)
    {
        var key = (dlvMnNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesApproveHQ_InvalidDlvMnNo", "Số BBGN không được để trống.");

        var entity = await db.StoDlvMinutes.FirstOrDefaultAsync(x => x.DlvMnNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesGetByDlvMnNo_DlvMinutesNotFound", $"Không tìm thấy BBGN '{key}'.", 404);

        if (entity.FDlvMnStatus != StoDlvMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Confirm_InvalidStatus", $"BBGN '{key}' đang ở trạng thái '{entity.FDlvMnStatus}', chỉ duyệt từ P.", 409);

        if (entity.DlvStartDate.Date > DateTime.Today)
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderDetailUpdate_InvalidDeliveryOutDate", $"Ngày xuất kho/giao xe ({entity.DlvStartDate:yyyy-MM-dd}) không được lớn hơn ngày hiện tại.");

        var now = DateTime.Now;
        entity.FDlvMnStatus = StoDlvMinutesConst.Status.Approved;
        entity.FApprovedDate = now.Date;
        entity.FApprovedBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        // CRITICAL Side-effect LIVE (Storage.cs:6336-6396): cập nhật CarDeliveryOrderDetail.DeliveryOutDate = DlvStartDate
        var dod = await db.CarDeliveryOrderDetails.FirstOrDefaultAsync(x => x.DeliveryOrderNo == entity.RefOrdNo && x.DeliveryVIN == entity.VIN);
        if (dod != null)
        {
            dod.DeliveryOutDate = entity.DlvStartDate.Date;
            dod.LogLUDateTime = now;
            dod.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<StoDlvMinutes> RejectHQAsync(string dlvMnNo, string user)
    {
        var key = (dlvMnNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesRejectHQ_InvalidDlvMnNo", "Số BBGN không được để trống.");

        var entity = await db.StoDlvMinutes.FirstOrDefaultAsync(x => x.DlvMnNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesGetByDlvMnNo_DlvMinutesNotFound", $"Không tìm thấy BBGN '{key}'.", 404);

        if (entity.FDlvMnStatus != StoDlvMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Approve_InvalidTransportReqStatus", $"BBGN '{key}' phải ở trạng thái P mới được từ chối.", 409);

        if (entity.TDlvMnStatus == StoDlvMinutesConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Confirm_InvalidStatus", $"BBGN '{key}' đã xác nhận nơi nhận (A), không thể hủy duyệt.", 409);

        var now = DateTime.Now;
        entity.FDlvMnStatus = StoDlvMinutesConst.Status.Rejected;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<StoDlvMinutes> UpdateFeeOrFineHQAsync(string dlvMnNo, StoDlvMinutesFeeReq req, string user)
    {
        var key = (dlvMnNo ?? "").Trim();
        var flag = (req.FlagFeeOrPer ?? "FEE").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException(
                flag == "PER" ? "ErridNDMSSales.StoDlvMinutesUpdateFineHQ_InvalidDlvMnNo" : "ErridNDMSSales.StoDlvMinutesUpdateFeeHQ_InvalidDlvMnNo",
                "Số BBGN không được để trống.");

        if (flag != "FEE" && flag != "PER")
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_InputFee_InvalidFeeOrPer", "FlagFeeOrPer phải là FEE hoặc PER.");

        var entity = await db.StoDlvMinutes.FirstOrDefaultAsync(x => x.DlvMnNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesGetByDlvMnNo_DlvMinutesNotFound", $"Không tìm thấy BBGN '{key}'.", 404);

        if (flag == "FEE")
        {
            if (!req.TFValReal.HasValue || req.TFValReal.Value < 0)
                throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_InputFee_InvalidTFValReal", "Cước phí thực tế (TFValReal) phải >= 0.");
            entity.TFValReal = req.TFValReal.Value;
        }
        else
        {
            if (!req.TPValReal.HasValue || req.TPValReal.Value < 0)
                throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_InputFee_InvalidTPValReal", "Phạt thực tế (TPValReal) phải >= 0.");
            entity.TPValReal = req.TPValReal.Value;
        }

        var now = DateTime.Now;
        entity.TFRemark = req.TFRemark ?? entity.TFRemark;
        entity.TFInputDate = now;
        entity.TFInputBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<StoDlvMinutes> ConfirmDLAsync(string dlvMnNo, StoDlvMinutesConfirmReq req, string user)
    {
        var key = (dlvMnNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesConfirmDL_InvalidDlvMnNo", "Số BBGN không được để trống.");

        var entity = await db.StoDlvMinutes.FirstOrDefaultAsync(x => x.DlvMnNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesGetByDlvMnNo_DlvMinutesNotFound", $"Không tìm thấy BBGN '{key}'.", 404);

        if (entity.FDlvMnStatus != StoDlvMinutesConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Confirm_InvalidStatus", $"BBGN '{key}' chưa được duyệt nơi giao (FDlvMnStatus='{entity.FDlvMnStatus}').", 409);

        if (entity.TDlvMnStatus == StoDlvMinutesConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.Sto_DlvMinutes_Confirm_InvalidStatus", $"BBGN '{key}' đã được xác nhận nơi nhận trước đó.", 409);

        if (req.DlvEndDate.Date < entity.DlvStartDate.Date)
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesConfirmDL_InvalidDlvEndDate", $"Ngày nhận xe ({req.DlvEndDate:yyyy-MM-dd}) không được nhỏ hơn ngày giao xe ({entity.DlvStartDate:yyyy-MM-dd}).");

        if (!string.IsNullOrWhiteSpace(req.TStatus_IA_Km) && (!decimal.TryParse(req.TStatus_IA_Km, out var km) || km < 0))
            throw new CarDomainException("ErridNDMSSales.StoDlvMinutesConfirmDL_InvalidTStatus_IA_Km", "Số KM nơi nhận (TStatus_IA_Km) phải là số >= 0.");

        var now = DateTime.Now;
        entity.DlvEndDate = req.DlvEndDate.Date;
        entity.TDlvMnStatus = StoDlvMinutesConst.Status.Approved;
        entity.TApprovedDate = now.Date;
        entity.TApprovedBy = user;
        entity.TPlateNo = req.TPlateNo?.Trim() ?? entity.PlateNo;
        entity.TDriverId = req.TDriverId?.Trim() ?? entity.DriverId;
        entity.TDriverName = req.TDriverName?.Trim() ?? entity.DriverName;
        entity.TStatus_IA_Km = string.IsNullOrWhiteSpace(req.TStatus_IA_Km) ? entity.FStatus_IA_Km : req.TStatus_IA_Km.Trim();
        entity.TRemark = req.TRemark?.Trim();
        entity.TStatus_IA_Remark = req.TStatus_IA_Remark?.Trim();
        entity.TGPSDvStatus = StdFlag(req.TGPSDvStatus);
        entity.GPSDvNo = req.GPSDvNo?.Trim();
        entity.GPSDvAddress = req.GPSDvAddress?.Trim();
        entity.GPSDvResponse = req.GPSDvResponse?.Trim();
        entity.TStatus_OS_Chassis = StdFlag(req.TStatus_OS_Chassis);
        entity.TStatus_OS_Paint = StdFlag(req.TStatus_OS_Paint);
        entity.TStatus_OS_Glass = StdFlag(req.TStatus_OS_Glass);
        entity.TStatus_OS_Wipers = StdFlag(req.TStatus_OS_Wipers);
        entity.TStatus_OS_Mirrors = StdFlag(req.TStatus_OS_Mirrors);
        entity.TStatus_OS_LightSystem = StdFlag(req.TStatus_OS_LightSystem);
        entity.TStatus_OS_Antenna = StdFlag(req.TStatus_OS_Antenna);
        entity.TStatus_OS_Logo = StdFlag(req.TStatus_OS_Logo);
        entity.TStatus_OS_Moulding = StdFlag(req.TStatus_OS_Moulding);
        entity.TStatus_OS_CementDust = StdFlag(req.TStatus_OS_CementDust);
        entity.TStatus_IS_InstrumentPanel = StdFlag(req.TStatus_IS_InstrumentPanel);
        entity.TStatus_IS_Switchs = StdFlag(req.TStatus_IS_Switchs);
        entity.TStatus_IS_Sunvisor = StdFlag(req.TStatus_IS_Sunvisor);
        entity.TStatus_IS_CigarLighter = StdFlag(req.TStatus_IS_CigarLighter);
        entity.TStatus_IS_Mirror = StdFlag(req.TStatus_IS_Mirror);
        entity.TStatus_IS_RadioCD = StdFlag(req.TStatus_IS_RadioCD);
        entity.TStatus_IS_AirCondition = StdFlag(req.TStatus_IS_AirCondition);
        entity.TStatus_IS_Seats = StdFlag(req.TStatus_IS_Seats);
        entity.TStatus_IS_RoofLamps = StdFlag(req.TStatus_IS_RoofLamps);
        entity.TStatus_IS_RoofMat = StdFlag(req.TStatus_IS_RoofMat);
        entity.TStatus_IS_FloorPanel = StdFlag(req.TStatus_IS_FloorPanel);
        entity.TStatus_IS_TrimPanel = StdFlag(req.TStatus_IS_TrimPanel);
        entity.TStatus_IS_KeyAndRemote = StdFlag(req.TStatus_IS_KeyAndRemote);
        entity.TStatus_IS_Filter = StdFlag(req.TStatus_IS_Filter);
        entity.TStatus_SP_SpareWheel = StdFlag(req.TStatus_SP_SpareWheel);
        entity.TStatus_SP_WheelCover = StdFlag(req.TStatus_SP_WheelCover);
        entity.TStatus_SP_ToolBag = StdFlag(req.TStatus_SP_ToolBag);
        entity.TStatus_SP_KeyEnvelope = StdFlag(req.TStatus_SP_KeyEnvelope);
        entity.TStatus_DA_OriginalCertificate = StdFlag(req.TStatus_DA_OriginalCertificate, "0");
        entity.TStatus_DA_UserManual = StdFlag(req.TStatus_DA_UserManual);
        entity.TStatus_DA_CDGuaranty = StdFlag(req.TStatus_DA_CDGuaranty, "0");
        entity.TStatus_DA_GuarantyBooklet = StdFlag(req.TStatus_DA_GuarantyBooklet);
        entity.TStatus_DA_OriginalInvoice = StdFlag(req.TStatus_DA_OriginalInvoice, "0");
        entity.TStatus_DA_StampedInvoice = StdFlag(req.TStatus_DA_StampedInvoice, "0");
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        // Side-effect LIVE: cập nhật CarDeliveryOrderDetail.DeliveryEndDate + CarCar.DeliveryStatus = F
        var dod = await db.CarDeliveryOrderDetails.FirstOrDefaultAsync(x => x.DeliveryOrderNo == entity.RefOrdNo && x.DeliveryVIN == entity.VIN);
        if (dod != null)
        {
            dod.DeliveryEndDate = req.DlvEndDate.Date;
            dod.ConfirmStatus = CarDeliveryOrderConst.Status.Finished;
            dod.LogLUDateTime = now;
            dod.LogLUBy = user;
        }
        var car = await db.CarCars.FirstOrDefaultAsync(x => x.VIN == entity.VIN);
        if (car != null && car.DeliveryStatus is "A" or "A2" or "P")
        {
            car.DeliveryStatus = CarCarConst.Stage.Finished;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<byte[]> ExportExcelAsync(StoDlvMinutesSearchFilter filter, bool isHq = true)
    {
        var res = await SearchAsync(new StoDlvMinutesSearchFilter
        {
            DlvMnNo = filter.DlvMnNo,
            DealerCode = filter.DealerCode,
            VIN = filter.VIN,
            TranspReqNo = filter.TranspReqNo,
            RefOrdNo = filter.RefOrdNo,
            TransporterCode = filter.TransporterCode,
            FDlvMnStatus = filter.FDlvMnStatus,
            TDlvMnStatus = filter.TDlvMnStatus,
            DlvStartDateFrom = filter.DlvStartDateFrom,
            DlvStartDateTo = filter.DlvStartDateTo,
            PageIndex = 0,
            PageSize = 200
        });

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add(isHq ? "Sto_DlvMinutes_HQ" : "Sto_DlvMinutes_DL");
        string[] headers = ["STT", "DlvMnNo", "DealerCode", "VIN", "RefOrdNo", "TranspReqNo", "TransporterCode", "PlateNo", "DlvStartDate", "DlvEndDate", "FDlvMnStatus", "TDlvMnStatus", "TFValReal", "TPValReal"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2, stt = 0;
        foreach (var m in res.Items)
        {
            stt++;
            ws.Cells[r, 1].Value = stt;
            ws.Cells[r, 2].Value = m.DlvMnNo;
            ws.Cells[r, 3].Value = m.DealerCode;
            ws.Cells[r, 4].Value = m.VIN;
            ws.Cells[r, 5].Value = m.RefOrdNo;
            ws.Cells[r, 6].Value = m.TranspReqNo;
            ws.Cells[r, 7].Value = m.TransporterCode;
            ws.Cells[r, 8].Value = m.PlateNo;
            ws.Cells[r, 9].Value = m.DlvStartDate.ToString("yyyy-MM-dd");
            ws.Cells[r, 10].Value = m.DlvEndDate?.ToString("yyyy-MM-dd");
            ws.Cells[r, 11].Value = m.FDlvMnStatus;
            ws.Cells[r, 12].Value = m.TDlvMnStatus;
            ws.Cells[r, 13].Value = m.TFValReal;
            ws.Cells[r, 14].Value = m.TPValReal;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private static string StdFlag(string? val, string def = "1")
    {
        if (string.IsNullOrWhiteSpace(val)) return def;
        var v = val.Trim();
        return v.Equals("true", StringComparison.OrdinalIgnoreCase) || v == "1" ? "1" : "0";
    }
}
