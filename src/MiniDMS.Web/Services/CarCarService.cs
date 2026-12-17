using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc tìm kiếm Car_Car — hợp nhất filter từ CarCarController.cs:
/// SearchHQ (54 filter, :16747), SearchDL (34 filter, :16843), SearchWHForLXX (:902),
/// SearchWHHQForCarCancel (:623), SearchWHForMapVinHQ (:5417), SearchWHForUnMapVinHQ (:5116).
/// </summary>
public class CarCarSearchFilter
{
    public string? KeyWord { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public string? SpecCode { get; set; }
    public string? DealerCode { get; set; }
    public string? DlrCtrNo { get; set; }
    /// <summary>'1' = đã có HĐ đại lý, '0' = chưa có (CarCarController.cs:17352).</summary>
    public string? DealerContractNoStatus { get; set; }
    public string? SOCode { get; set; }
    /// <summary>'1' = đã map VIN (VIN not null), '0' = chưa map (CarCarController.cs:17339).</summary>
    public string? FlagMappedVIN { get; set; }
    /// <summary>'1' = hoạt động (FlagActive='1'), '0' = đã hủy (FlagActive='0') (CarCarController.cs:17391).</summary>
    public string? CancelStatus { get; set; }
    public string? FlagAllowChangeVIN { get; set; }
    public string? FlagEarlyCancel { get; set; }
    public string? FlagMapVIN { get; set; }
    public string? FlagisHTC { get; set; }
    public string? FlagCarDeliveryOrder { get; set; }
    public string? FlagTestCar { get; set; }
    public string? DeliveryStatus { get; set; }
    public string? PaymentStatus { get; set; }
    public string? CPTCStatus { get; set; }
    public string? TTCStatus { get; set; }
    public string? Storage { get; set; }
    public string? OrderMonthFrom { get; set; }
    public string? OrderMonthTo { get; set; }
    /// <summary>'1' = VIN đã có ngày thông quan, '0' = chưa có (CarCarController.cs:17399).</summary>
    public string? AbleCCDate { get; set; }
    public decimal? PaymentPercentFrom { get; set; }
    public decimal? PaymentPercentTo { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? MapVinDateFrom { get; set; }
    public DateTime? MapVinDateTo { get; set; }
    public DateTime? ApprovedDateFrom { get; set; }
    public DateTime? ApprovedDateTo { get; set; }
    /// <summary>Hợp đồng tương thích Main/WH DB của DMS.Sales (MiniDMS dùng 1 DB).</summary>
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

/// <summary>Dòng trả về Car_Car kèm trường JOIN từ Car_VIN (mirror Car_Car.cs:46-96).</summary>
public record CarCarJoinedRow(CarCar Car, CarVin? Vin);

public record MapVinPairReq(string CarId, string VIN);
public record UpdateStatusItemReq(string CarId, string? CPTCStatus, string? TTCStatus, string? TypeStatus = null);
public record UpdateColorItemReq(string CarId, string ColorCodeNew);
public record UpdateSpecItemReq(string CarId, string SpecCodeNew);
public record UpdatePriceRankingReq(string CarId, decimal? UnitPriceActualNew, int? MapVINRankingNew, string? CheckTestCar = "0");
public record CancelCarReq(string CarId, string CarCancelType, string? CarCancelRemark);

/// <summary>DTO cập nhật từng phần Car_Car (chống wipe cột khi partial PUT — Audit #1).</summary>
public class CarCarPatchReq
{
    public string? DealerCode { get; set; }
    public string? DlrCtrNo { get; set; }
    public string? FlagDealerContractDMS40 { get; set; }
    public string? SOCode { get; set; }
    public string? SPCode { get; set; }
    public string? WorkOrderNoTemp { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public DateTime? DepositDutyEndDate { get; set; }
    public DateTime? GrtEndDate { get; set; }
    public string? OrderMonth { get; set; }
    public string? ModelCode { get; set; }
    public string? RootSpec { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? AssemblyStatus { get; set; }
    public int? MapVINRanking { get; set; }
    public string? MapVINType { get; set; }
    public string? MapByAreaRootCode { get; set; }
    public string? FlagAllowChangeVIN { get; set; }
    public string? ATMVNo { get; set; }
    public string? ATMVType { get; set; }
    public decimal? UnitPriceInit { get; set; }
    public decimal? UnitPriceActual { get; set; }
    public decimal? TInvoicePrice { get; set; }
    public string? PaymentStatus { get; set; }
    public decimal? DutyCompletePercent { get; set; }
    public DateTime? TotalCompletedDate { get; set; }
    public string? CPTCStatus { get; set; }
    public string? TTCStatus { get; set; }
    public string? FlagPmtDelayDone { get; set; }
    public int? TermActual { get; set; }
    public DateTime? DateStart { get; set; }
    public DateTime? DateEnd { get; set; }
    public string? DeliveryStatus { get; set; }
    public string? FlagCarDeliveryOrder { get; set; }
    public string? FlagEarlyCancel { get; set; }
    public string? FlagInvoiceAdj { get; set; }
    public string? FlagisHTC { get; set; }
    public string? FlagTestCar { get; set; }
    public string? Remark { get; set; }
}

public interface ICarCarService
{
    Task<PagedResult<CarCarJoinedRow>> SearchAsync(CarCarSearchFilter filter);
    Task<CarCarJoinedRow?> GetByIdAsync(int id);
    Task<CarCarJoinedRow?> GetByCarIdAsync(string carId);
    Task<CarCar> CreateAsync(CarCar model, string user);
    Task<CarCar> UpdateFullAsync(int id, CarCar input, string user);
    Task<CarCar> UpdateFullByCarIdAsync(string carId, CarCar input, string user);
    Task<CarCar> PatchByCarIdAsync(string carId, CarCarPatchReq patch, string user);

    // Các nghiệp vụ mutation lõi port 1:1 từ CarCarController.cs → Biz LIVE:
    Task<int> MapVinAsync(List<MapVinPairReq> pairs, string user);
    Task<int> UnmapVinAsync(List<string> carIds, string user);
    Task<CarCar> DisableMapVinAsync(string carId, string user);
    Task<int> UpdateStatusAsync(List<UpdateStatusItemReq> items, string user);
    Task<int> UpdateColorAsync(List<UpdateColorItemReq> items, string user);
    Task<int> UpdateSpecMultiAsync(List<UpdateSpecItemReq> items, string user);
    Task<CarCar> ReactiveCarAsync(string carId, string user);
    Task<CarCar> CancelCarAsync(CancelCarReq req, string user);
    Task<CarCar> UpdatePriceAndRankingAsync(UpdatePriceRankingReq req, string user);
}

/// <summary>
/// Service nghiệp vụ Car_Car — port 1:1 từ CarCarController.cs + MapVIN.cs + Car.1.cs + Master.Car.1.cs.
/// Mọi lọc chuỗi dùng EF.Functions.Like để không phân biệt hoa/thường trên SQLite.
/// </summary>
public class CarCarService(AppDbContext db) : ICarCarService
{
    public async Task<PagedResult<CarCarJoinedRow>> SearchAsync(CarCarSearchFilter f)
    {
        var q = db.CarCars.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var p = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CarId, p)
                || (x.VIN != null && EF.Functions.Like(x.VIN, p))
                || (x.SOCode != null && EF.Functions.Like(x.SOCode, p))
                || EF.Functions.Like(x.DealerCode, p));
        }

        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var p = $"%{f.CarId.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CarId, p));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var p = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.VIN != null && EF.Functions.Like(x.VIN, p));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var p = $"%{f.ModelCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.ModelCode, p));
        }
        if (!string.IsNullOrWhiteSpace(f.ColorCode))
        {
            var p = $"%{f.ColorCode.Trim()}%";
            q = q.Where(x => x.ColorCode != null && EF.Functions.Like(x.ColorCode, p));
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var p = $"%{f.SpecCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.SpecCode, p));
        }
        // CarCarController.cs:17142: DealerCode dùng "=" (case-insensitive trên SQLite bằng Like không wildcard)
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var d = f.DealerCode.Trim();
            q = q.Where(x => EF.Functions.Like(x.DealerCode, d));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var p = $"%{f.DlrCtrNo.Trim()}%";
            q = q.Where(x => x.DlrCtrNo != null && EF.Functions.Like(x.DlrCtrNo, p));
        }
        if (f.DealerContractNoStatus == "1")
            q = q.Where(x => x.DlrCtrNo != null && x.DlrCtrNo != "");
        else if (f.DealerContractNoStatus == "0")
            q = q.Where(x => x.DlrCtrNo == null || x.DlrCtrNo == "");

        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var p = $"%{f.SOCode.Trim()}%";
            q = q.Where(x => x.SOCode != null && EF.Functions.Like(x.SOCode, p));
        }
        if (f.FlagMappedVIN == "1")
            q = q.Where(x => x.VIN != null && x.VIN != "");
        else if (f.FlagMappedVIN == "0")
            q = q.Where(x => x.VIN == null || x.VIN == "");

        if (!string.IsNullOrWhiteSpace(f.CancelStatus))
        {
            var cs = f.CancelStatus.Trim();
            q = q.Where(x => x.FlagActive == cs);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagAllowChangeVIN))
            q = q.Where(x => x.FlagAllowChangeVIN == f.FlagAllowChangeVIN.Trim());

        if (f.FlagEarlyCancel == "1")
        {
            var threshold = DateTime.Today.AddDays(7);
            q = q.Where(x => x.FlagEarlyCancel == "1" || (x.DepositDutyEndDate != null && x.DepositDutyEndDate <= threshold));
        }
        else if (f.FlagEarlyCancel == "0")
        {
            // Audit #3: loại thêm xe sắp đến hạn đặt cọc <= Today + 7
            var threshold = DateTime.Today.AddDays(7);
            q = q.Where(x => x.FlagEarlyCancel == "0" && (x.DepositDutyEndDate == null || x.DepositDutyEndDate > threshold));
        }

        if (f.FlagMapVIN == "1")
            q = q.Where(x => x.MapVINDate != null);
        else if (f.FlagMapVIN == "0")
            q = q.Where(x => x.MapVINDate == null);

        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
            q = q.Where(x => x.FlagisHTC == f.FlagisHTC.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagCarDeliveryOrder))
            q = q.Where(x => x.FlagCarDeliveryOrder == f.FlagCarDeliveryOrder.Trim());
        if (!string.IsNullOrWhiteSpace(f.FlagTestCar))
            q = q.Where(x => x.FlagTestCar == f.FlagTestCar.Trim());
        if (!string.IsNullOrWhiteSpace(f.DeliveryStatus))
            q = q.Where(x => EF.Functions.Like(x.DeliveryStatus, f.DeliveryStatus.Trim()));
        if (!string.IsNullOrWhiteSpace(f.PaymentStatus))
            q = q.Where(x => EF.Functions.Like(x.PaymentStatus, f.PaymentStatus.Trim()));
        if (!string.IsNullOrWhiteSpace(f.CPTCStatus))
            q = q.Where(x => x.CPTCStatus == f.CPTCStatus.Trim());
        if (!string.IsNullOrWhiteSpace(f.TTCStatus))
            q = q.Where(x => x.TTCStatus == f.TTCStatus.Trim());

        if (!string.IsNullOrWhiteSpace(f.OrderMonthFrom))
            q = q.Where(x => x.OrderMonth != null && string.Compare(x.OrderMonth, f.OrderMonthFrom.Trim()) >= 0);
        if (!string.IsNullOrWhiteSpace(f.OrderMonthTo))
            q = q.Where(x => x.OrderMonth != null && string.Compare(x.OrderMonth, f.OrderMonthTo.Trim()) <= 0);

        if (f.PaymentPercentFrom.HasValue)
            q = q.Where(x => x.DutyCompletePercent >= f.PaymentPercentFrom.Value);
        if (f.PaymentPercentTo.HasValue)
            q = q.Where(x => x.DutyCompletePercent <= f.PaymentPercentTo.Value);

        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.MapVinDateFrom.HasValue)
            q = q.Where(x => x.MapVINDate >= f.MapVinDateFrom.Value.Date);
        if (f.MapVinDateTo.HasValue)
            q = q.Where(x => x.MapVINDate <= f.MapVinDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.ApprovedDateFrom.HasValue)
            q = q.Where(x => x.ApprovedDate >= f.ApprovedDateFrom.Value.Date);
        if (f.ApprovedDateTo.HasValue)
            q = q.Where(x => x.ApprovedDate <= f.ApprovedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        // Join filter tới Car_VIN: Storage & AbleCCDate
        if (!string.IsNullOrWhiteSpace(f.Storage))
        {
            var sto = f.Storage.Trim();
            var vinsInStorage = db.CarVins.AsNoTracking()
                .Where(v => v.StorageCodeCurrent != null && EF.Functions.Like(v.StorageCodeCurrent, sto))
                .Select(v => v.VIN);
            q = q.Where(x => x.VIN != null && vinsInStorage.Contains(x.VIN));
        }
        if (f.AbleCCDate == "1")
        {
            var vinsCleared = db.CarVins.AsNoTracking()
                .Where(v => v.CustomsClearanceDate != null)
                .Select(v => v.VIN);
            q = q.Where(x => x.VIN != null && vinsCleared.Contains(x.VIN));
        }
        else if (f.AbleCCDate == "0")
        {
            var vinsCleared = db.CarVins.AsNoTracking()
                .Where(v => v.CustomsClearanceDate != null)
                .Select(v => v.VIN);
            q = q.Where(x => x.VIN == null || !vinsCleared.Contains(x.VIN));
        }

        var total = await q.CountAsync();
        var pageIndex = Math.Max(0, f.PageIndex);
        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 500);
        var cars = await q.OrderByDescending(x => x.CreatedDate).ThenBy(x => x.CarId)
            .Skip(pageIndex * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

        var vinKeys = cars.Where(c => !string.IsNullOrEmpty(c.VIN)).Select(c => c.VIN!).Distinct().ToList();
        var vinMap = vinKeys.Count == 0
            ? new Dictionary<string, CarVin>(StringComparer.OrdinalIgnoreCase)
            : (await db.CarVins.AsNoTracking().Where(v => vinKeys.Contains(v.VIN)).ToListAsync())
                .ToDictionary(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        var joined = cars.Select(c => new CarCarJoinedRow(
            c,
            !string.IsNullOrEmpty(c.VIN) && vinMap.TryGetValue(c.VIN, out var v) ? v : null
        )).ToList();

        return new PagedResult<CarCarJoinedRow>(joined, total, pageIndex, pageSize);
    }

    public async Task<CarCarJoinedRow?> GetByIdAsync(int id)
    {
        var car = await db.CarCars.FirstOrDefaultAsync(x => x.Id == id);
        if (car == null) return null;
        var vin = string.IsNullOrEmpty(car.VIN) ? null : await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);
        return new CarCarJoinedRow(car, vin);
    }

    public async Task<CarCarJoinedRow?> GetByCarIdAsync(string carId)
    {
        var key = (carId ?? "").Trim();
        var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, key));
        if (car == null) return null;
        var vin = string.IsNullOrEmpty(car.VIN) ? null : await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);
        return new CarCarJoinedRow(car, vin);
    }

    public async Task<CarCar> CreateAsync(CarCar model, string user)
    {
        model.CarId = (model.CarId ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(model.CarId))
            throw new CarDomainException("ErridNDMSSales.Car_Car_CarIdNullOrEmpty", "Mã xe (CarId) không được để trống.");

        if (await db.CarCars.AnyAsync(x => EF.Functions.Like(x.CarId, model.CarId)))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdFound", $"Mã xe '{model.CarId}' đã tồn tại.", 409);

        NormalizeAndValidate(model);
        model.CreatedDate = model.CreatedDate == default ? DateTime.Now : model.CreatedDate;
        model.CreatedBy = string.IsNullOrWhiteSpace(model.CreatedBy) ? user : model.CreatedBy.Trim();
        model.LogLUDateTime = DateTime.Now;
        model.LogLUBy = user;

        db.CarCars.Add(model);
        await db.SaveChangesAsync();
        return model;
    }

    public async Task<CarCar> UpdateFullAsync(int id, CarCar input, string user)
    {
        var entity = await db.CarCars.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe với Id = {id}.", 404);
        return await ApplyFullUpdateAsync(entity, input, user);
    }

    public async Task<CarCar> UpdateFullByCarIdAsync(string carId, CarCar input, string user)
    {
        var key = (carId ?? "").Trim();
        var entity = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, key))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{carId}'.", 404);
        return await ApplyFullUpdateAsync(entity, input, user);
    }

    /// <summary>Cập nhật từng phần không wipe cột bỏ sót (chống lỗi partial PUT — Audit #1).</summary>
    public async Task<CarCar> PatchByCarIdAsync(string carId, CarCarPatchReq p, string user)
    {
        var key = (carId ?? "").Trim();
        var entity = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, key))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{carId}'.", 404);

        if (p.DealerCode != null) entity.DealerCode = p.DealerCode.Trim().ToUpperInvariant();
        if (p.DlrCtrNo != null) entity.DlrCtrNo = TrimOrNull(p.DlrCtrNo);
        if (p.FlagDealerContractDMS40 != null) entity.FlagDealerContractDMS40 = p.FlagDealerContractDMS40.Trim();
        if (p.SOCode != null) entity.SOCode = TrimOrNull(p.SOCode);
        if (p.SPCode != null) entity.SPCode = TrimOrNull(p.SPCode);
        if (p.WorkOrderNoTemp != null) entity.WorkOrderNoTemp = TrimOrNull(p.WorkOrderNoTemp);
        if (p.ApprovedDate.HasValue) entity.ApprovedDate = p.ApprovedDate;
        if (p.DepositDutyEndDate.HasValue) entity.DepositDutyEndDate = p.DepositDutyEndDate;
        if (p.GrtEndDate.HasValue) entity.GrtEndDate = p.GrtEndDate;
        if (p.OrderMonth != null) entity.OrderMonth = TrimOrNull(p.OrderMonth);
        if (p.ModelCode != null) entity.ModelCode = p.ModelCode.Trim().ToUpperInvariant();
        if (p.RootSpec != null) entity.RootSpec = TrimOrNull(p.RootSpec);
        if (p.SpecCode != null) entity.SpecCode = p.SpecCode.Trim().ToUpperInvariant();
        if (p.SpecDescription != null) entity.SpecDescription = TrimOrNull(p.SpecDescription);
        if (p.ColorCode != null) entity.ColorCode = TrimOrNull(p.ColorCode);
        if (p.AssemblyStatus != null) entity.AssemblyStatus = TrimOrNull(p.AssemblyStatus);
        if (p.MapVINRanking.HasValue) entity.MapVINRanking = p.MapVINRanking;
        if (p.MapVINType != null) entity.MapVINType = TrimOrNull(p.MapVINType);
        if (p.MapByAreaRootCode != null) entity.MapByAreaRootCode = TrimOrNull(p.MapByAreaRootCode);
        if (p.FlagAllowChangeVIN != null) entity.FlagAllowChangeVIN = p.FlagAllowChangeVIN.Trim();
        if (p.ATMVNo != null) entity.ATMVNo = TrimOrNull(p.ATMVNo);
        if (p.ATMVType != null) entity.ATMVType = TrimOrNull(p.ATMVType);
        if (p.UnitPriceInit.HasValue) entity.UnitPriceInit = p.UnitPriceInit.Value;
        if (p.UnitPriceActual.HasValue) entity.UnitPriceActual = p.UnitPriceActual.Value;
        if (p.TInvoicePrice.HasValue) entity.TInvoicePrice = p.TInvoicePrice;
        if (p.PaymentStatus != null) entity.PaymentStatus = p.PaymentStatus.Trim().ToUpperInvariant();
        if (p.DutyCompletePercent.HasValue) entity.DutyCompletePercent = p.DutyCompletePercent.Value;
        if (p.TotalCompletedDate.HasValue) entity.TotalCompletedDate = p.TotalCompletedDate;
        if (p.CPTCStatus != null) entity.CPTCStatus = p.CPTCStatus.Trim();
        if (p.TTCStatus != null) entity.TTCStatus = p.TTCStatus.Trim();
        if (p.FlagPmtDelayDone != null) entity.FlagPmtDelayDone = p.FlagPmtDelayDone.Trim();
        if (p.TermActual.HasValue) entity.TermActual = p.TermActual;
        if (p.DateStart.HasValue) entity.DateStart = p.DateStart;
        if (p.DateEnd.HasValue) entity.DateEnd = p.DateEnd;
        if (p.DeliveryStatus != null) entity.DeliveryStatus = p.DeliveryStatus.Trim().ToUpperInvariant();
        if (p.FlagCarDeliveryOrder != null) entity.FlagCarDeliveryOrder = p.FlagCarDeliveryOrder.Trim();
        if (p.FlagEarlyCancel != null) entity.FlagEarlyCancel = p.FlagEarlyCancel.Trim();
        if (p.FlagInvoiceAdj != null) entity.FlagInvoiceAdj = p.FlagInvoiceAdj.Trim();
        if (p.FlagisHTC != null) entity.FlagisHTC = p.FlagisHTC.Trim();
        if (p.FlagTestCar != null) entity.FlagTestCar = p.FlagTestCar.Trim();
        if (p.Remark != null) entity.Remark = TrimOrNull(p.Remark);

        NormalizeAndValidate(entity);
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    private async Task<CarCar> ApplyFullUpdateAsync(CarCar entity, CarCar input, string user)
    {
        entity.DealerCode = (input.DealerCode ?? "").Trim().ToUpperInvariant();
        entity.DlrCtrNo = TrimOrNull(input.DlrCtrNo);
        entity.FlagDealerContractDMS40 = DefaultFlag(input.FlagDealerContractDMS40);
        entity.SOCode = TrimOrNull(input.SOCode);
        entity.SPCode = TrimOrNull(input.SPCode);
        entity.WorkOrderNoTemp = TrimOrNull(input.WorkOrderNoTemp);
        entity.ApprovedDate = input.ApprovedDate;
        entity.DepositDutyEndDate = input.DepositDutyEndDate;
        entity.GrtEndDate = input.GrtEndDate;
        entity.OrderMonth = TrimOrNull(input.OrderMonth);

        entity.ModelCode = (input.ModelCode ?? "").Trim().ToUpperInvariant();
        entity.RootSpec = TrimOrNull(input.RootSpec);
        entity.SpecCode = (input.SpecCode ?? "").Trim().ToUpperInvariant();
        entity.SpecDescription = TrimOrNull(input.SpecDescription);
        entity.ColorCode = TrimOrNull(input.ColorCode);
        entity.AssemblyStatus = TrimOrNull(input.AssemblyStatus);

        entity.MapVINRanking = input.MapVINRanking;
        entity.MapVINType = TrimOrNull(input.MapVINType);
        entity.MapByAreaRootCode = TrimOrNull(input.MapByAreaRootCode);
        entity.FlagAllowChangeVIN = DefaultFlag(input.FlagAllowChangeVIN, CarVinConst.Flag.Active);
        entity.ATMVNo = TrimOrNull(input.ATMVNo);
        entity.ATMVType = TrimOrNull(input.ATMVType);

        entity.UnitPriceInit = input.UnitPriceInit;
        entity.UnitPriceActual = input.UnitPriceActual;
        entity.TInvoicePrice = input.TInvoicePrice;
        entity.PaymentStatus = string.IsNullOrWhiteSpace(input.PaymentStatus) ? CarCarConst.Stage.Pending : input.PaymentStatus.Trim().ToUpperInvariant();
        entity.DutyCompletePercent = input.DutyCompletePercent;
        entity.TotalCompletedDate = input.TotalCompletedDate;
        entity.CPTCStatus = DefaultFlag(input.CPTCStatus);
        entity.TTCStatus = DefaultFlag(input.TTCStatus);
        entity.FlagPmtDelayDone = DefaultFlag(input.FlagPmtDelayDone);
        entity.TermActual = input.TermActual;
        entity.DateStart = input.DateStart;
        entity.DateEnd = input.DateEnd;

        entity.DeliveryStatus = string.IsNullOrWhiteSpace(input.DeliveryStatus) ? CarCarConst.Stage.Null : input.DeliveryStatus.Trim().ToUpperInvariant();
        entity.FlagCarDeliveryOrder = DefaultFlag(input.FlagCarDeliveryOrder);
        entity.FlagEarlyCancel = DefaultFlag(input.FlagEarlyCancel);
        entity.FlagInvoiceAdj = DefaultFlag(input.FlagInvoiceAdj);
        entity.FlagisHTC = string.IsNullOrWhiteSpace(input.FlagisHTC) ? CarVinConst.FlagIsHtc.HTC : input.FlagisHTC.Trim();
        entity.FlagTestCar = DefaultFlag(input.FlagTestCar);
        entity.Remark = TrimOrNull(input.Remark);

        NormalizeAndValidate(entity);
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 CarCarController.MapVinHQ (:10793) → Biz Car_VIN_Map_HQ / Car_VIN_MapX (MapVIN.cs:1322-1940).
    /// </summary>
    public async Task<int> MapVinAsync(List<MapVinPairReq> pairs, string user)
    {
        if (pairs == null || pairs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Map_TableDetailBeBlank",
                "Danh sách cặp (CarId, VIN) cần ghép không được rỗng.");

        var seenCarIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenVins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var resolved = new List<(CarCar Car, CarVin Vin)>();

        foreach (var p in pairs)
        {
            var carId = (p.CarId ?? "").Trim().ToUpperInvariant();
            var vinCode = (p.VIN ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrEmpty(carId) || string.IsNullOrEmpty(vinCode))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Map_InvalidInput", "Cần nhập đầy đủ cả CarId và VIN.");

            if (!seenVins.Add(vinCode))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Map_DuplicateKeyDetailVIN",
                    $"Trùng số VIN '{vinCode}' trong danh sách Map VIN.");

            if (!seenCarIds.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Map_DuplicateKeyDetailCarId",
                    $"Trùng mã xe '{carId}' trong danh sách Map VIN.");

            var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, carId))
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{carId}'.", 404);

            // Guard MapVIN.cs:1593-1596 (Master.Car.1.cs:28): FlagActive='1', FlagAllowChangeVIN='1', VIN trống
            if (car.FlagActive != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive",
                    $"Mã xe '{carId}' đã bị hủy (FlagActive='0'), không thể Map VIN.");

            if (car.FlagAllowChangeVIN != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagAllowChangeVIN",
                    $"Mã xe '{carId}' đã bị khóa không cho phép ghép/đổi VIN (FlagAllowChangeVIN='0').");

            if (!string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFree",
                    $"Mã xe '{carId}' đã được ghép VIN '{car.VIN}', cần Unmap trước.");

            var vin = await db.CarVins.FirstOrDefaultAsync(x => EF.Functions.Like(x.VIN, vinCode))
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vinCode}'.", 404);

            var vinUsedByOther = await db.CarCars.AnyAsync(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN != null && EF.Functions.Like(c.VIN, vin.VIN));
            if (vinUsedByOther)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Map_VINAlreadyMapped",
                    $"Số VIN '{vin.VIN}' đã được ghép vào mã xe khác.");

            if (!string.IsNullOrWhiteSpace(vin.ModelCode) && !string.Equals(car.ModelCode, vin.ModelCode, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Map_ModelCodeMismatch",
                    $"ModelCode của xe ('{car.ModelCode}') không khớp ModelCode của VIN ('{vin.ModelCode}').");

            resolved.Add((car, vin));
        }

        // Side-effect (MapVIN.cs:1641-1644): gán VIN, MapVINDate, MapVINBy, MapVINStorage, FlagMapVIN
        var now = DateTime.Now;
        foreach (var (car, vin) in resolved)
        {
            car.VIN = vin.VIN;
            car.MapVINDate = now;
            car.MapVINBy = user;
            car.MapVINStorage = vin.StorageCodeCurrent;
            car.MapVINType = "MANUAL";
            car.FlagMapVIN = CarVinConst.Flag.Active;
            if (string.IsNullOrWhiteSpace(car.DeliveryStatus) || car.DeliveryStatus == CarCarConst.Stage.Null)
                car.DeliveryStatus = CarCarConst.Stage.Pending;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return resolved.Count;
    }

    /// <summary>
    /// Port 1:1 CarCarController.UnmapVinHQ (:10620) → Biz Car_VIN_Unmap_HQ / Car_VIN_UnmapX (MapVIN.cs:2004-2665).
    /// </summary>
    public async Task<int> UnmapVinAsync(List<string> carIds, string user)
    {
        if (carIds == null || carIds.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Unmap_InvalidCarIdList",
                "Danh sách mã xe cần hủy ghép VIN không được rỗng.");

        var cars = new List<CarCar>();
        foreach (var raw in carIds.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var carId = (raw ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(carId)) continue;

            var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, carId))
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{carId}'.", 404);

            // Guard MapVIN.cs:2181-2204: FlagActive='0' hoặc FlagAllowChangeVIN='0' → UnableToUnmapVIN
            if (car.FlagActive != CarVinConst.Flag.Active || car.FlagAllowChangeVIN != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Unmap_UnableToUnmapVIN",
                    $"Không thể hủy ghép VIN cho '{carId}' (FlagActive='{car.FlagActive}', FlagAllowChangeVIN='{car.FlagAllowChangeVIN}').");

            // Guard MapVIN.cs:2239: chưa map VIN → CarIdNotMappedVIN
            if (string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Unmap_CarIdNotMappedVIN",
                    $"Mã xe '{carId}' hiện chưa được ghép VIN nào.");

            if (string.Equals(car.DeliveryStatus, CarCarConst.Stage.Finished, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidDeliveryStatus",
                    $"Mã xe '{carId}' đã hoàn tất giao xe (DeliveryStatus='F'), không thể Unmap VIN.");

            cars.Add(car);
        }

        if (cars.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Unmap_InvalidCarIdList", "Không có mã xe hợp lệ để hủy ghép VIN.");

        // Side-effect (MapVIN.cs:2657-2679 — Audit #3): reset Car_Car + cập nhật Car_VIN (MortageEndDate=null, FlagisHTC='0')
        var now = DateTime.Now;
        var vinKeysToUpdate = cars.Select(c => c.VIN!).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var linkedVins = await db.CarVins.Where(v => vinKeysToUpdate.Contains(v.VIN)).ToListAsync();
        var vinMap = linkedVins.ToDictionary(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        foreach (var car in cars)
        {
            if (!string.IsNullOrEmpty(car.VIN) && vinMap.TryGetValue(car.VIN, out var linkedVin))
            {
                linkedVin.MortageEndDate = null;
                // Giữ nguyên FlagisHTC của VIN: giá trị hợp lệ chỉ là '1' (HTC) / '2' (HTV), không được gán '0' khi hủy ghép VIN
                if (string.IsNullOrWhiteSpace(linkedVin.FlagisHTC)
                    || (linkedVin.FlagisHTC != CarVinConst.FlagIsHtc.HTC && linkedVin.FlagisHTC != CarVinConst.FlagIsHtc.HTV))
                    linkedVin.FlagisHTC = string.IsNullOrWhiteSpace(car.FlagisHTC) ? CarVinConst.FlagIsHtc.HTC : car.FlagisHTC;
                linkedVin.LogLUDateTime = now;
                linkedVin.LogLUBy = user;
            }
            car.VIN = null;
            car.MapVINDate = null;
            car.MapVINBy = null;
            car.MapVINStorage = null;
            car.MapVINType = "NONE";
            car.FlagMapVIN = CarVinConst.Flag.Inactive;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return cars.Count;
    }

    /// <summary>
    /// Port 1:1 CarCarController.DisableMapVinHQ (:10462) → Biz Car_Car_Update01_HQ (MapVIN.cs:3629-3908).
    /// Chỉ cho phép khóa FlagAllowChangeVIN='0' với CarId chưa Map VIN và đang Active.
    /// </summary>
    public async Task<CarCar> DisableMapVinAsync(string carId, string user)
    {
        var key = (carId ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(key))
            throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_CarIdNull", "Mã xe không được để trống.");

        var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, key))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{key}'.", 404);

        if (car.FlagActive != CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive",
                $"Mã xe '{key}' không ở trạng thái hoạt động (FlagActive='{car.FlagActive}').");

        // Guard MapVIN.cs:3895-3905: chỉ khóa với xe CHƯA map VIN
        if (!string.IsNullOrWhiteSpace(car.VIN))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFree",
                $"Mã xe '{key}' đã được ghép VIN '{car.VIN}', không thể khóa DisableMapVin.");

        car.FlagAllowChangeVIN = CarVinConst.Flag.Inactive;
        car.LogLUDateTime = DateTime.Now;
        car.LogLUBy = user;
        await db.SaveChangesAsync();
        return car;
    }

    /// <summary>
    /// Port 1:1 CarCarController.UpdateStatusHQ (:9697) → Biz Car_Car_Update_Status_HQ (Car.1.cs:925-1275).
    /// Cho phép cập nhật cả xe đã hủy (Car.1.cs:1224).
    /// </summary>
    public async Task<int> UpdateStatusAsync(List<UpdateStatusItemReq> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarCarUpdateStatusHQ_Lst_Car_CarForUpdStatusNullOrEmpty",
                "Danh sách xe cập nhật trạng thái CPTC/TTC không được rỗng.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var updates = new List<(CarCar Car, string? Cptc, string? Ttc)>();

        foreach (var item in items)
        {
            var carId = (item.CarId ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(carId))
                throw new CarDomainException("ErridNDMSSales.CarCarUpdateStatusHQ_CarIdNullOrEmpty", "CarId không được để trống.");

            if (!seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update_Status_DuplicateKeyDetail",
                    $"Trùng mã xe '{carId}' trong danh sách cập nhật trạng thái.");

            // Audit #3 (Car.1.cs:1134-1170): hỗ trợ TypeStatus ("TTC" | "CPTC") cập nhật độc lập
            var mode = string.IsNullOrWhiteSpace(item.TypeStatus) ? null : item.TypeStatus.Trim().ToUpperInvariant();
            if (mode != null && mode != CarCarConst.TypeStatus.CPTC && mode != CarCarConst.TypeStatus.TTC)
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update_Status_InvalidTypeStatus",
                    $"TypeStatus '{mode}' không hợp lệ (chỉ nhận 'CPTC' hoặc 'TTC').");

            string? cptc = null;
            string? ttc = null;

            if (mode == null || mode == CarCarConst.TypeStatus.CPTC)
            {
                cptc = (item.CPTCStatus ?? "").Trim();
                if (string.IsNullOrEmpty(cptc))
                    throw new CarDomainException("ErridNDMSSales.CarCarUpdateStatusHQ_CPTCStatusNullOrEmpty",
                        $"CPTCStatus của xe '{carId}' không được để trống.");
                if (cptc != CarVinConst.Flag.Active && cptc != CarVinConst.Flag.Inactive)
                    throw new CarDomainException("ErridNDMSSales.CarCarUpdateStatusHQ_InvalidCPTCStatus",
                        $"CPTCStatus của xe '{carId}' chỉ nhận '1' hoặc '0'.");
            }

            if (mode == CarCarConst.TypeStatus.TTC)
            {
                ttc = (item.TTCStatus ?? "").Trim();
                if (string.IsNullOrEmpty(ttc) || (ttc != CarVinConst.Flag.Active && ttc != CarVinConst.Flag.Inactive))
                    throw new CarDomainException("ErridNDMSSales.Car_Car_Update_Status_InvalidTypeTTCStatus",
                        $"TTCStatus của xe '{carId}' chỉ nhận '1' hoặc '0'.");
            }
            else if (mode == null && !string.IsNullOrWhiteSpace(item.TTCStatus))
            {
                ttc = item.TTCStatus.Trim();
                if (ttc != CarVinConst.Flag.Active && ttc != CarVinConst.Flag.Inactive)
                    throw new CarDomainException("ErridNDMSSales.Car_Car_Update_Status_InvalidTypeTTCStatus",
                        $"TTCStatus của xe '{carId}' chỉ nhận '1' hoặc '0'.");
            }

            var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, carId))
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound",
                    $"Không tìm thấy mã xe '{carId}'.", 404);

            updates.Add((car, cptc, ttc));
        }

        var now = DateTime.Now;
        foreach (var (car, cptc, ttc) in updates)
        {
            if (cptc != null) car.CPTCStatus = cptc;
            if (ttc != null) car.TTCStatus = ttc;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return updates.Count;
    }

    /// <summary>
    /// Port 1:1 CarCarController.UpdateColorHQ (:9956) → Biz ChangeCarColor_Save_HQ (Car.1.cs:2461-2735).
    /// </summary>
    public async Task<int> UpdateColorAsync(List<UpdateColorItemReq> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.ChangeCarColor_Save_Input_ChangeCarColorTblInvalid",
                "Danh sách xe đổi màu không được rỗng.");

        var updates = new List<(CarCar Car, string NewColor)>();
        foreach (var item in items)
        {
            var carId = (item.CarId ?? "").Trim().ToUpperInvariant();
            var newColor = (item.ColorCodeNew ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrEmpty(newColor))
                throw new CarDomainException("ErridNDMSSales.CarCarUpdateColor_ColorCodeNewEmpty",
                    $"Mã màu mới (ColorCodeNew) của xe '{carId}' không được để trống.");

            var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, carId));
            if (car == null || car.FlagActive != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.ChangeCarColor_CarInactiveOrNotFound",
                    $"Mã xe '{carId}' không tồn tại hoặc đã bị hủy.", car == null ? 404 : 400);

            // Guard Car.1.cs:2718: không cho đổi màu xe đã Map VIN
            if (!string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.ChangeCarColor_VINMapped",
                    $"Mã xe '{carId}' đã ghép VIN '{car.VIN}', không được phép đổi màu.");

            // Guard CarCarController.cs:10066-10078: màu mới phải khác màu cũ
            if (string.Equals(newColor, car.ColorCode ?? "", StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.CarCarUpdateColor_ColorCodeNotChange",
                    $"Mã màu mới '{newColor}' trùng với mã màu hiện tại của xe '{carId}'.");

            updates.Add((car, newColor));
        }

        var now = DateTime.Now;
        foreach (var (car, newColor) in updates)
        {
            car.ColorCode = newColor;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return updates.Count;
    }

    /// <summary>
    /// Port 1:1 CarCarController.UpdateSpecMultiHQ (:10145) → Biz Car_Car_UpdateMultiSpecCode_HQ (Car.1.cs:1631-1940).
    /// </summary>
    public async Task<int> UpdateSpecMultiAsync(List<UpdateSpecItemReq> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_Car_UpdateMultiSpecCode_CarCarTblInvalid",
                "Danh sách xe cập nhật đặc tả (SpecCode) không được rỗng.");

        var updates = new List<(CarCar Car, string NewSpec)>();
        foreach (var item in items)
        {
            var carId = (item.CarId ?? "").Trim().ToUpperInvariant();
            var newSpec = (item.SpecCodeNew ?? "").Trim().ToUpperInvariant();

            if (string.IsNullOrEmpty(newSpec))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_MstSpecCodeNotFound",
                    $"Mã SpecCode mới của xe '{carId}' không được để trống.");

            var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, carId))
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{carId}'.", 404);

            if (car.FlagActive != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive",
                    $"Mã xe '{carId}' đã hủy, không được phép đổi SpecCode.");

            // Audit #3 (Car.1.cs:1825-1840): phải đang cho phép đổi VIN và chưa Map VIN
            if (car.FlagAllowChangeVIN != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagAllowChangeVIN",
                    $"Mã xe '{carId}' đã khóa FlagAllowChangeVIN='0', không được phép đổi SpecCode.");

            if (!string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFree",
                    $"Mã xe '{carId}' đã ghép VIN '{car.VIN}', không được phép đổi SpecCode.");

            // Guard Car.1.cs:1851-1860: Spec mới phải khác Spec hiện tại
            if (string.Equals(newSpec, car.SpecCode, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Car_Car_UpdateMultiSpecCode_SpecCodeUnchanged",
                    $"SpecCode mới '{newSpec}' trùng với SpecCode hiện tại của xe '{carId}'.");

            updates.Add((car, newSpec));
        }

        var now = DateTime.Now;
        foreach (var (car, newSpec) in updates)
        {
            car.SpecCode = newSpec;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return updates.Count;
    }

    /// <summary>
    /// Port 1:1 CarCarController.ReactiveCar (:10301) → Biz CarCarReActive / CarCarReActiveX (Car.1.cs:3265-3465).
    /// </summary>
    public async Task<CarCar> ReactiveCarAsync(string carId, string user)
    {
        var key = (carId ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(key))
            throw new CarDomainException("ErridNDMSSales.Car_Car_ReactiveCar_CarIdNullOrEmpty",
                "Mã xe (CarId) cần kích hoạt lại không được để trống.");

        var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, key))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{key}'.", 404);

        // Guard Car.1.cs:3442: phải đang ở trạng thái đã hủy (FlagActive='0')
        if (car.FlagActive != CarVinConst.Flag.Inactive)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive",
                $"Chỉ có thể kích hoạt lại xe đã hủy (FlagActive='0'); xe '{key}' đang hoạt động (FlagActive='{car.FlagActive}').");

        // Side-effect nguyên văn Car.1.cs:3455-3459
        car.FlagActive = CarVinConst.Flag.Active;
        car.CarCancelType = CarCarConst.CancelType.NONE;
        car.CarCancelRemark = "";
        car.CarCancelDate = null;
        car.CarCancelBy = null;
        car.LogLUDateTime = DateTime.Now;
        car.LogLUBy = user;

        await db.SaveChangesAsync();
        return car;
    }

    /// <summary>
    /// Bổ trợ vòng đời hủy xe (Car_Car_Cancel_HQ — Car.1.cs:293) để hỗ trợ thao tác hủy ↔ phục hồi khép kín.
    /// </summary>
    public async Task<CarCar> CancelCarAsync(CancelCarReq req, string user)
    {
        var key = (req.CarId ?? "").Trim().ToUpperInvariant();
        var cancelType = (req.CarCancelType ?? "").Trim().ToUpperInvariant();

        if (string.IsNullOrEmpty(key))
            throw new CarDomainException("ErridNDMSSales.Car_Car_Cancel_CarIdNull", "Mã xe không được để trống.");
        if (cancelType == CarCarConst.CancelType.NONE || !CarCarConst.CancelType.Labels.ContainsKey(cancelType))
            throw new CarDomainException("ErridNDMSSales.Car_Car_Cancel_InvalidCarCancelType",
                "Loại hủy xe phải là CN (Hủy thường), ED (Lỗi đại lý) hoặc EH (Lỗi HTC).");

        var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, key))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{key}'.", 404);

        if (car.FlagActive != CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive", $"Mã xe '{key}' đã bị hủy trước đó.");

        // Audit #3 (Car.1.cs:459): chỉ hủy khi PaymentStatus='P' và DeliveryStatus='N'
        if (!string.Equals(car.PaymentStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidPaymentStatus",
                $"Không thể hủy xe '{key}' khi PaymentStatus='{car.PaymentStatus}' (yêu cầu 'P').");

        if (!string.Equals(car.DeliveryStatus, CarCarConst.Stage.Null, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidDeliveryStatus",
                $"Không thể hủy xe '{key}' khi DeliveryStatus='{car.DeliveryStatus}' (yêu cầu 'N').");

        if (!string.IsNullOrWhiteSpace(car.VIN))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFree",
                $"Mã xe '{key}' đang gắn VIN '{car.VIN}', cần Unmap VIN trước khi hủy xe.");

        car.FlagActive = CarVinConst.Flag.Inactive;
        car.CarCancelType = cancelType;
        car.CarCancelRemark = TrimOrNull(req.CarCancelRemark);
        car.CarCancelDate = DateTime.Now;
        car.CarCancelBy = user;
        car.LogLUDateTime = DateTime.Now;
        car.LogLUBy = user;

        await db.SaveChangesAsync();
        return car;
    }

    /// <summary>
    /// Port 1:1 Car_Car_Update01_HQ (MapVIN.cs:3769-3880): cập nhật UnitPriceActual & MapVINRanking.
    /// </summary>
    public async Task<CarCar> UpdatePriceAndRankingAsync(UpdatePriceRankingReq req, string user)
    {
        var key = (req.CarId ?? "").Trim().ToUpperInvariant();
        var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, key))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{key}'.", 404);

        if (car.FlagActive != CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive",
                $"Mã xe '{key}' đã bị hủy, không thể cập nhật.");

        // Guard MapVIN.cs:3834-3845: chặn xe lái thử khi CheckTestCar='1'
        if (req.CheckTestCar == CarVinConst.Flag.Active && car.FlagTestCar == CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_FlagTestCarIsActive",
                $"Xe '{key}' là xe lái thử (FlagTestCar='1'), không được phép cập nhật tại thao tác này.");

        // Guard MapVIN.cs:3848-3862: chỉ sửa UnitPriceActual khi PaymentStatus == 'P'
        if (req.UnitPriceActualNew.HasValue)
        {
            if (!string.Equals(car.PaymentStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_PaymentStatusNotMatched",
                    $"Chỉ được sửa giá thực tế cho xe chưa thanh toán xong (PaymentStatus='P'), hiện tại: '{car.PaymentStatus}'.");
            if (req.UnitPriceActualNew.Value < 0)
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_InvalidUnitPrice", "Giá thực tế không được âm.");
            car.UnitPriceActual = req.UnitPriceActualNew.Value;
        }

        // Guard MapVIN.cs:3866-3880: chỉ sửa MapVINRanking khi chưa Map VIN
        if (req.MapVINRankingNew.HasValue)
        {
            if (!string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_VINMapped",
                    $"Xe '{key}' đã ghép VIN '{car.VIN}', không thể thay đổi MapVINRanking.");
            car.MapVINRanking = req.MapVINRankingNew.Value;
        }

        car.LogLUDateTime = DateTime.Now;
        car.LogLUBy = user;
        await db.SaveChangesAsync();
        return car;
    }

    private static void NormalizeAndValidate(CarCar m)
    {
        m.DealerCode = (m.DealerCode ?? "").Trim().ToUpperInvariant();
        m.ModelCode = (m.ModelCode ?? "").Trim().ToUpperInvariant();
        m.SpecCode = (m.SpecCode ?? "").Trim().ToUpperInvariant();

        if (string.IsNullOrEmpty(m.DealerCode))
            throw new CarDomainException("ErridNDMSSales.Car_Car_DealerCodeNull", "Mã đại lý (DealerCode) bắt buộc nhập.");
        if (string.IsNullOrEmpty(m.ModelCode))
            throw new CarDomainException("ErridNDMSSales.Car_Car_ModelCodeNull", "Mã Model (ModelCode) bắt buộc nhập.");
        if (string.IsNullOrEmpty(m.SpecCode))
            throw new CarDomainException("ErridNDMSSales.Car_Car_SpecCodeNull", "Mã Spec (SpecCode) bắt buộc nhập.");

        ValidateFlag01("FlagDealerContractDMS40", m.FlagDealerContractDMS40);
        ValidateFlag01("FlagAllowChangeVIN", m.FlagAllowChangeVIN);
        ValidateFlag01("FlagMapVIN", m.FlagMapVIN);
        ValidateFlag01("CPTCStatus", m.CPTCStatus);
        ValidateFlag01("TTCStatus", m.TTCStatus);
        ValidateFlag01("FlagPmtDelayDone", m.FlagPmtDelayDone);
        ValidateFlag01("FlagCarDeliveryOrder", m.FlagCarDeliveryOrder);
        ValidateFlag01("FlagActive", m.FlagActive);
        ValidateFlag01("FlagEarlyCancel", m.FlagEarlyCancel);
        ValidateFlag01("FlagInvoiceAdj", m.FlagInvoiceAdj);
        ValidateFlag01("FlagTestCar", m.FlagTestCar);

        m.FlagisHTC = string.IsNullOrWhiteSpace(m.FlagisHTC) ? CarVinConst.FlagIsHtc.HTC : m.FlagisHTC.Trim();
        if (m.FlagisHTC != CarVinConst.FlagIsHtc.HTC && m.FlagisHTC != CarVinConst.FlagIsHtc.HTV)
            throw new CarDomainException("ErridNDMSSales.Car_Car_InvalidFlagisHTC", "FlagisHTC chỉ nhận '1' (HTC) hoặc '2' (HTV).");
    }

    private static void ValidateFlag01(string field, string? val)
    {
        if (val != CarVinConst.Flag.Active && val != CarVinConst.Flag.Inactive)
            throw new CarDomainException($"ErridNDMSSales.Car_Car_Invalid{field}", $"{field} chỉ nhận '1' hoặc '0'.");
    }

    private static string DefaultFlag(string? v, string fallback = "0") => string.IsNullOrWhiteSpace(v) ? fallback : v.Trim();
    private static string? TrimOrNull(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
