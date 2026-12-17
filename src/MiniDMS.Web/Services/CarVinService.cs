using Microsoft.EntityFrameworkCore;
using MiniDMS.Controllers;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc tìm kiếm Car_VIN — hợp nhất filter từ CarVINController.cs:
/// strWhereClause_Car_VINForXNK (:16211), ForStoCBReq (:15704), ForStoRearrange (:15861),
/// ForTKHQ (:16038), TypeCBIsN (:16084), ForRDReqRedeem (:16122), ForMapVin (:16106).
/// </summary>
public class CarVinSearchFilter
{
    public string? KeyWord { get; set; }
    public string? VIN { get; set; }
    public string? PackingListNo { get; set; }
    public string? DeclarationNo { get; set; }
    public string? WorkOrderNo { get; set; }
    public string? CarId { get; set; }
    /// <summary>Danh sách ModelCode phân tách dấu phẩy (toán tử IN, CarVINController.cs:16254).</summary>
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? ActualSpec { get; set; }
    public string? ColorCode { get; set; }
    public string? StorageCodeCurrent { get; set; }
    public string? TypeCB { get; set; }
    public string? DocumentsStatus { get; set; }
    public string? MortageBankCode { get; set; }
    public string? FlagisHTC { get; set; }
    /// <summary>'1' = đã có giá TCGUnitPrice, '2' = chưa có giá (CarVINController.cs:16300-16310).</summary>
    public string? FlagTCGUnitPrice { get; set; }
    /// <summary>'1' = chưa có ngày thông quan CustomsClearanceDate (CarVINController.cs:16313-16319).</summary>
    public string? FlagCustomsClearanceDate { get; set; }
    /// <summary>'1' = chỉ lấy VIN khả dụng (chưa map vào Car_Car active).</summary>
    public string? FlagAvailableForMap { get; set; }
    public DateTime? CQStartDateFrom { get; set; }
    public DateTime? CQStartDateTo { get; set; }
    public DateTime? StoreDateFrom { get; set; }
    public DateTime? StoreDateTo { get; set; }
    /// <summary>Hợp đồng tương thích Main/WH DB của DMS.Sales (MiniDMS dùng 1 DB, giữ cờ không thu hẹp API).</summary>
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public record CarVinUpdateActualSpecReq(
    string VIN,
    string ActualSpec,
    string? SerialNo,
    string? AVNCode,
    DateTime? AVNDate,
    string? AVNScreenSerialNo);

public record CarVinUpdateTypeCBReq(
    string VIN,
    string LoaiThung,
    string ActualSpec,
    string? SerialNo,
    string InspectionDate);

public record CarVinUpdateXnkPriceItem(
    string VIN,
    decimal? TCGUnitPrice,
    string? FlagSellOSHTC);

public record CarVinUpdateDocReqDateItem(
    string VIN,
    DateTime? DocDeliveryReqDate);

public record CarVinUpdateXnkInfoItem(
    string VIN,
    DateTime? StoreDate,
    DateTime? CQStartDate,
    DateTime? CQEndDate,
    DateTime? CustomsClearanceDate,
    DateTime? CODate,
    string? Remark,
    string? StorageCodeInit = null,
    DateTime? CQExpectedDate = null,
    string? CONo = null);

public record CarVinStorageMoveItem(
    string VIN,
    string StorageCodeTo,
    DateTime? InStorageDate = null,
    string? Location = null);

/// <summary>DTO cập nhật từng phần Car_VIN (chống wipe cột khi partial PUT — Audit #1).</summary>
public class CarVinPatchReq
{
    public string? VINListNo { get; set; }
    public string? PackingListNo { get; set; }
    public string? ProductionMonth { get; set; }
    public string? WorkOrderNo { get; set; }
    public string? SpecCode { get; set; }
    public string? ModelCode { get; set; }
    public string? ColorCode { get; set; }
    public string? HMCOrderNo { get; set; }
    public string? HMCUnitOrderNo { get; set; }
    public string? EngineNo { get; set; }
    public string? KeyNo { get; set; }
    public string? BatteryNo { get; set; }
    public string? ProductionYearActual { get; set; }
    public string? VINYear { get; set; }
    public string? InvoiceSpecName { get; set; }
    public string? StorageCodeInit { get; set; }
    public string? StorageCodeCurrent { get; set; }
    public string? StorageCodeTo { get; set; }
    public DateTime? StoreDate { get; set; }
    public DateTime? StoreDateExpected { get; set; }
    public DateTime? InStorageDate { get; set; }
    public string? Location { get; set; }
    public string? FlagRepair { get; set; }
    public string? RepairRemark { get; set; }
    public string? TypeCB { get; set; }
    public string? LoaiThung { get; set; }
    public string? ActualSpec { get; set; }
    public string? SerialNo { get; set; }
    public DateTime? InspectionDate { get; set; }
    public string? AVNCode { get; set; }
    public DateTime? AVNDate { get; set; }
    public DateTime? AVNDateImport { get; set; }
    public string? AVNScreenSerialNo { get; set; }
    public string? CQNo { get; set; }
    public DateTime? CQExpectedDate { get; set; }
    public DateTime? CQStartDate { get; set; }
    public DateTime? CQEndDate { get; set; }
    public DateTime? CQEndDateExpected { get; set; }
    public DateTime? CustomsClearanceDate { get; set; }
    public DateTime? CCDateExpected { get; set; }
    public string? CONo { get; set; }
    public DateTime? CODate { get; set; }
    public DateTime? CODateExpected { get; set; }
    public string? DocumentsStatus { get; set; }
    public string? DeclarationNo { get; set; }
    public DateTime? DocDeliveryReqDate { get; set; }
    public DateTime? TaxPaymentDate { get; set; }
    public string? FGFormNo { get; set; }
    public DateTime? IssuedDate { get; set; }
    public string? QCNo { get; set; }
    public string? ClearanceFormNo { get; set; }
    public DateTime? ClearanceFormDate { get; set; }
    public string? FlagDocReq { get; set; }
    public DateTime? DRExpectedDate { get; set; }
    public DateTime? DRFullDocDate { get; set; }
    public string? MortageBankCode { get; set; }
    public DateTime? MortageStartDate { get; set; }
    public DateTime? MortageEndDate { get; set; }
    public string? StatusMortageEnd { get; set; }
    public DateTime? LogDateTimeStatusMortageEnd { get; set; }
    public DateTime? RedeemDate { get; set; }
    public string? HandOverBankCode { get; set; }
    public string? BillNo { get; set; }
    public string? InvoiceNoFactory { get; set; }
    public DateTime? InvoiceFactoryDate { get; set; }
    public string? InvoiceFactorySearch { get; set; }
    public string? InvoiceNoTransferred { get; set; }
    public DateTime? InvoiceTransferredDate { get; set; }
    public string? InvoiceTransferredSearch { get; set; }
    public decimal? TCGUnitPrice { get; set; }
    public decimal? TInvoicePrice { get; set; }
    public string? FlagSellOSHTC { get; set; }
    public string? FlagInvoiceAdj { get; set; }
    public string? FlagisHTC { get; set; }
    public string? CabinCertificateNo { get; set; }
    public DateTime? CabinCertificateDate { get; set; }
    public string? CabinCONo { get; set; }
    public string? CabinInvoiceNo { get; set; }
    public DateTime? CabinInvoiceDate { get; set; }
    public DateTime? PPTD_DateStart { get; set; }
    public string? Remark { get; set; }
}

public interface ICarVinService
{
    Task<PagedResult<CarVin>> SearchAsync(CarVinSearchFilter filter);
    Task<CarVin?> GetByIdAsync(int id);
    Task<CarVin?> GetByVinAsync(string vin);
    Task<CarVin> CreateAsync(CarVin model, string user);
    Task<CarVin> UpdateFullAsync(int id, CarVin input, string user);
    Task<CarVin> UpdateFullByVinAsync(string vin, CarVin input, string user);
    Task<CarVin> PatchByVinAsync(string vin, CarVinPatchReq patch, string user);
    Task DeleteAsync(int id);

    // 5 nghiệp vụ mutation lõi port 1:1 từ CarVINController.cs → Biz LIVE:
    Task<CarVin> UpdateActualSpecAsync(CarVinUpdateActualSpecReq req, string user);
    Task<CarVin> UpdateTypeCBAsync(CarVinUpdateTypeCBReq req, string user);
    Task<int> UpdateXnkUnitPriceAsync(List<CarVinUpdateXnkPriceItem> items, string user);
    Task<int> UpdateDocDeliveryReqDateAsync(List<CarVinUpdateDocReqDateItem> items, string user);
    Task<int> UpdateXnkInfoAsync(List<CarVinUpdateXnkInfoItem> items, string user);

    // Mở rộng parity đầy đủ CarVINController.cs (60 actions): tìm kiếm ngữ cảnh WH, batch lifecycle & xuất Excel
    Task<PagedResult<CarVin>> SearchWHForContextAsync(string contextMode, CarVinSearchFilter filter);
    Task<int> BatchUpdateActualSpecAsync(List<CarVinUpdateActualSpecReq> items, string user);
    Task<int> BatchUpdateTypeCBAsync(List<CarVinUpdateTypeCBReq> items, string user);
    Task<int> MoveStorageAsync(List<CarVinStorageMoveItem> items, string user);
    Task<byte[]> ExportExcelAsync(CarVinSearchFilter filter);
}

/// <summary>
/// Service nghiệp vụ Car_VIN — port 1:1 từ CarVINController.cs + Car.1.cs + StorageFG.Maintain.cs + MapVIN.cs.
/// Mọi lọc chuỗi dùng EF.Functions.Like để tránh bẫy #18/#31 phân biệt hoa thường trên SQLite.
/// </summary>
public class CarVinService(AppDbContext db) : ICarVinService
{
    public async Task<PagedResult<CarVin>> SearchAsync(CarVinSearchFilter f)
    {
        var q = db.CarVins.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pattern = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.VIN, pattern)
                || (x.EngineNo != null && EF.Functions.Like(x.EngineNo, pattern))
                || (x.ModelCode != null && EF.Functions.Like(x.ModelCode, pattern)));
        }

        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pattern = $"%{f.VIN.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.VIN, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.PackingListNo))
        {
            var pattern = $"%{f.PackingListNo.Trim()}%";
            q = q.Where(x => x.PackingListNo != null && EF.Functions.Like(x.PackingListNo, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.DeclarationNo))
        {
            var pattern = $"%{f.DeclarationNo.Trim()}%";
            q = q.Where(x => x.DeclarationNo != null && EF.Functions.Like(x.DeclarationNo, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.WorkOrderNo))
        {
            var pattern = $"%{f.WorkOrderNo.Trim()}%";
            q = q.Where(x => x.WorkOrderNo != null && EF.Functions.Like(x.WorkOrderNo, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pattern = $"%{f.CarId.Trim()}%";
            var matchedVins = db.CarCars.AsNoTracking()
                .Where(c => c.VIN != null && EF.Functions.Like(c.CarId, pattern))
                .Select(c => c.VIN!);
            q = q.Where(x => matchedVins.Contains(x.VIN));
        }
        // Toán tử IN chuẩn hóa nhất quán cho cả 1 lẫn ≥2 ModelCode (CarVINController.cs:16254 — Audit #2)
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var codes = f.ModelCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(s => s.ToUpperInvariant()).ToList();
            if (codes.Count > 0)
            {
                q = q.Where(x => x.ModelCode != null && codes.Contains(x.ModelCode.ToUpper()));
            }
        }
        if (!string.IsNullOrWhiteSpace(f.SpecCode))
        {
            var pattern = $"%{f.SpecCode.Trim()}%";
            q = q.Where(x => x.SpecCode != null && EF.Functions.Like(x.SpecCode, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.ActualSpec))
        {
            var pattern = $"%{f.ActualSpec.Trim()}%";
            q = q.Where(x => x.ActualSpec != null && EF.Functions.Like(x.ActualSpec, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.ColorCode))
        {
            var pattern = $"%{f.ColorCode.Trim()}%";
            q = q.Where(x => x.ColorCode != null && EF.Functions.Like(x.ColorCode, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.StorageCodeCurrent))
        {
            var pattern = $"%{f.StorageCodeCurrent.Trim()}%";
            q = q.Where(x => x.StorageCodeCurrent != null && EF.Functions.Like(x.StorageCodeCurrent, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.TypeCB))
        {
            var cb = f.TypeCB.Trim().ToUpperInvariant();
            q = q.Where(x => EF.Functions.Like(x.TypeCB, cb));
        }
        if (!string.IsNullOrWhiteSpace(f.DocumentsStatus))
        {
            var ds = f.DocumentsStatus.Trim();
            q = q.Where(x => x.DocumentsStatus != null && EF.Functions.Like(x.DocumentsStatus, ds));
        }
        if (!string.IsNullOrWhiteSpace(f.MortageBankCode))
        {
            var pattern = $"%{f.MortageBankCode.Trim()}%";
            q = q.Where(x => x.MortageBankCode != null && EF.Functions.Like(x.MortageBankCode, pattern));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
        {
            var flg = f.FlagisHTC.Trim();
            q = q.Where(x => x.FlagisHTC == flg);
        }
        // CarVINController.cs:16300-16310: FlagTCGUnitPrice ("1"=có giá, "2"=chưa có giá)
        if (f.FlagTCGUnitPrice == "1")
            q = q.Where(x => x.TCGUnitPrice != null && x.TCGUnitPrice > 0);
        else if (f.FlagTCGUnitPrice == "2")
            q = q.Where(x => x.TCGUnitPrice == null || x.TCGUnitPrice == 0);

        // CarVINController.cs:16313-16319: FlagCustomsClearanceDate ("1"=chưa có ngày thông quan)
        if (f.FlagCustomsClearanceDate == "1")
            q = q.Where(x => x.CustomsClearanceDate == null);

        if (f.FlagAvailableForMap == "1")
        {
            var mappedVins = db.CarCars.AsNoTracking()
                .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN != null && c.VIN != "")
                .Select(c => c.VIN!);
            q = q.Where(x => !mappedVins.Contains(x.VIN));
        }

        if (f.CQStartDateFrom.HasValue)
            q = q.Where(x => x.CQStartDate >= f.CQStartDateFrom.Value.Date);
        if (f.CQStartDateTo.HasValue)
            q = q.Where(x => x.CQStartDate <= f.CQStartDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.StoreDateFrom.HasValue)
            q = q.Where(x => x.StoreDate >= f.StoreDateFrom.Value.Date);
        if (f.StoreDateTo.HasValue)
            q = q.Where(x => x.StoreDate <= f.StoreDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var pageIndex = Math.Max(0, f.PageIndex);
        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 500);
        var items = await q.OrderByDescending(x => x.LogLUDateTime).ThenBy(x => x.VIN)
            .Skip(pageIndex * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

        return new PagedResult<CarVin>(items, total, pageIndex, pageSize);
    }

    public Task<CarVin?> GetByIdAsync(int id)
        => db.CarVins.FirstOrDefaultAsync(x => x.Id == id);

    public Task<CarVin?> GetByVinAsync(string vin)
    {
        var key = (vin ?? "").Trim();
        return db.CarVins.FirstOrDefaultAsync(x => EF.Functions.Like(x.VIN, key));
    }

    public async Task<CarVin> CreateAsync(CarVin model, string user)
    {
        model.VIN = (model.VIN ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(model.VIN))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_VINNullOrEmpty", "Số VIN không được để trống.");

        if (await db.CarVins.AnyAsync(x => EF.Functions.Like(x.VIN, model.VIN)))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINFound", $"Số VIN '{model.VIN}' đã tồn tại trong hệ thống.", 409);

        NormalizeAndValidateCommon(model);
        model.LogLUDateTime = DateTime.Now;
        model.LogLUBy = user;

        db.CarVins.Add(model);
        await db.SaveChangesAsync();
        return model;
    }

    public async Task<CarVin> UpdateFullAsync(int id, CarVin input, string user)
    {
        var entity = await db.CarVins.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN với Id = {id}.", 404);

        return await ApplyFullUpdateAsync(entity, input, user);
    }

    public async Task<CarVin> UpdateFullByVinAsync(string vin, CarVin input, string user)
    {
        var entity = await GetByVinAsync(vin)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vin}'.", 404);

        return await ApplyFullUpdateAsync(entity, input, user);
    }

    /// <summary>Cập nhật từng phần không wipe cột bỏ sót (chống lỗi partial PUT — Audit #1).</summary>
    public async Task<CarVin> PatchByVinAsync(string vin, CarVinPatchReq p, string user)
    {
        var entity = await GetByVinAsync(vin)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vin}'.", 404);

        if (p.VINListNo != null) entity.VINListNo = TrimOrNull(p.VINListNo);
        if (p.PackingListNo != null) entity.PackingListNo = TrimOrNull(p.PackingListNo);
        if (p.ProductionMonth != null) entity.ProductionMonth = TrimOrNull(p.ProductionMonth);
        if (p.WorkOrderNo != null) entity.WorkOrderNo = TrimOrNull(p.WorkOrderNo);
        if (p.SpecCode != null) entity.SpecCode = TrimOrNull(p.SpecCode);
        if (p.ModelCode != null) entity.ModelCode = TrimOrNull(p.ModelCode);
        if (p.ColorCode != null) entity.ColorCode = TrimOrNull(p.ColorCode);
        if (p.HMCOrderNo != null) entity.HMCOrderNo = TrimOrNull(p.HMCOrderNo);
        if (p.HMCUnitOrderNo != null) entity.HMCUnitOrderNo = TrimOrNull(p.HMCUnitOrderNo);
        if (p.EngineNo != null) entity.EngineNo = TrimOrNull(p.EngineNo);
        if (p.KeyNo != null) entity.KeyNo = TrimOrNull(p.KeyNo);
        if (p.BatteryNo != null) entity.BatteryNo = TrimOrNull(p.BatteryNo);
        if (p.ProductionYearActual != null) entity.ProductionYearActual = TrimOrNull(p.ProductionYearActual);
        if (p.VINYear != null) entity.VINYear = TrimOrNull(p.VINYear);
        if (p.InvoiceSpecName != null) entity.InvoiceSpecName = TrimOrNull(p.InvoiceSpecName);
        if (p.StorageCodeInit != null) entity.StorageCodeInit = TrimOrNull(p.StorageCodeInit);
        if (p.StorageCodeCurrent != null) entity.StorageCodeCurrent = TrimOrNull(p.StorageCodeCurrent);
        if (p.StorageCodeTo != null) entity.StorageCodeTo = TrimOrNull(p.StorageCodeTo);
        if (p.StoreDate.HasValue) entity.StoreDate = p.StoreDate;
        if (p.StoreDateExpected.HasValue) entity.StoreDateExpected = p.StoreDateExpected;
        if (p.InStorageDate.HasValue) entity.InStorageDate = p.InStorageDate;
        if (p.Location != null) entity.Location = TrimOrNull(p.Location);
        if (p.FlagRepair != null) entity.FlagRepair = p.FlagRepair.Trim();
        if (p.RepairRemark != null) entity.RepairRemark = TrimOrNull(p.RepairRemark);
        if (p.TypeCB != null) entity.TypeCB = p.TypeCB.Trim().ToUpperInvariant();
        if (p.LoaiThung != null) entity.LoaiThung = TrimOrNull(p.LoaiThung);
        if (p.ActualSpec != null) entity.ActualSpec = TrimOrNull(p.ActualSpec);
        if (p.SerialNo != null) entity.SerialNo = TrimOrNull(p.SerialNo);
        if (p.InspectionDate.HasValue) entity.InspectionDate = p.InspectionDate;
        if (p.AVNCode != null) entity.AVNCode = TrimOrNull(p.AVNCode);
        if (p.AVNDate.HasValue) entity.AVNDate = p.AVNDate;
        if (p.AVNDateImport.HasValue) entity.AVNDateImport = p.AVNDateImport;
        if (p.AVNScreenSerialNo != null) entity.AVNScreenSerialNo = TrimOrNull(p.AVNScreenSerialNo);
        if (p.CQNo != null) entity.CQNo = TrimOrNull(p.CQNo);
        if (p.CQExpectedDate.HasValue) entity.CQExpectedDate = p.CQExpectedDate;
        if (p.CQStartDate.HasValue) entity.CQStartDate = p.CQStartDate;
        if (p.CQEndDate.HasValue) entity.CQEndDate = p.CQEndDate;
        if (p.CQEndDateExpected.HasValue) entity.CQEndDateExpected = p.CQEndDateExpected;
        if (p.CustomsClearanceDate.HasValue) entity.CustomsClearanceDate = p.CustomsClearanceDate;
        if (p.CCDateExpected.HasValue) entity.CCDateExpected = p.CCDateExpected;
        if (p.CONo != null) entity.CONo = TrimOrNull(p.CONo);
        if (p.CODate.HasValue) entity.CODate = p.CODate;
        if (p.CODateExpected.HasValue) entity.CODateExpected = p.CODateExpected;
        if (p.DocumentsStatus != null) entity.DocumentsStatus = TrimOrNull(p.DocumentsStatus);
        if (p.DeclarationNo != null) entity.DeclarationNo = TrimOrNull(p.DeclarationNo);
        if (p.DocDeliveryReqDate.HasValue) entity.DocDeliveryReqDate = p.DocDeliveryReqDate;
        if (p.TaxPaymentDate.HasValue) entity.TaxPaymentDate = p.TaxPaymentDate;
        if (p.FGFormNo != null) entity.FGFormNo = TrimOrNull(p.FGFormNo);
        if (p.IssuedDate.HasValue) entity.IssuedDate = p.IssuedDate;
        if (p.QCNo != null) entity.QCNo = TrimOrNull(p.QCNo);
        if (p.ClearanceFormNo != null) entity.ClearanceFormNo = TrimOrNull(p.ClearanceFormNo);
        if (p.ClearanceFormDate.HasValue) entity.ClearanceFormDate = p.ClearanceFormDate;
        if (p.FlagDocReq != null) entity.FlagDocReq = p.FlagDocReq.Trim();
        if (p.DRExpectedDate.HasValue) entity.DRExpectedDate = p.DRExpectedDate;
        if (p.DRFullDocDate.HasValue) entity.DRFullDocDate = p.DRFullDocDate;
        if (p.MortageBankCode != null) entity.MortageBankCode = TrimOrNull(p.MortageBankCode);
        if (p.MortageStartDate.HasValue) entity.MortageStartDate = p.MortageStartDate;
        if (p.MortageEndDate.HasValue) entity.MortageEndDate = p.MortageEndDate;
        if (p.StatusMortageEnd != null) entity.StatusMortageEnd = TrimOrNull(p.StatusMortageEnd);
        if (p.LogDateTimeStatusMortageEnd.HasValue) entity.LogDateTimeStatusMortageEnd = p.LogDateTimeStatusMortageEnd;
        if (p.RedeemDate.HasValue) entity.RedeemDate = p.RedeemDate;
        if (p.HandOverBankCode != null) entity.HandOverBankCode = TrimOrNull(p.HandOverBankCode);
        if (p.BillNo != null) entity.BillNo = TrimOrNull(p.BillNo);
        if (p.InvoiceNoFactory != null) entity.InvoiceNoFactory = TrimOrNull(p.InvoiceNoFactory);
        if (p.InvoiceFactoryDate.HasValue) entity.InvoiceFactoryDate = p.InvoiceFactoryDate;
        if (p.InvoiceFactorySearch != null) entity.InvoiceFactorySearch = TrimOrNull(p.InvoiceFactorySearch);
        if (p.InvoiceNoTransferred != null) entity.InvoiceNoTransferred = TrimOrNull(p.InvoiceNoTransferred);
        if (p.InvoiceTransferredDate.HasValue) entity.InvoiceTransferredDate = p.InvoiceTransferredDate;
        if (p.InvoiceTransferredSearch != null) entity.InvoiceTransferredSearch = TrimOrNull(p.InvoiceTransferredSearch);
        if (p.TCGUnitPrice.HasValue) entity.TCGUnitPrice = p.TCGUnitPrice;
        if (p.TInvoicePrice.HasValue) entity.TInvoicePrice = p.TInvoicePrice;
        if (p.FlagSellOSHTC != null) entity.FlagSellOSHTC = p.FlagSellOSHTC.Trim();
        if (p.FlagInvoiceAdj != null) entity.FlagInvoiceAdj = p.FlagInvoiceAdj.Trim();
        if (p.FlagisHTC != null) entity.FlagisHTC = p.FlagisHTC.Trim();
        if (p.CabinCertificateNo != null) entity.CabinCertificateNo = TrimOrNull(p.CabinCertificateNo);
        if (p.CabinCertificateDate.HasValue) entity.CabinCertificateDate = p.CabinCertificateDate;
        if (p.CabinCONo != null) entity.CabinCONo = TrimOrNull(p.CabinCONo);
        if (p.CabinInvoiceNo != null) entity.CabinInvoiceNo = TrimOrNull(p.CabinInvoiceNo);
        if (p.CabinInvoiceDate.HasValue) entity.CabinInvoiceDate = p.CabinInvoiceDate;
        if (p.PPTD_DateStart.HasValue) entity.PPTD_DateStart = p.PPTD_DateStart;
        if (p.Remark != null) entity.Remark = TrimOrNull(p.Remark);

        NormalizeAndValidateCommon(entity);
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    private async Task<CarVin> ApplyFullUpdateAsync(CarVin entity, CarVin input, string user)
    {
        // Bảo toàn Id, OrgId, VIN khóa chính nghiệp vụ
        entity.VINListNo = TrimOrNull(input.VINListNo);
        entity.PackingListNo = TrimOrNull(input.PackingListNo);
        entity.ProductionMonth = TrimOrNull(input.ProductionMonth);
        entity.WorkOrderNo = TrimOrNull(input.WorkOrderNo);
        entity.SpecCode = TrimOrNull(input.SpecCode);
        entity.ModelCode = TrimOrNull(input.ModelCode);
        entity.ColorCode = TrimOrNull(input.ColorCode);
        entity.HMCOrderNo = TrimOrNull(input.HMCOrderNo);
        entity.HMCUnitOrderNo = TrimOrNull(input.HMCUnitOrderNo);
        entity.EngineNo = TrimOrNull(input.EngineNo);
        entity.KeyNo = TrimOrNull(input.KeyNo);
        entity.BatteryNo = TrimOrNull(input.BatteryNo);
        entity.ProductionYearActual = TrimOrNull(input.ProductionYearActual);
        entity.VINYear = TrimOrNull(input.VINYear);
        entity.InvoiceSpecName = TrimOrNull(input.InvoiceSpecName);

        entity.StorageCodeInit = TrimOrNull(input.StorageCodeInit);
        entity.StorageCodeCurrent = TrimOrNull(input.StorageCodeCurrent);
        entity.StorageCodeTo = TrimOrNull(input.StorageCodeTo);
        entity.StoreDate = input.StoreDate;
        entity.StoreDateExpected = input.StoreDateExpected;
        entity.InStorageDate = input.InStorageDate;
        entity.Location = TrimOrNull(input.Location);
        entity.FlagRepair = string.IsNullOrWhiteSpace(input.FlagRepair) ? CarVinConst.Flag.Inactive : input.FlagRepair.Trim();
        entity.RepairRemark = TrimOrNull(input.RepairRemark);

        entity.TypeCB = string.IsNullOrWhiteSpace(input.TypeCB) ? CarVinConst.TypeCB.BinhThuong : input.TypeCB.Trim().ToUpperInvariant();
        entity.LoaiThung = TrimOrNull(input.LoaiThung);
        entity.ActualSpec = TrimOrNull(input.ActualSpec);
        entity.SerialNo = TrimOrNull(input.SerialNo);
        entity.InspectionDate = input.InspectionDate;
        entity.AVNCode = TrimOrNull(input.AVNCode);
        entity.AVNDate = input.AVNDate;
        entity.AVNDateImport = input.AVNDateImport;
        entity.AVNScreenSerialNo = TrimOrNull(input.AVNScreenSerialNo);

        entity.CQNo = TrimOrNull(input.CQNo);
        entity.CQExpectedDate = input.CQExpectedDate;
        entity.CQStartDate = input.CQStartDate;
        entity.CQEndDate = input.CQEndDate;
        entity.CQEndDateExpected = input.CQEndDateExpected;
        entity.CustomsClearanceDate = input.CustomsClearanceDate;
        entity.CCDateExpected = input.CCDateExpected;
        entity.CONo = TrimOrNull(input.CONo);
        entity.CODate = input.CODate;
        entity.CODateExpected = input.CODateExpected;
        entity.DocumentsStatus = TrimOrNull(input.DocumentsStatus);
        entity.DeclarationNo = TrimOrNull(input.DeclarationNo);
        entity.DocDeliveryReqDate = input.DocDeliveryReqDate;
        entity.TaxPaymentDate = input.TaxPaymentDate;
        entity.FGFormNo = TrimOrNull(input.FGFormNo);
        entity.IssuedDate = input.IssuedDate;
        entity.QCNo = TrimOrNull(input.QCNo);
        entity.ClearanceFormNo = TrimOrNull(input.ClearanceFormNo);
        entity.ClearanceFormDate = input.ClearanceFormDate;
        entity.FlagDocReq = string.IsNullOrWhiteSpace(input.FlagDocReq) ? CarVinConst.Flag.Inactive : input.FlagDocReq.Trim();
        entity.DRExpectedDate = input.DRExpectedDate;
        entity.DRFullDocDate = input.DRFullDocDate;

        entity.MortageBankCode = TrimOrNull(input.MortageBankCode);
        entity.MortageStartDate = input.MortageStartDate;
        entity.MortageEndDate = input.MortageEndDate;
        entity.StatusMortageEnd = TrimOrNull(input.StatusMortageEnd);
        entity.LogDateTimeStatusMortageEnd = input.LogDateTimeStatusMortageEnd;
        entity.RedeemDate = input.RedeemDate;
        entity.HandOverBankCode = TrimOrNull(input.HandOverBankCode);
        entity.BillNo = TrimOrNull(input.BillNo);

        entity.InvoiceNoFactory = TrimOrNull(input.InvoiceNoFactory);
        entity.InvoiceFactoryDate = input.InvoiceFactoryDate;
        entity.InvoiceFactorySearch = TrimOrNull(input.InvoiceFactorySearch);
        entity.InvoiceNoTransferred = TrimOrNull(input.InvoiceNoTransferred);
        entity.InvoiceTransferredDate = input.InvoiceTransferredDate;
        entity.InvoiceTransferredSearch = TrimOrNull(input.InvoiceTransferredSearch);
        entity.TCGUnitPrice = input.TCGUnitPrice;
        entity.TInvoicePrice = input.TInvoicePrice;
        entity.FlagSellOSHTC = string.IsNullOrWhiteSpace(input.FlagSellOSHTC) ? CarVinConst.Flag.Inactive : input.FlagSellOSHTC.Trim();
        entity.FlagInvoiceAdj = string.IsNullOrWhiteSpace(input.FlagInvoiceAdj) ? CarVinConst.Flag.Inactive : input.FlagInvoiceAdj.Trim();
        entity.FlagisHTC = string.IsNullOrWhiteSpace(input.FlagisHTC) ? CarVinConst.FlagIsHtc.HTC : input.FlagisHTC.Trim();
        entity.CabinCertificateNo = TrimOrNull(input.CabinCertificateNo);
        entity.CabinCertificateDate = input.CabinCertificateDate;
        entity.CabinCONo = TrimOrNull(input.CabinCONo);
        entity.CabinInvoiceNo = TrimOrNull(input.CabinInvoiceNo);
        entity.CabinInvoiceDate = input.CabinInvoiceDate;

        entity.PPTD_DateStart = input.PPTD_DateStart;
        entity.Remark = TrimOrNull(input.Remark);

        NormalizeAndValidateCommon(entity);
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await db.CarVins.FirstOrDefaultAsync(x => x.Id == id)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN với Id = {id}.", 404);

        var mapped = await db.CarCars.AnyAsync(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN == entity.VIN);
        if (mapped)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFree", $"VIN '{entity.VIN}' đang được ghép với CarID hoạt động, cần Unmap trước khi xóa.");

        db.CarVins.Remove(entity);
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Port 1:1 CarVINController.UpdateActualSpecHQ (:6313) → Biz Car_Vin_UpdateSparePart_HQ (Car.1.cs:11862-12310).
    /// </summary>
    public async Task<CarVin> UpdateActualSpecAsync(CarVinUpdateActualSpecReq req, string user)
    {
        var vin = (req.VIN ?? "").Trim().ToUpperInvariant();
        var actualSpec = (req.ActualSpec ?? "").Trim().ToUpperInvariant();
        var serialNo = TrimOrNull(req.SerialNo);
        var avnCode = TrimOrNull(req.AVNCode);
        var avnScreenSerialNo = TrimOrNull(req.AVNScreenSerialNo);

        if (string.IsNullOrEmpty(vin))
            throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_VINNull", "Số VIN không được để trống.");

        var entity = await GetByVinAsync(vin)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vin}'.", 404);

        // Guard 1 (Car.1.cs:12063): phải có PackingListNo
        if (string.IsNullOrWhiteSpace(entity.PackingListNo))
            throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_InvalidPackingListNo",
                $"VIN '{vin}' chưa có số PackingListNo, không thể cập nhật ActualSpec.");

        // Guard 2 (Car.1.cs:12099): ActualSpec không rỗng
        if (string.IsNullOrWhiteSpace(actualSpec))
            throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_InvalidSpec",
                "ActualSpec không được để trống.");

        // Guard 3 (Car.1.cs:12173-12182): chỉ áp dụng cho VIN bình thường TypeCB == "NONE"
        if (!string.Equals(entity.TypeCB, CarVinConst.TypeCB.BinhThuong, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_InvalidTypeCB",
                $"VIN '{vin}' thuộc loại đóng thùng (TypeCB='{entity.TypeCB}'). Không cập nhật ActualSpec tại đây.");

        // Guard 4 (Car.1.cs:12188-12290): nếu ActualSpec khác SpecCode → bắt buộc SerialNo, AVNCode, AVNDate + check trùng SerialNo/AVNScreenSerialNo
        if (!string.Equals(actualSpec, entity.SpecCode ?? "", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(serialNo))
                throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_SerialNoIsNotNull",
                    "Khi ActualSpec khác SpecCode, bắt buộc nhập số SerialNo.");

            var dupSerial = await db.CarVins.AnyAsync(x => x.Id != entity.Id && x.SerialNo != null && EF.Functions.Like(x.SerialNo, serialNo));
            if (dupSerial)
                throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_ExistSerialNo",
                    $"Số SerialNo '{serialNo}' đã tồn tại trên VIN khác.");

            if (string.IsNullOrWhiteSpace(avnCode))
                throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_AVNCodeIsNotNull",
                    "Khi ActualSpec khác SpecCode, bắt buộc nhập mã AVNCode.");

            if (!req.AVNDate.HasValue)
                throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_AVNDateIsNotNull",
                    "Khi ActualSpec khác SpecCode, bắt buộc nhập ngày lắp AVNDate.");

            if (!string.IsNullOrWhiteSpace(avnScreenSerialNo))
            {
                var dupScreen = await db.CarVins.AnyAsync(x => x.Id != entity.Id && x.AVNScreenSerialNo != null && EF.Functions.Like(x.AVNScreenSerialNo, avnScreenSerialNo));
                if (dupScreen)
                    throw new CarDomainException("ErridNDMSSales.Car_Vin_UpdateSparePart_ExistAVNScreenSerialNo",
                        $"AVNScreenSerialNo '{avnScreenSerialNo}' đã tồn tại trên VIN khác.");
            }
        }

        // Side-effect (Car.1.cs:12304-12309)
        entity.ActualSpec = actualSpec;
        entity.SerialNo = serialNo;
        entity.AVNCode = avnCode;
        entity.AVNDate = req.AVNDate;
        entity.AVNScreenSerialNo = avnScreenSerialNo;
        entity.AVNDateImport = DateTime.Now;
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 CarVINController.UpdateTypeCBHQ (:6961) → Biz Car_VIN_Update_TypeCB_HQ (Car.1.cs:11301-11854).
    /// </summary>
    public async Task<CarVin> UpdateTypeCBAsync(CarVinUpdateTypeCBReq req, string user)
    {
        var vin = (req.VIN ?? "").Trim().ToUpperInvariant();
        var loaiThung = (req.LoaiThung ?? "").Trim().ToUpperInvariant();
        var actualSpec = (req.ActualSpec ?? "").Trim().ToUpperInvariant();
        var serialNo = TrimOrNull(req.SerialNo);
        var inspRaw = (req.InspectionDate ?? "").Trim();

        if (string.IsNullOrEmpty(vin))
            throw new CarDomainException("ErridNDMSSales.CarVINUpdateTypeCBHQ_CarVINNull", "Số VIN không được để trống.");

        // Controller guards (CarVINController.cs:7096-7138)
        if (string.IsNullOrEmpty(loaiThung))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_LoaiThungNotNull", "Loại thùng không được để trống.");

        if (!CarVinConst.LoaiThung.Labels.ContainsKey(loaiThung))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_LoaiThungNotValid",
                $"Loại thùng '{loaiThung}' không hợp lệ (hợp lệ: {string.Join(", ", CarVinConst.LoaiThung.Labels.Keys)}).");

        if (string.IsNullOrEmpty(actualSpec))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_ActualSpecIsNotNUll", "ActualSpec bắt buộc nhập.");

        if (!DateTime.TryParseExact(inspRaw, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var inspDate))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_InvalidInspectionDate",
                $"Ngày nghiệm thu InspectionDate '{inspRaw}' không hợp lệ (yêu cầu định dạng yyyy-MM-dd).");

        var entity = await GetByVinAsync(vin)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vin}'.", 404);

        // Biz guards (Car.1.cs:11489-11823)
        if (!string.Equals(entity.TypeCB, CarVinConst.TypeCB.ChuaDongThung, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_InvalidVINTypeCB",
                $"VIN '{vin}' phải ở trạng thái chưa đóng thùng (TypeCB='N'), hiện tại: '{entity.TypeCB}'.");

        if (string.IsNullOrWhiteSpace(entity.StorageCodeCurrent))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_InvalidStorageCodeCurrent",
                $"VIN '{vin}' chưa có kho hiện tại (StorageCodeCurrent trống).");

        if (string.IsNullOrWhiteSpace(entity.PackingListNo))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_InvalidPackingListNo",
                $"VIN '{vin}' chưa có PackingListNo.");

        var specSame = string.Equals(entity.SpecCode ?? "", actualSpec, StringComparison.OrdinalIgnoreCase);
        if (!specSame && string.IsNullOrWhiteSpace(serialNo))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_SerialNull",
                "Khi ActualSpec khác SpecCode, số Serial bắt buộc nhập.");

        if (specSame && !string.IsNullOrWhiteSpace(serialNo))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TypeCB_SerialNOTNull",
                "Khi ActualSpec trùng SpecCode, không được nhập số Serial.");

        // Side-effect (Car.1.cs:11830-11845)
        entity.TypeCB = CarVinConst.TypeCB.DongThung;
        entity.LoaiThung = loaiThung;
        entity.ActualSpec = actualSpec;
        if (!string.IsNullOrWhiteSpace(serialNo)) entity.SerialNo = serialNo;
        entity.InspectionDate = inspDate;
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 CarVINController.UpdateForXNKUpdUPHQ (:6487) → Biz Car_VIN_Update_TCGUnitPrice_HQ (StorageFG.Maintain.cs:800-1065).
    /// </summary>
    public async Task<int> UpdateXnkUnitPriceAsync(List<CarVinUpdateXnkPriceItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TCGUnitPrice_TableDetailBeBlank",
                "Danh sách VIN cập nhật giá TCG không được rỗng.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var updates = new List<(CarVin Entity, decimal? Price, string FlagSell)>();

        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(vin))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TCGUnitPrice_VINNull", "Số VIN không được rỗng.");
            if (!seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TCGUnitPrice_DuplicateKeyDetail",
                    $"Trùng số VIN '{vin}' trong danh sách cập nhật.");

            var entity = await GetByVinAsync(vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vin}'.", 404);

            // Guard quan trọng (StorageFG.Maintain.cs:1020-1029 — Audit #2): không cho phép xóa TCGUnitPrice thành null nếu DB đang có giá (HasValue, kể cả 0)
            if (entity.TCGUnitPrice.HasValue && !item.TCGUnitPrice.HasValue)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TCGUnitPrice_InputCarVINTbl_TCGUnitPriceInvalid",
                    $"VIN '{vin}' đã có giá TCG ({entity.TCGUnitPrice:N0}), không được xóa trống giá.");

            if (item.TCGUnitPrice.HasValue && item.TCGUnitPrice.Value < 0)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TCGUnitPrice_InputCarVINTbl_TCGUnitPriceInvalid",
                    $"Giá TCG của VIN '{vin}' không được âm.");

            var flg = string.IsNullOrWhiteSpace(item.FlagSellOSHTC) ? entity.FlagSellOSHTC : item.FlagSellOSHTC.Trim();
            if (flg != CarVinConst.Flag.Active && flg != CarVinConst.Flag.Inactive)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_TCGUnitPrice_InvalidFlagSellOSHTC",
                    "FlagSellOSHTC chỉ nhận '1' hoặc '0'.");

            updates.Add((entity, item.TCGUnitPrice, flg));
        }

        foreach (var (entity, price, flg) in updates)
        {
            entity.TCGUnitPrice = price;
            entity.FlagSellOSHTC = flg;
            entity.LogLUDateTime = DateTime.Now;
            entity.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return updates.Count;
    }

    /// <summary>
    /// Port 1:1 CarVINController.UpdateForXNKUpdDocDlvReqDateHQ (:6645) → Biz Car_VIN_Update_DocDeliveryReqDate_HQ (StorageFG.Maintain.cs:1089-1345).
    /// </summary>
    public async Task<int> UpdateDocDeliveryReqDateAsync(List<CarVinUpdateDocReqDateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_DocDeliveryReqDate_TableDetailBeBlank",
                "Danh sách VIN cập nhật ngày yêu cầu giao hồ sơ không được rỗng.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var updates = new List<(CarVin Entity, DateTime ReqDate)>();

        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(vin))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_DocDeliveryReqDate_VINNull", "Số VIN không được rỗng.");
            if (!seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_DocDeliveryReqDate_DuplicateKeyDetail",
                    $"Trùng số VIN '{vin}' trong danh sách.");

            if (!item.DocDeliveryReqDate.HasValue)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Update_DocDeliveryReqDate_InvalidDocDeliveryReqDate",
                    $"VIN '{vin}' thiếu ngày yêu cầu giao hồ sơ (DocDeliveryReqDate).");

            var entity = await GetByVinAsync(vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vin}'.", 404);

            updates.Add((entity, item.DocDeliveryReqDate.Value));
        }

        foreach (var (entity, reqDate) in updates)
        {
            entity.DocDeliveryReqDate = reqDate;
            entity.LogLUDateTime = DateTime.Now;
            entity.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return updates.Count;
    }

    /// <summary>
    /// Port 1:1 CarVINController.UpdateForXNKUpdInforHQ (:6803) → Biz Car_VIN_UpdateMulti_HQ (StorageFG.Maintain.cs:31-698).
    /// Kiểm thứ tự ngày StoreDate <= CQStartDate <= CQEndDate <= CustomsClearanceDate <= CODate và tự động đồng bộ TaxPaymentDate = CQStartDate.
    /// </summary>
    public async Task<int> UpdateXnkInfoAsync(List<CarVinUpdateXnkInfoItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdateMulti_CarVINTableBlank",
                "Danh sách VIN cập nhật thông tin XNK không được rỗng.");

        var updates = new List<(CarVin Entity, CarVinUpdateXnkInfoItem Item)>();
        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
            var entity = await GetByVinAsync(vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vin}'.", 404);

            if (string.IsNullOrWhiteSpace(entity.PackingListNo))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdateMulti_InvalidPackingListNo",
                    $"VIN '{vin}' chưa có PackingListNo, không thể cập nhật ngày XNK.");

            // Guard StorageFG.Maintain.cs:216 (Audit #2): chỉ được cập nhật XNK khi DocumentsStatus == "P"
            if (!string.Equals(entity.DocumentsStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdateMulti_InvalidDocumentsStatus",
                    $"VIN '{vin}' có DocumentsStatus='{entity.DocumentsStatus}', chỉ cho phép cập nhật XNK khi ở trạng thái 'P'.");

            // Guard 1 (StorageFG.Maintain.cs:295-309): không được đổi StorageCodeInit đã tồn tại sang kho khác
            if (!string.IsNullOrWhiteSpace(entity.StorageCodeInit)
                && !string.IsNullOrWhiteSpace(item.StorageCodeInit)
                && !string.Equals(entity.StorageCodeInit, item.StorageCodeInit.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdateMulti_VINBeInStorage",
                    $"VIN '{vin}' đã nằm tại kho khởi tạo '{entity.StorageCodeInit}', không được đổi sang '{item.StorageCodeInit.Trim()}'.", 409);

            var store = item.StoreDate ?? entity.StoreDate;
            var cqStart = item.CQStartDate ?? entity.CQStartDate;
            var cqEnd = item.CQEndDate ?? entity.CQEndDate;
            var ccDate = item.CustomsClearanceDate ?? entity.CustomsClearanceDate;
            var coDate = item.CODate ?? entity.CODate;

            // Guard 2 (StorageFG.Maintain.cs:345-358): đã có CODate thì bắt buộc phải có StorageCodeInit
            if (coDate.HasValue && string.IsNullOrWhiteSpace(item.StorageCodeInit ?? entity.StorageCodeInit))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdateMulti_InvalidStorageCodeInit",
                    $"VIN '{vin}' có CODate nhưng thiếu kho khởi tạo (StorageCodeInit).");

            ValidateXnkDateChain(vin, store, cqStart, cqEnd, ccDate, coDate);
            updates.Add((entity, item));
        }

        var now = DateTime.Now;
        foreach (var (entity, item) in updates)
        {
            if (item.StoreDate.HasValue) entity.StoreDate = item.StoreDate;
            if (item.CQExpectedDate.HasValue) entity.CQExpectedDate = item.CQExpectedDate;
            if (item.CQStartDate.HasValue) entity.CQStartDate = item.CQStartDate;
            if (item.CQEndDate.HasValue) entity.CQEndDate = item.CQEndDate;
            if (item.CustomsClearanceDate.HasValue) entity.CustomsClearanceDate = item.CustomsClearanceDate;
            if (item.CODate.HasValue) entity.CODate = item.CODate;
            if (item.CONo != null) entity.CONo = TrimOrNull(item.CONo);
            if (!string.IsNullOrWhiteSpace(item.StorageCodeInit))
            {
                entity.StorageCodeInit = item.StorageCodeInit.Trim().ToUpperInvariant();
                if (string.IsNullOrWhiteSpace(entity.StorageCodeCurrent))
                    entity.StorageCodeCurrent = entity.StorageCodeInit;
            }
            if (item.Remark != null) entity.Remark = item.Remark.Trim();

            // Side-effect 1 (StorageFG.Maintain.cs:654 — Audit #2): luôn đồng bộ TaxPaymentDate = CQStartDate khi có CQStartDate
            if (entity.CQStartDate.HasValue)
                entity.TaxPaymentDate = entity.CQStartDate;

            // Side-effect 2..4 (StorageFG.Maintain.cs:498-505, 656-678): khi CODate != null
            if (entity.CODate.HasValue)
            {
                entity.DocumentsStatus = CarCarConst.Stage.Approved;
                if (!string.IsNullOrWhiteSpace(entity.CONo))
                {
                    entity.StatusMortageEnd = CarCarConst.Stage.Approved;
                    entity.LogDateTimeStatusMortageEnd = now;
                    entity.DRFullDocDate = now;
                }
            }

            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return updates.Count;
    }

    private static void NormalizeAndValidateCommon(CarVin m)
    {
        m.TypeCB = string.IsNullOrWhiteSpace(m.TypeCB) ? CarVinConst.TypeCB.BinhThuong : m.TypeCB.Trim().ToUpperInvariant();
        if (!CarVinConst.TypeCB.All.Contains(m.TypeCB))
            throw new CarDomainException("ErridNDMSSales.Car_VIN_InvalidTypeCB",
                $"TypeCB '{m.TypeCB}' không hợp lệ (chỉ nhận NONE, N, Y).");

        ValidateFlag01("FlagRepair", m.FlagRepair);
        ValidateFlag01("FlagSellOSHTC", m.FlagSellOSHTC);
        ValidateFlag01("FlagInvoiceAdj", m.FlagInvoiceAdj);
        ValidateFlag01("FlagDocReq", m.FlagDocReq);

        m.FlagisHTC = string.IsNullOrWhiteSpace(m.FlagisHTC) ? CarVinConst.FlagIsHtc.HTC : m.FlagisHTC.Trim();
        if (m.FlagisHTC != CarVinConst.FlagIsHtc.HTC && m.FlagisHTC != CarVinConst.FlagIsHtc.HTV)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_InvalidFlagisHTC", "FlagisHTC chỉ nhận '1' (HTC) hoặc '2' (HTV).");

        ValidateXnkDateChain(m.VIN, m.StoreDate, m.CQStartDate, m.CQEndDate, m.CustomsClearanceDate, m.CODate);
    }

    /// <summary>Guard StorageFG.Maintain.cs:372-389: khi có CODate, chuỗi ngày phải không giảm.</summary>
    private static void ValidateXnkDateChain(string vin, DateTime? store, DateTime? cqStart, DateTime? cqEnd, DateTime? cc, DateTime? co)
    {
        if (!co.HasValue) return;
        if ((store.HasValue && cqStart.HasValue && cqStart.Value.Date < store.Value.Date)
            || (cqStart.HasValue && cqEnd.HasValue && cqEnd.Value.Date < cqStart.Value.Date)
            || (cqEnd.HasValue && cc.HasValue && cc.Value.Date < cqEnd.Value.Date)
            || (cc.HasValue && co.Value.Date < cc.Value.Date))
        {
            throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdateMulti_InvalidSomeDates",
                $"VIN '{vin}' vi phạm thứ tự ngày XNK: StoreDate ≤ CQStartDate ≤ CQEndDate ≤ CustomsClearanceDate ≤ CODate.");
        }
    }

    private static void ValidateFlag01(string field, string? val)
    {
        if (val != CarVinConst.Flag.Active && val != CarVinConst.Flag.Inactive)
            throw new CarDomainException($"ErridNDMSSales.Car_VIN_Invalid{field}", $"{field} chỉ nhận '1' hoặc '0'.");
    }

    private static string? TrimOrNull(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

    static CarVinService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CarVin>> SearchWHForContextAsync(string contextMode, CarVinSearchFilter f)
    {
        var mode = (contextMode ?? "").Trim().ToLowerInvariant();
        switch (mode)
        {
            case "sto-cb-req":
                f.TypeCB = CarVinConst.TypeCB.ChuaDongThung;
                break;
            case "avail-map-vin":
                f.FlagAvailableForMap = CarVinConst.Flag.Active;
                break;
        }

        var baseRes = await SearchAsync(f);
        var items = baseRes.Items.AsEnumerable();
        items = mode switch
        {
            "rd-redeem" => items.Where(x => !string.IsNullOrWhiteSpace(x.MortageBankCode) && !x.RedeemDate.HasValue),
            "rd-invoice" => items.Where(x => !string.IsNullOrWhiteSpace(x.InvoiceNoFactory) || x.FlagDocReq == CarVinConst.Flag.Active),
            "sto-rearrange" or "ycvt-dt" or "ycvt-nb" => items.Where(x => !string.IsNullOrWhiteSpace(x.StorageCodeCurrent)),
            "sto-rearrange-cb" => items.Where(x => x.TypeCB is CarVinConst.TypeCB.ChuaDongThung or CarVinConst.TypeCB.DongThung),
            "tkhq" => items.Where(x => !x.CustomsClearanceDate.HasValue || !string.IsNullOrWhiteSpace(x.DeclarationNo)),
            "tcg-invoice" or "htc-invoice" => items.Where(x => !string.IsNullOrWhiteSpace(x.PackingListNo)),
            "pmt-avn" => items.Where(x => !string.IsNullOrWhiteSpace(x.AVNCode)),
            "pmt-transport-ins" => items.Where(x => x.StoreDate.HasValue),
            _ => items
        };

        var filtered = items.ToList();
        return new PagedResult<CarVin>(filtered, filtered.Count, baseRes.PageIndex, baseRes.PageSize);
    }

    public async Task<int> BatchUpdateActualSpecAsync(List<CarVinUpdateActualSpecReq> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_BatchActualSpec_Empty", "Danh sách cập nhật ActualSpec không được rỗng.");
        var count = 0;
        foreach (var item in items)
        {
            await UpdateActualSpecAsync(item, user);
            count++;
        }
        return count;
    }

    public async Task<int> BatchUpdateTypeCBAsync(List<CarVinUpdateTypeCBReq> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_BatchTypeCB_Empty", "Danh sách cập nhật đóng thùng TypeCB không được rỗng.");
        var count = 0;
        foreach (var item in items)
        {
            await UpdateTypeCBAsync(item, user);
            count++;
        }
        return count;
    }

    public async Task<int> MoveStorageAsync(List<CarVinStorageMoveItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_MoveStorage_Empty", "Danh sách điều chuyển kho VIN không được rỗng.");
        var count = 0;
        var now = DateTime.Now;
        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
            var toStorage = (item.StorageCodeTo ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(vin) || string.IsNullOrWhiteSpace(toStorage))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_MoveStorage_Invalid", "Số VIN và Kho đích không được rỗng.");

            var entity = await GetByVinAsync(vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vin}'.", 404);
            entity.StorageCodeTo = toStorage;
            entity.StorageCodeCurrent = toStorage;
            entity.InStorageDate = item.InStorageDate ?? now;
            if (!string.IsNullOrWhiteSpace(item.Location)) entity.Location = item.Location.Trim();
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
            count++;
        }
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<byte[]> ExportExcelAsync(CarVinSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 500;
        var data = await SearchAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_VIN");
        ApiExportPdfController.WriteStyledTableSheet(
            ws,
            "DANH SÁCH SỐ VIN & TRẠNG THÁI XNK / KHO (CAR_VIN)",
            $"Tổng số bản ghi: {data.TotalCount} · Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}",
            ["Số VIN", "Packing List", "Model", "Spec", "Spec thực tế", "Màu", "Kho hiện tại", "Loại thùng", "Ngày nhập kho", "Số tờ khai", "Ngân hàng thế chấp", "Giá TCG (VNĐ)", "Trạng thái HS"],
            data.Items.Select(x => (IReadOnlyList<string>)[
                x.VIN, x.PackingListNo ?? "-", x.ModelCode ?? "-", x.SpecCode ?? "-", x.ActualSpec ?? "-",
                x.ColorCode ?? "-", x.StorageCodeCurrent ?? x.StorageCodeInit ?? "-", x.TypeCB,
                x.StoreDate?.ToString("dd/MM/yyyy") ?? "-", x.DeclarationNo ?? "-", x.MortageBankCode ?? "-",
                x.TCGUnitPrice.HasValue ? x.TCGUnitPrice.Value.ToString("N0") : "0",
                x.DocumentsStatus ?? "-"
            ]).ToList());
        return pkg.GetAsByteArray();
    }
}
