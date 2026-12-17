using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;
using VinaCore.Core.Pdf;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc tìm kiếm Car_DeliveryOrder — port 1:1 từ CarDeliveryOrderController.Search (strWhereClause_Car_DeliveryOrder).
/// </summary>
public class CarDeliveryOrderSearchFilter
{
    public string? DeliveryOrderNo { get; set; }
    public string? DealerCode { get; set; }
    public string? SOCode { get; set; }
    public string? DeliveryOrderStatus { get; set; }
    public string? CarId { get; set; }
    public string? DeliveryVIN { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarDeliveryOrderDetailInputItem
{
    public string CarId { get; set; } = "";
    public string? StorageCode { get; set; }
    public DateTime? DeliveryOutDate { get; set; }
    public DateTime? DeliveryExpectedDate { get; set; }
    public string? DeliveryRemark { get; set; }
}

public class CarDeliveryOrderCreateReq
{
    public string? DeliveryOrderNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DeliveryAddress { get; set; }
    public string? TransportCompanyName { get; set; }
    public string? TransportCompanyPhoneNo { get; set; }
    public string? TransportCompanyFaxNo { get; set; }
    public string? md_DealerName { get; set; }
    public string? md_DealerPhoneNo { get; set; }
    public string? md_DealerFaxNo { get; set; }
    public List<CarDeliveryOrderDetailInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng dòng chi tiết xe trong Lệnh xuất xe.</summary>
public class CarDeliveryOrderDetailUpdateItem
{
    public int? Id { get; set; }
    public string? CarId { get; set; }
    public string? StorageCode { get; set; }
    public DateTime? DeliveryOutDate { get; set; }
    public DateTime? DeliveryExpectedDate { get; set; }
    public string? DeliveryRemark { get; set; }
}

/// <summary>DTO cập nhật từng phần Car_DeliveryOrder (nullable chống wipe cột khi partial PUT / MVC Edit).</summary>
public class CarDeliveryOrderUpdateReq
{
    public string? DeliveryAddress { get; set; }
    public string? TransportCompanyName { get; set; }
    public string? TransportCompanyPhoneNo { get; set; }
    public string? TransportCompanyFaxNo { get; set; }
    public string? md_DealerName { get; set; }
    public string? md_DealerPhoneNo { get; set; }
    public string? md_DealerFaxNo { get; set; }
    public string? DeliveryRemark { get; set; }
    public List<CarDeliveryOrderDetailUpdateItem>? Details { get; set; }
}

public record CarDeliveryOrderConfirmEndReq(string CarId, DateTime DeliveryEndDate, string? ConfirmRemark);
public record CarDeliveryOrderDetailConfirmReq(DateTime? DeliveryEndDate = null, string? ConfirmRemark = null);

public interface ICarDeliveryOrderService
{
    Task<string> GetSeqForCarDeliveryOrderAsync();
    Task<PagedResult<CarDeliveryOrder>> SearchAsync(CarDeliveryOrderSearchFilter filter);
    Task<CarDeliveryOrder?> GetByIdAsync(int id);
    Task<CarDeliveryOrder?> GetByDeliveryOrderNoAsync(string deliveryOrderNo);
    Task<CarDeliveryOrder> CreateHQAsync(CarDeliveryOrderCreateReq req, string user);
    Task<CarDeliveryOrder> UpdateHQAsync(string deliveryOrderNo, CarDeliveryOrderUpdateReq req, string user);
    Task<CarDeliveryOrder> Approve1ConfirmHQAsync(string deliveryOrderNo, string user);
    Task<CarDeliveryOrder> Approve1RejectHQAsync(string deliveryOrderNo, string user);
    Task<CarDeliveryOrder> Approve2ConfirmHQAsync(string deliveryOrderNo, string user);
    Task<CarDeliveryOrder> Approve2RejectHQAsync(string deliveryOrderNo, string user);
    Task<CarDeliveryOrder> ConfirmDeliveryEndAsync(string deliveryOrderNo, CarDeliveryOrderConfirmEndReq req, string user);
    Task<CarDeliveryOrder> ConfirmDeliveryDetailAsync(string deliveryOrderNo, int detailId, CarDeliveryOrderDetailConfirmReq? req, string user);
    Task<CarDeliveryOrder> CancelHQAsync(string deliveryOrderNo, string user);
    Task DeleteHQAsync(string deliveryOrderNo, string user);
    Task DeleteDetailHQAsync(string deliveryOrderNo, string carId, string user);
    Task<byte[]> ExportExcelAsync(CarDeliveryOrderSearchFilter filter);
    Task<byte[]> ExportForHcareExcelAsync(CarDeliveryOrderSearchFilter filter);
    Task<byte[]> GeneratePdfAsync(string deliveryOrderNo);
}

public class CarDeliveryOrderService(AppDbContext db) : ICarDeliveryOrderService
{
    static CarDeliveryOrderService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqForCarDeliveryOrderAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}LXX";
        var existing = await db.CarDeliveryOrders.AsNoTracking()
            .Where(x => EF.Functions.Like(x.DeliveryOrderNo, $"{prefix}%"))
            .Select(x => x.DeliveryOrderNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max)
                max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<CarDeliveryOrder>> SearchAsync(CarDeliveryOrderSearchFilter f)
    {
        var q = db.CarDeliveryOrders.AsNoTracking()
            .Include(x => x.Details)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DeliveryOrderNo))
        {
            var pat = $"%{f.DeliveryOrderNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DeliveryOrderNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var pat = $"%{f.DealerCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DeliveryOrderStatus))
        {
            var statuses = f.DeliveryOrderStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0)
                q = q.Where(x => statuses.Contains(x.DeliveryOrderStatus));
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
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.DeliveryVIN))
        {
            var pat = $"%{f.DeliveryVIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.DeliveryVIN ?? "", pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var pat = $"%{f.SOCode.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.OSOSOCode ?? "", pat)));
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<CarDeliveryOrder>(items, total, pageIndex, pageSize);
    }

    public Task<CarDeliveryOrder?> GetByIdAsync(int id)
        => db.CarDeliveryOrders.AsNoTracking()
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == id);

    public Task<CarDeliveryOrder?> GetByDeliveryOrderNoAsync(string deliveryOrderNo)
    {
        var key = deliveryOrderNo.Trim();
        return db.CarDeliveryOrders.AsNoTracking()
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
    }

    public async Task<CarDeliveryOrder> CreateHQAsync(CarDeliveryOrderCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.Car_DeliveryOrder_Create_InvalidInput", "Dữ liệu đầu vào Car_DeliveryOrder không hợp lệ.");

        var deliveryOrderNo = (req.DeliveryOrderNo ?? "").Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(deliveryOrderNo))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrder_CreateHQ_DeliveryOrderNoEmpty", "Số lệnh xuất xe (DeliveryOrderNo) không được để trống.");

        if (deliveryOrderNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCreate_InvalidDeliveryOrderNo", $"Số lệnh xuất xe '{deliveryOrderNo}' phải từ 5 ký tự trở lên.");

        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrder_CreateHQ_DealerCodeInvalid", "Mã đại lý (DealerCode) không được để trống.");

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCreate_TableDetailBeBlank", "Danh sách chi tiết xe (Car_DeliveryOrderDetail) không được để trống.");

        if (await db.CarDeliveryOrders.AnyAsync(x => x.DeliveryOrderNo == deliveryOrderNo))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderFound", $"Số lệnh xuất xe '{deliveryOrderNo}' đã tồn tại.", 409);

        var now = DateTime.Now;
        var seenCars = new HashSet<string>(StringComparer.Ordinal);
        var details = new List<CarDeliveryOrderDetail>();
        var carsToLock = new List<CarCar>();

        long seq = 0;
        foreach (var item in req.Details)
        {
            seq++;
            var carId = (item.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId) || !seenCars.Add(carId))
                throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCreate_DuplicateKeyDetail", $"Mã xe '{carId}' bị trống hoặc trùng lặp trong lệnh xuất xe.", 409);

            // myCar_CheckCar (Master.Car.1.cs:28-180)
            var car = await db.CarCars.FirstOrDefaultAsync(x => x.CarId == carId);
            if (car == null)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe CarId '{carId}'.", 404);

            if (car.FlagActive != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive", $"Xe '{carId}' đã bị hủy (FlagActive={car.FlagActive}).");

            if (car.DeliveryStatus != CarCarConst.Stage.Pending)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidDeliveryStatus", $"Xe '{carId}' có DeliveryStatus='{car.DeliveryStatus}', yêu cầu 'P' mới được tạo LXX.");

            if (car.FlagAllowChangeVIN != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagAllowChangeVIN", $"Xe '{carId}' có FlagAllowChangeVIN='{car.FlagAllowChangeVIN}', không cho phép tạo LXX.");

            if (string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINFree", $"Xe '{carId}' chưa được ghép số VIN.");

            if (car.DealerCode != dealerCode)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDealerAccessDeny", $"Xe '{carId}' thuộc đại lý '{car.DealerCode}', không khớp đại lý '{dealerCode}'.");

            // myCar_CheckVIN (Master.Car.1.cs:181-240 & 20019-20046 & 20390-20477)
            var vin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == car.VIN);
            if (vin == null)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy thông tin VIN '{car.VIN}'.", 404);

            if (string.IsNullOrWhiteSpace(vin.StorageCodeCurrent))
                throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCreate_DetailStorageCodeCurrentBeBlank", $"VIN '{vin.VIN}' chưa có kho hiện tại (StorageCodeCurrent).");

            if (vin.CQStartDate == null || vin.CQStartDate.Value.Date > DateTime.Today)
                throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCreate_InvalidDetailCQStartDate", $"VIN '{vin.VIN}' thiếu hoặc chưa tới ngày KTCL (CQStartDate).");

            if (car.AssemblyStatus == CarCarConst.AssemblyStatus.CBU)
            {
                if (vin.TaxPaymentDate == null || vin.CQStartDate == null || vin.CustomsClearanceDate == null)
                    throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCreate_TblCarVIN_InvalidTaxPaymentDateorCQEndDateOrCustomsClearanceDate", $"Xe CBU '{car.VIN}' thiếu ngày nộp thuế / KTCL / thông quan.");
            }
            else if (car.AssemblyStatus == CarCarConst.AssemblyStatus.CKD)
            {
                if (vin.CQStartDate == null)
                    throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCreate_TblCarVIN_InvalidTaxPaymentDateorCQEndDate", $"Xe CKD '{car.VIN}' thiếu ngày KTCL (CQStartDate).");
            }

            // Check CarId belonging to another active LXX (Master.Car.1.cs:20319-20355)
            var dupOther = await db.CarDeliveryOrderDetails.AsNoTracking()
                .Include(d => d.DeliveryOrder)
                .FirstOrDefaultAsync(d =>
                    d.CarId == carId
                    && d.DeliveryOrderNo != deliveryOrderNo
                    && (d.ConfirmStatus == "P" || d.ConfirmStatus == "A" || d.ConfirmStatus == "A1" || d.ConfirmStatus == "A2" || d.ConfirmStatus == "F")
                    && d.DeliveryOrder != null
                    && (d.DeliveryOrder.DeliveryOrderStatus == "P" || d.DeliveryOrder.DeliveryOrderStatus == "A" || d.DeliveryOrder.DeliveryOrderStatus == "A1" || d.DeliveryOrder.DeliveryOrderStatus == "A2" || d.DeliveryOrder.DeliveryOrderStatus == "F"));

            if (dupOther != null)
                throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCreate_CarIdBelongToAnotherDeliveryOrder", $"Xe '{carId}' đã thuộc lệnh xuất xe '{dupOther.DeliveryOrderNo}' (trạng thái '{dupOther.DeliveryOrder?.DeliveryOrderStatus}').", 409);

            // Check unfinished old flow (Master.Car.1.cs:20108-20260)
            var unfinished = await db.CarDeliveryOrderDetails.AsNoTracking()
                .AnyAsync(d => d.CarId == carId
                    && d.DeliveryOrderNo != deliveryOrderNo
                    && d.ConfirmStatus != "R"
                    && d.ConfirmStatus != "C"
                    && d.DeliveryEndDate == null);
            if (unfinished)
                throw new CarDomainException("ErridNDMSSales.CarDeliveryOrder_Create_ExistOther_NotFinshised", $"Xe '{carId}' còn luồng xuất xe cũ chưa hoàn tất nhận xe.", 409);

            // Compute payment & guarantee % from existing Pmt tables (SQLite không hỗ trợ SumAsync trên decimal)
            var pmtAmounts = await db.PmtPaymentDetails.AsNoTracking()
                .Where(p => p.CarId == carId)
                .Select(p => p.Amount)
                .ToListAsync();
            var pmtTotal = pmtAmounts.Sum();
            var grtRow = await db.PmtGuaranteeDetails.AsNoTracking()
                .Include(g => g.Guarantee)
                .FirstOrDefaultAsync(g => g.CarId == carId && (g.GuaranteeDetailStatus == "A" || g.GuaranteeDetailStatus == "F" || g.GuaranteeDetailStatus == "P"));

            var pmtPct = car.UnitPriceActual > 0 ? Math.Round(pmtTotal * 100m / car.UnitPriceActual, 2) : 0m;
            var grtPct = (car.UnitPriceActual > 0 && grtRow != null) ? Math.Round(grtRow.GuaranteeValue * 100m / car.UnitPriceActual, 2) : 0m;

            details.Add(new CarDeliveryOrderDetail
            {
                MyIdxSeq = seq,
                DeliveryOrderNo = deliveryOrderNo,
                CarId = carId,
                StorageCode = string.IsNullOrWhiteSpace(item.StorageCode) ? vin.StorageCodeCurrent : item.StorageCode.Trim(),
                CVStorageCodeCurrent = vin.StorageCodeCurrent,
                DeliveryVIN = car.VIN,
                DeliveryOutDate = item.DeliveryOutDate,
                DeliveryExpectedDate = item.DeliveryExpectedDate,
                DeliveryRemark = item.DeliveryRemark?.Trim(),
                ConfirmStatus = CarDeliveryOrderConst.Status.Pending,
                ModelCode = car.ModelCode,
                ColorCode = car.ColorCode,
                SpecCode = car.SpecCode,
                SpecDescription = car.SpecDescription,
                ActualSpec = vin.ActualSpec,
                AC_SpecDescription = car.SpecDescription,
                PMGBankGuaranteeNo = grtRow?.GuaranteeNo,
                VINColorCode = vin.ColorCode,
                CVEngineNo = vin.EngineNo,
                PaymentPercent = pmtPct,
                GuaranteePercent = grtPct,
                OSOSOCode = car.SOCode,
                CVLocation = vin.Location,
                UnitPriceActual = car.UnitPriceActual,
                BankCode = grtRow?.Guarantee?.BankCode,
                LogLUDateTime = now,
                LogLUBy = user
            });

            carsToLock.Add(car);
        }

        // Side-effect: Car_Car.FlagAllowChangeVIN = '0' (Master.Car.1.cs:20272-20286)
        foreach (var car in carsToLock)
        {
            car.FlagAllowChangeVIN = CarVinConst.Flag.Inactive;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        var entity = new CarDeliveryOrder
        {
            DeliveryOrderNo = deliveryOrderNo,
            DealerCode = dealerCode,
            DeliveryAddress = req.DeliveryAddress?.Trim(),
            TransportCompanyName = req.TransportCompanyName?.Trim(),
            TransportCompanyPhoneNo = req.TransportCompanyPhoneNo?.Trim(),
            TransportCompanyFaxNo = req.TransportCompanyFaxNo?.Trim(),
            md_DealerName = string.IsNullOrWhiteSpace(req.md_DealerName) ? $"Đại lý {dealerCode}" : req.md_DealerName.Trim(),
            md_DealerPhoneNo = req.md_DealerPhoneNo?.Trim(),
            md_DealerFaxNo = req.md_DealerFaxNo?.Trim(),
            DeliveryOrderStatus = CarDeliveryOrderConst.Status.Pending,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = details
        };

        db.CarDeliveryOrders.Add(entity);
        await db.SaveChangesAsync();
        return (await GetByDeliveryOrderNoAsync(deliveryOrderNo))!;
    }

    /// <summary>Maker != Checker: người tạo LXX không được tự duyệt (trừ tài khoản hệ thống).</summary>
    private static void EnsureMakerNotChecker(CarDeliveryOrder entity, string actor, string action)
    {
        if (string.IsNullOrWhiteSpace(entity.CreatedBy) || string.IsNullOrWhiteSpace(actor)) return;
        if (string.Equals(actor.Trim(), "system", StringComparison.OrdinalIgnoreCase)) return;
        if (string.Equals(entity.CreatedBy.Trim(), actor.Trim(), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException($"Người lập lệnh xuất xe '{entity.DeliveryOrderNo}' không được tự {action}. Vui lòng để người khác thực hiện.");
    }

    /// <summary>Chặn duyệt/phát hành LXX khi tổng thanh toán + bảo lãnh đã duyệt chưa đủ 100% giá trị xe.</summary>
    private async Task EnsureFullPaymentOrGuaranteeAsync(CarCar car)
    {
        // Xe đã được xác nhận đủ thanh toán theo chính sách hiện có (PaymentStatus = F) → hợp lệ
        if (car.PaymentStatus == CarCarConst.Stage.Finished) return;
        if (car.UnitPriceActual <= 0) return;

        var paid = (await db.PmtPaymentDetails.AsNoTracking()
            .Where(p => p.CarId == car.CarId)
            .Select(p => p.Amount)
            .ToListAsync()).Sum();
        var guaranteed = (await db.PmtGuaranteeDetails.AsNoTracking()
            .Where(g => g.CarId == car.CarId && (g.GuaranteeDetailStatus == "A" || g.GuaranteeDetailStatus == "F"))
            .Select(g => g.GuaranteeValue)
            .ToListAsync()).Sum();

        if (paid + guaranteed < car.UnitPriceActual)
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderApprove_NotEnoughPayment",
                $"Xe '{car.CarId}' chưa đủ 100% thanh toán/bảo lãnh ngân hàng: đã thanh toán {paid:N0} + bảo lãnh đã duyệt {guaranteed:N0} < giá trị xe {car.UnitPriceActual:N0}. Không thể duyệt/phát hành lệnh xuất xe.", 409);
    }

    public async Task<CarDeliveryOrder> UpdateHQAsync(string deliveryOrderNo, CarDeliveryOrderUpdateReq req, string user)
    {
        var key = deliveryOrderNo.Trim();
        var entity = await db.CarDeliveryOrders
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);

        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        if (entity.DeliveryOrderStatus != CarDeliveryOrderConst.Status.Pending && entity.DeliveryOrderStatus != CarDeliveryOrderConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderStatusNotMatched", $"Chỉ được sửa LXX ở trạng thái 'P' hoặc 'A1' (hiện tại '{entity.DeliveryOrderStatus}').", 409);

        var now = DateTime.Now;
        if (req.DeliveryAddress != null) entity.DeliveryAddress = req.DeliveryAddress.Trim();
        if (req.TransportCompanyName != null) entity.TransportCompanyName = req.TransportCompanyName.Trim();
        if (req.TransportCompanyPhoneNo != null) entity.TransportCompanyPhoneNo = req.TransportCompanyPhoneNo.Trim();
        if (req.TransportCompanyFaxNo != null) entity.TransportCompanyFaxNo = req.TransportCompanyFaxNo.Trim();
        if (req.md_DealerName != null) entity.md_DealerName = req.md_DealerName.Trim();
        if (req.md_DealerPhoneNo != null) entity.md_DealerPhoneNo = req.md_DealerPhoneNo.Trim();
        if (req.md_DealerFaxNo != null) entity.md_DealerFaxNo = req.md_DealerFaxNo.Trim();
        if (req.DeliveryRemark != null)
        {
            foreach (var d in entity.Details)
            {
                d.DeliveryRemark = req.DeliveryRemark.Trim();
                d.LogLUDateTime = now;
                d.LogLUBy = user;
            }
        }
        if (req.Details != null && req.Details.Count > 0)
        {
            foreach (var item in req.Details)
            {
                CarDeliveryOrderDetail? dtl = null;
                if (item.Id.HasValue && item.Id.Value > 0)
                    dtl = entity.Details.FirstOrDefault(d => d.Id == item.Id.Value);
                if (dtl == null && !string.IsNullOrWhiteSpace(item.CarId))
                {
                    var cid = item.CarId.Trim();
                    dtl = entity.Details.FirstOrDefault(d => string.Equals(d.CarId, cid, StringComparison.OrdinalIgnoreCase));
                }
                if (dtl == null) continue;

                if (item.StorageCode != null) dtl.StorageCode = item.StorageCode.Trim();
                if (item.DeliveryOutDate.HasValue) dtl.DeliveryOutDate = item.DeliveryOutDate;
                if (item.DeliveryExpectedDate.HasValue) dtl.DeliveryExpectedDate = item.DeliveryExpectedDate;
                if (item.DeliveryRemark != null) dtl.DeliveryRemark = item.DeliveryRemark.Trim();
                dtl.LogLUDateTime = now;
                dtl.LogLUBy = user;
            }
        }
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return (await GetByDeliveryOrderNoAsync(key))!;
    }

    public async Task<CarDeliveryOrder> Approve1ConfirmHQAsync(string deliveryOrderNo, string user)
    {
        var key = (deliveryOrderNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderApprove1_DeliveryOrderNoEmpty", "Số lệnh xuất xe không được để trống.");

        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        if (entity.DeliveryOrderStatus != CarDeliveryOrderConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderStatusNotMatched", $"LXX '{key}' có trạng thái '{entity.DeliveryOrderStatus}', phải ở 'P' mới duyệt cấp 1.", 409);

        EnsureMakerNotChecker(entity, user, "duyệt cấp 1");

        var now = DateTime.Now;
        entity.DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved1;
        entity.ApprovedDate1 = now;
        entity.ApprovedBy1 = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return (await GetByDeliveryOrderNoAsync(key))!;
    }

    public async Task<CarDeliveryOrder> Approve1RejectHQAsync(string deliveryOrderNo, string user)
    {
        var key = (deliveryOrderNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderApprove1_DeliveryOrderNoEmpty", "Số lệnh xuất xe không được để trống.");

        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        if (entity.DeliveryOrderStatus != CarDeliveryOrderConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderStatusNotMatched", $"LXX '{key}' có trạng thái '{entity.DeliveryOrderStatus}', phải ở 'P' mới từ chối cấp 1.", 409);

        var now = DateTime.Now;
        entity.DeliveryOrderStatus = CarDeliveryOrderConst.Status.Rejected;
        entity.ApprovedDate1 = now;
        entity.ApprovedBy1 = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.ConfirmStatus = CarDeliveryOrderConst.Status.Rejected;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        // Side-effect: Car_Car.FlagAllowChangeVIN = '1' (Master.Car.1.cs:21888)
        var carIds = entity.Details.Select(d => d.CarId).ToList();
        var cars = await db.CarCars.Where(c => carIds.Contains(c.CarId)).ToListAsync();
        foreach (var car in cars)
        {
            car.FlagAllowChangeVIN = CarVinConst.Flag.Active;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return (await GetByDeliveryOrderNoAsync(key))!;
    }

    public async Task<CarDeliveryOrder> Approve2ConfirmHQAsync(string deliveryOrderNo, string user)
    {
        var key = (deliveryOrderNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderApprove2_DeliveryOrderNoEmpty", "Số lệnh xuất xe không được để trống.");

        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        if (entity.DeliveryOrderStatus != CarDeliveryOrderConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderStatusNotMatched", $"LXX '{key}' có trạng thái '{entity.DeliveryOrderStatus}', phải ở 'A1' mới duyệt cấp 2.", 409);

        EnsureMakerNotChecker(entity, user, "duyệt cấp 2");

        var carIds = entity.Details.Select(d => d.CarId).ToList();
        var cars = await db.CarCars.Where(c => carIds.Contains(c.CarId)).ToDictionaryAsync(c => c.CarId);

        foreach (var d in entity.Details)
        {
            if (!cars.TryGetValue(d.CarId, out var car))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe '{d.CarId}'.", 404);

            if (string.IsNullOrWhiteSpace(car.VIN))
                throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderApprove2_InvalidVIN", $"Xe '{d.CarId}' đã bị tháo VIN trước khi duyệt cấp 2.");

            if (car.FlagActive != CarVinConst.Flag.Active || car.DeliveryStatus != CarCarConst.Stage.Pending)
                throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderApprove2_InvalidDetailCarStatus", $"Xe '{d.CarId}' có FlagActive='{car.FlagActive}', DeliveryStatus='{car.DeliveryStatus}' không hợp lệ để duyệt cấp 2.", 409);

            await EnsureFullPaymentOrGuaranteeAsync(car);
        }

        var now = DateTime.Now;
        entity.DeliveryOrderStatus = CarDeliveryOrderConst.Status.Approved2;
        entity.ApprovedDate2 = now;
        entity.ApprovedBy2 = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            var car = cars[d.CarId];
            d.ConfirmStatus = CarDeliveryOrderConst.Status.Approved;
            d.DeliveryVIN = car.VIN;
            d.cdo_ApprovedDate2 = now;
            d.LogLUDateTime = now;
            d.LogLUBy = user;

            car.DeliveryStatus = CarCarConst.Stage.Approved;
            car.FlagAllowChangeVIN = CarVinConst.Flag.Inactive;
            car.LogLUDateTime = now;
            car.LogLUBy = user;

            // Side-effect kho: ghi nhận giao dịch xuất kho Sto_StorageTransaction & cập nhật vị trí VIN
            if (!string.IsNullOrWhiteSpace(car.VIN))
            {
                var vinEntity = await db.CarVins.FirstOrDefaultAsync(v => v.VIN == car.VIN);
                var fromStorage = !string.IsNullOrWhiteSpace(d.StorageCode) ? d.StorageCode : (vinEntity?.StorageCodeCurrent ?? "KHO-NB");
                var toStorage = $"DL-{entity.DealerCode}";
                var hasTx = await db.StoStorageTransactions.AsNoTracking()
                    .AnyAsync(t => t.VIN == car.VIN && t.RefNo == key && t.RefType == StoStorageTransactionConst.RefTypeConst.Out);
                if (!hasTx)
                {
                    db.StoStorageTransactions.Add(new StoStorageTransaction
                    {
                        VIN = car.VIN,
                        RefNo = key,
                        RefType = StoStorageTransactionConst.RefTypeConst.Out,
                        StorageCode = fromStorage,
                        StorageCodeTo = toStorage,
                        DTimeFrom = now,
                        CreatedDTime = now,
                        CreatedBy = user,
                        Remark = $"Xuất kho theo Lệnh xuất xe {key} tới đại lý {entity.DealerCode}",
                        FlagInDay = "0",
                        LogLUDateTime = now,
                        LogLUBy = user
                    });
                }
                if (vinEntity != null)
                {
                    vinEntity.StorageCodeCurrent = toStorage;
                    vinEntity.LogLUDateTime = now;
                    vinEntity.LogLUBy = user;
                }
            }
        }

        await db.SaveChangesAsync();
        return (await GetByDeliveryOrderNoAsync(key))!;
    }

    public async Task<CarDeliveryOrder> Approve2RejectHQAsync(string deliveryOrderNo, string user)
    {
        var key = (deliveryOrderNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderApprove2_DeliveryOrderNoEmpty", "Số lệnh xuất xe không được để trống.");

        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        if (entity.DeliveryOrderStatus != CarDeliveryOrderConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderStatusNotMatched", $"LXX '{key}' có trạng thái '{entity.DeliveryOrderStatus}', phải ở 'A1' mới trả về 'P'.", 409);

        var now = DateTime.Now;
        // Master.Car.1.cs:22137: Approve2 Reject đưa trạng thái LXX về P
        entity.DeliveryOrderStatus = CarDeliveryOrderConst.Status.Pending;
        entity.ApprovedDate2 = now;
        entity.ApprovedBy2 = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return (await GetByDeliveryOrderNoAsync(key))!;
    }

    public async Task<CarDeliveryOrder> ConfirmDeliveryEndAsync(string deliveryOrderNo, CarDeliveryOrderConfirmEndReq req, string user)
    {
        var key = deliveryOrderNo.Trim();
        var carId = req.CarId.Trim();
        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        var dtl = entity.Details.FirstOrDefault(d => d.CarId == carId);
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderDetailNotFound", $"Không tìm thấy chi tiết xe '{carId}' trong LXX '{key}'.", 404);

        if (dtl.ConfirmStatus != CarDeliveryOrderConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderDetailConfirmStatusNotMatched", $"Chi tiết xe '{carId}' có ConfirmStatus='{dtl.ConfirmStatus}', phải ở 'A' mới xác nhận nhận xe.", 409);

        var now = DateTime.Now;
        dtl.DeliveryEndDate = req.DeliveryEndDate;
        dtl.ConfirmStatus = CarDeliveryOrderConst.Status.Finished;
        dtl.ConfirmDate = now;
        dtl.ConfirmBy = user;
        dtl.ConfirmRemark = req.ConfirmRemark?.Trim();
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        var car = await db.CarCars.FirstOrDefaultAsync(c => c.CarId == carId);
        if (car != null)
        {
            car.DeliveryStatus = CarCarConst.Stage.Finished;
            car.LogLUDateTime = now;
            car.LogLUBy = user;

            if (!string.IsNullOrWhiteSpace(car.VIN))
            {
                var vinEntity = await db.CarVins.FirstOrDefaultAsync(v => v.VIN == car.VIN);
                if (vinEntity != null)
                {
                    vinEntity.DocumentsStatus = "F";
                    vinEntity.LogLUDateTime = now;
                    vinEntity.LogLUBy = user;
                }
                var stoTx = await db.StoStorageTransactions
                    .FirstOrDefaultAsync(t => t.VIN == car.VIN && t.RefNo == key && t.RefType == StoStorageTransactionConst.RefTypeConst.Out && t.DTimeTo == null);
                if (stoTx != null)
                {
                    stoTx.DTimeTo = req.DeliveryEndDate;
                    stoTx.RefNoTo = key;
                    stoTx.LogLUDateTime = now;
                    stoTx.LogLUBy = user;
                }
            }
        }

        if (entity.Details.All(d => d.ConfirmStatus == CarDeliveryOrderConst.Status.Finished))
            entity.DeliveryOrderStatus = CarDeliveryOrderConst.Status.Finished;

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return (await GetByDeliveryOrderNoAsync(key))!;
    }

    public async Task<CarDeliveryOrder> ConfirmDeliveryDetailAsync(string deliveryOrderNo, int detailId, CarDeliveryOrderDetailConfirmReq? req, string user)
    {
        var key = deliveryOrderNo.Trim();
        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        var dtl = entity.Details.FirstOrDefault(d => d.Id == detailId);
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderDetailNotFound", $"Không tìm thấy dòng chi tiết #{detailId} trong LXX '{key}'.", 404);

        return await ConfirmDeliveryEndAsync(
            key,
            new CarDeliveryOrderConfirmEndReq(
                dtl.CarId,
                req?.DeliveryEndDate ?? DateTime.Now,
                string.IsNullOrWhiteSpace(req?.ConfirmRemark) ? "Xác nhận đã giao xe cho đại lý" : req!.ConfirmRemark),
            user);
    }

    public async Task DeleteDetailHQAsync(string deliveryOrderNo, string carId, string user)
    {
        var key = (deliveryOrderNo ?? "").Trim();
        var cId = (carId ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderDetailDelete_DeliveryOrderNoEmpty", "Số lệnh xuất xe không được để trống.");

        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        if (entity.DeliveryOrderStatus is CarDeliveryOrderConst.Status.Approved2 or CarDeliveryOrderConst.Status.Finished)
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderDetailDelete_InvalidStatus", $"LXX '{key}' đã duyệt cấp 2 hoặc đã hoàn tất, không được xóa dòng xe '{cId}'.", 409);

        var dtl = entity.Details.FirstOrDefault(d => d.CarId == cId);
        if (dtl == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderDetailNotFound", $"Không tìm thấy xe '{cId}' trong LXX '{key}'.", 404);

        // Guard: đã tạo YCVT (Sto_TranspReqDtl) khác R/C → chặn xóa (Master.Car.1.cs:21313-21345)
        var hasTranspReq = await db.StoTranspReqDetails.AsNoTracking()
            .AnyAsync(t => t.TranspReqType == StoTranspReqConst.TranspReqType.CarTransport
                && t.RefOrdNo == key
                && t.CarId == cId
                && t.TranspReqDtlStatus != "R"
                && t.TranspReqDtlStatus != "C");
        if (hasTranspReq)
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderDetailDelete_ExistTranspReqNo", $"Xe '{cId}' trong LXX '{key}' đã có Yêu cầu Vận tải đang hiệu lực, không được xóa.", 409);

        var now = DateTime.Now;
        if (dtl.ConfirmStatus == CarDeliveryOrderConst.Status.Approved
            && !string.IsNullOrWhiteSpace(dtl.DeliveryVIN)
            && !string.IsNullOrWhiteSpace(dtl.StorageCode))
        {
            var vinEntity = await db.CarVins.FirstOrDefaultAsync(v => v.VIN == dtl.DeliveryVIN);
            if (vinEntity != null)
            {
                vinEntity.StorageCodeCurrent = dtl.StorageCode;
                vinEntity.LogLUDateTime = now;
                vinEntity.LogLUBy = user;
            }
        }
        db.CarDeliveryOrderDetails.Remove(dtl);
        entity.Details.Remove(dtl);
        if (entity.Details.Count == 0)
            db.CarDeliveryOrders.Remove(entity);

        // Side-effect: phục hồi Car_Car.DeliveryStatus = 'P', FlagAllowChangeVIN = '1' (Master.Car.1.cs:21582-21590)
        var car = await db.CarCars.FirstOrDefaultAsync(c => c.CarId == cId);
        if (car != null)
        {
            car.DeliveryStatus = CarCarConst.Stage.Pending;
            car.FlagAllowChangeVIN = CarVinConst.Flag.Active;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
    }

    public async Task<CarDeliveryOrder> CancelHQAsync(string deliveryOrderNo, string user)
    {
        var key = (deliveryOrderNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCancel_DeliveryOrderNoEmpty", "Số lệnh xuất xe không được để trống.");

        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        if (entity.DeliveryOrderStatus is not (CarDeliveryOrderConst.Status.Pending or CarDeliveryOrderConst.Status.Approved1 or CarDeliveryOrderConst.Status.Approved2))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderStatusNotMatched", $"LXX '{key}' đang ở trạng thái '{entity.DeliveryOrderStatus}', chỉ hủy được khi P/A1/A2.", 409);

        var carIds = entity.Details.Select(d => d.CarId).ToList();
        var hasTranspReq = await db.StoTranspReqDetails.AsNoTracking()
            .AnyAsync(t => t.TranspReqType == StoTranspReqConst.TranspReqType.CarTransport
                && t.RefOrdNo == key
                && t.TranspReqDtlStatus != "R"
                && t.TranspReqDtlStatus != "C");
        if (hasTranspReq)
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderCancel_ExistTranspReqNo", $"LXX '{key}' đã có Yêu cầu Vận tải đang hiệu lực, không được hủy.", 409);

        var now = DateTime.Now;
        var wasApproved2 = entity.DeliveryOrderStatus == CarDeliveryOrderConst.Status.Approved2;
        entity.DeliveryOrderStatus = CarDeliveryOrderConst.Status.Cancel;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        // Hủy sau A2: đảo ngược phiếu xuất kho (OUT) đã sinh để không lệch tồn kho
        if (wasApproved2)
        {
            var outTxs = await db.StoStorageTransactions
                .Where(t => t.RefNo == key && t.RefType == StoStorageTransactionConst.RefTypeConst.Out && t.DTimeTo == null)
                .ToListAsync();
            db.StoStorageTransactions.RemoveRange(outTxs);
        }

        foreach (var d in entity.Details)
        {
            if (d.ConfirmStatus == CarDeliveryOrderConst.Status.Approved && !string.IsNullOrWhiteSpace(d.DeliveryVIN))
            {
                var vinEntity = await db.CarVins.FirstOrDefaultAsync(v => v.VIN == d.DeliveryVIN);
                if (vinEntity != null && !string.IsNullOrWhiteSpace(d.StorageCode))
                {
                    vinEntity.StorageCodeCurrent = d.StorageCode;
                    vinEntity.LogLUDateTime = now;
                    vinEntity.LogLUBy = user;
                }
            }
            d.ConfirmStatus = CarDeliveryOrderConst.Status.Cancel;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        var cars = await db.CarCars.Where(c => carIds.Contains(c.CarId)).ToListAsync();
        foreach (var car in cars)
        {
            car.DeliveryStatus = CarCarConst.Stage.Pending;
            car.FlagAllowChangeVIN = CarVinConst.Flag.Active;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return (await GetByDeliveryOrderNoAsync(key))!;
    }

    public async Task DeleteHQAsync(string deliveryOrderNo, string user)
    {
        var key = (deliveryOrderNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderDelete_DeliveryOrderNoEmpty", "Số lệnh xuất xe không được để trống.");

        var entity = await db.CarDeliveryOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.DeliveryOrderNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        if (entity.DeliveryOrderStatus is not (CarDeliveryOrderConst.Status.Pending or CarDeliveryOrderConst.Status.Rejected or CarDeliveryOrderConst.Status.Cancel))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderStatusNotMatched", $"LXX '{key}' đang ở trạng thái '{entity.DeliveryOrderStatus}', chỉ xóa được khi P/R/C.", 409);

        var hasTranspReq = await db.StoTranspReqDetails.AsNoTracking()
            .AnyAsync(t => t.TranspReqType == StoTranspReqConst.TranspReqType.CarTransport
                && t.RefOrdNo == key
                && t.TranspReqDtlStatus != "R"
                && t.TranspReqDtlStatus != "C");
        if (hasTranspReq)
            throw new CarDomainException("ErridNDMSSales.CarDeliveryOrderDelete_ExistTranspReqNo", $"LXX '{key}' đã có Yêu cầu Vận tải đang hiệu lực, không được xóa.", 409);

        var now = DateTime.Now;
        var carIds = entity.Details.Select(d => d.CarId).ToList();
        // Không reset xe đã thuộc một LXX khác đang hoạt động
        var activeStatuses = new[] { "P", "A", "A1", "A2", "F" };
        var inOtherActive = (await db.CarDeliveryOrderDetails.AsNoTracking()
            .Where(d => carIds.Contains(d.CarId)
                && d.DeliveryOrderNo != key
                && d.DeliveryOrder != null
                && activeStatuses.Contains(d.DeliveryOrder.DeliveryOrderStatus))
            .Select(d => d.CarId)
            .ToListAsync()).ToHashSet();
        var cars = await db.CarCars.Where(c => carIds.Contains(c.CarId) && !inOtherActive.Contains(c.CarId)).ToListAsync();
        foreach (var car in cars)
        {
            car.DeliveryStatus = CarCarConst.Stage.Pending;
            car.FlagAllowChangeVIN = CarVinConst.Flag.Active;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        db.CarDeliveryOrderDetails.RemoveRange(entity.Details);
        db.CarDeliveryOrders.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CarDeliveryOrderSearchFilter filter)
    {
        var data = await SearchAsync(new CarDeliveryOrderSearchFilter
        {
            DeliveryOrderNo = filter.DeliveryOrderNo,
            DealerCode = filter.DealerCode,
            SOCode = filter.SOCode,
            DeliveryOrderStatus = filter.DeliveryOrderStatus,
            CarId = filter.CarId,
            DeliveryVIN = filter.DeliveryVIN,
            CreatedDateFrom = filter.CreatedDateFrom,
            CreatedDateTo = filter.CreatedDateTo,
            PageIndex = 0,
            PageSize = 5000
        });

        using var pkg = new ExcelPackage();
        var wsM = pkg.Workbook.Worksheets.Add("Car_DeliveryOrder");
        string[] hM = ["Số lệnh xuất xe", "Mã đại lý", "Ngày tạo", "Ngày duyệt cấp 2", "Trạng thái"];
        for (int c = 0; c < hM.Length; c++)
        {
            wsM.Cells[1, c + 1].Value = hM[c];
            wsM.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var m in data.Items)
        {
            wsM.Cells[r, 1].Value = m.DeliveryOrderNo;
            wsM.Cells[r, 2].Value = m.DealerCode;
            wsM.Cells[r, 3].Value = m.CreatedDate.ToString("yyyy-MM-dd");
            wsM.Cells[r, 4].Value = m.ApprovedDate2?.ToString("yyyy-MM-dd") ?? "";
            wsM.Cells[r, 5].Value = m.DeliveryOrderStatus;
            r++;
        }
        wsM.Cells.AutoFitColumns();

        var wsD = pkg.Workbook.Worksheets.Add("Car_DeliveryOrderDetail");
        string[] hD = ["Mã model", "Mã màu", "Mã xe", "VIN", "Tên màu", "Số máy", "Mô tả", "Mô tả thực tế", "Số Bảo lãnh NH", "Số đơn hàng", "Ngày xuất kho", "Ngày nhận xe", "Mã kho", "Ghi chú", "Giá thực tế", "Trạng thái nhận xe", "Số LXX", "% TT", "% BL", "Ngày đến hạn trả xe ĐL"];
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
                wsD.Cells[r, 1].Value = d.ModelCode;
                wsD.Cells[r, 2].Value = d.ColorCode;
                wsD.Cells[r, 3].Value = d.CarId;
                wsD.Cells[r, 4].Value = d.DeliveryVIN;
                wsD.Cells[r, 5].Value = d.VIN_Color_VN_Combined;
                wsD.Cells[r, 6].Value = d.CVEngineNo;
                wsD.Cells[r, 7].Value = d.SpecDescription;
                wsD.Cells[r, 8].Value = d.AC_SpecDescription;
                wsD.Cells[r, 9].Value = d.PMGBankGuaranteeNo;
                wsD.Cells[r, 10].Value = d.OSOSOCode;
                wsD.Cells[r, 11].Value = d.DeliveryOutDate?.ToString("yyyy-MM-dd") ?? "";
                wsD.Cells[r, 12].Value = d.DeliveryEndDate?.ToString("yyyy-MM-dd") ?? "";
                wsD.Cells[r, 13].Value = d.StorageCode;
                wsD.Cells[r, 14].Value = d.DeliveryRemark;
                wsD.Cells[r, 15].Value = d.UnitPriceActual;
                wsD.Cells[r, 16].Value = d.ConfirmStatus;
                wsD.Cells[r, 17].Value = d.DeliveryOrderNo;
                wsD.Cells[r, 18].Value = d.PaymentPercent;
                wsD.Cells[r, 19].Value = d.GuaranteePercent;
                wsD.Cells[r, 20].Value = d.OSODCarDueDate?.ToString("yyyy-MM-dd") ?? "";
                r++;
            }
        }
        wsD.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    public async Task<byte[]> ExportForHcareExcelAsync(CarDeliveryOrderSearchFilter filter)
    {
        var data = await SearchAsync(new CarDeliveryOrderSearchFilter
        {
            DeliveryOrderNo = filter.DeliveryOrderNo,
            DealerCode = filter.DealerCode,
            SOCode = filter.SOCode,
            DeliveryOrderStatus = filter.DeliveryOrderStatus,
            CarId = filter.CarId,
            DeliveryVIN = filter.DeliveryVIN,
            CreatedDateFrom = filter.CreatedDateFrom,
            CreatedDateTo = filter.CreatedDateTo,
            PageIndex = 0,
            PageSize = 5000
        });

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_DeliveryOrderDetail");
        string[] hdr = ["Mã model", "Mã spec", "Mã màu", "VIN", "Số máy", "Ngày nhận xe", "Ngân hàng bảo lãnh", "Số đơn hàng", "Ngày duyệt LXX", "Giá nhập", "Ghi chú"];
        for (int c = 0; c < hdr.Length; c++)
        {
            ws.Cells[1, c + 1].Value = hdr[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var m in data.Items)
        {
            foreach (var d in m.Details)
            {
                ws.Cells[r, 1].Value = d.ModelCode;
                ws.Cells[r, 2].Value = d.SpecCode;
                ws.Cells[r, 3].Value = d.ColorCode;
                ws.Cells[r, 4].Value = d.DeliveryVIN;
                ws.Cells[r, 5].Value = d.CVEngineNo;
                ws.Cells[r, 6].Value = d.DeliveryEndDate?.ToString("yyyy-MM-dd") ?? "";
                ws.Cells[r, 7].Value = d.BankCode;
                ws.Cells[r, 8].Value = d.OSOSOCode;
                ws.Cells[r, 9].Value = (d.cdo_ApprovedDate2 ?? m.ApprovedDate2)?.ToString("yyyy-MM-dd") ?? "";
                ws.Cells[r, 10].Value = d.UnitPriceActual;
                ws.Cells[r, 11].Value = d.DeliveryRemark;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    public async Task<byte[]> GeneratePdfAsync(string deliveryOrderNo)
    {
        var key = (deliveryOrderNo ?? "").Trim();
        var entity = await GetByDeliveryOrderNoAsync(key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDeliveryOrderNotFound", $"Không tìm thấy lệnh xuất xe '{key}'.", 404);

        static string FmtDt(DateTime? dt) => dt.HasValue ? dt.Value.ToString("dd/MM/yyyy HH:mm") : "—";
        static string FmtD(DateTime? dt) => dt.HasValue ? dt.Value.ToString("dd/MM/yyyy") : "—";

        var details = entity.Details ?? [];
        var totalValue = details.Sum(x => x.UnitPriceActual);
        var storages = string.Join(", ", details.Select(x => x.StorageCode).Where(s => !string.IsNullOrWhiteSpace(s)).Distinct());
        if (string.IsNullOrWhiteSpace(storages)) storages = "—";
        var confirmedCount = details.Count(x => string.Equals(x.ConfirmStatus, CarDeliveryOrderConst.Status.Finished, StringComparison.OrdinalIgnoreCase));

        var rows = details.Select((d, idx) => (IReadOnlyList<string>)
        [
            (idx + 1).ToString(),
            $"{d.CarId} / {d.DeliveryVIN ?? "—"}",
            $"{d.ModelCode ?? ""} · {d.SpecDescription ?? d.AC_SpecDescription ?? "—"}",
            d.VIN_Color_VN_Combined ?? d.ColorCode ?? "—",
            d.CVEngineNo ?? "—",
            string.IsNullOrWhiteSpace(d.CVLocation) ? (d.StorageCode ?? "—") : $"{d.StorageCode ?? "—"} ({d.CVLocation})",
            string.IsNullOrWhiteSpace(d.PMGBankGuaranteeNo) ? (d.OSOSOCode ?? "—") : $"{d.OSOSOCode ?? "—"} / {d.BankCode ?? ""} {d.PMGBankGuaranteeNo}".Trim(),
            $"{d.UnitPriceActual:N0} đ",
            $"{d.PaymentPercent:0.##}% / {d.GuaranteePercent:0.##}%",
            $"{FmtD(d.DeliveryOutDate)} → {FmtD(d.DeliveryExpectedDate)}",
            $"{CarDeliveryOrderConst.Status.Get(d.ConfirmStatus)}{(string.IsNullOrWhiteSpace(d.ConfirmBy) ? "" : $" ({d.ConfirmBy})")}"
        ]).ToList();

        var docReq = new VinaPdfDocumentRequest
        {
            Title = $"LỆNH XUẤT XE (LXX) — {entity.DeliveryOrderNo}",
            Subtitle = $"Đại lý nhận xe: {entity.DealerCode} — {entity.md_DealerName ?? entity.DealerCode}  •  Trạng thái: {CarDeliveryOrderConst.Status.Get(entity.DeliveryOrderStatus)}",
            SystemName = "VinaCore DMS Pro · Điều vận & Xuất kho",
            DocumentCode = entity.DeliveryOrderNo,
            Landscape = true,
            MetaLines =
            [
                $"Đại lý nhận xe: {entity.DealerCode} · {entity.md_DealerName ?? "—"}  |  ĐT: {entity.md_DealerPhoneNo ?? "—"}  |  Fax: {entity.md_DealerFaxNo ?? "—"}  |  Địa chỉ giao: {entity.DeliveryAddress ?? "—"}",
                $"Đơn vị vận chuyển: {entity.TransportCompanyName ?? "—"}  |  ĐT ĐVVC: {entity.TransportCompanyPhoneNo ?? "—"}  |  Fax ĐVVC: {entity.TransportCompanyFaxNo ?? "—"}  |  Kho xuất: {storages}",
                $"Nhật ký phê duyệt — Lập lệnh: {entity.CreatedBy ?? "—"} ({FmtDt(entity.CreatedDate)})  |  Duyệt C1: {entity.ApprovedBy1 ?? "Chưa duyệt"} ({FmtDt(entity.ApprovedDate1)})  |  Duyệt C2: {entity.ApprovedBy2 ?? "Chưa duyệt"} ({FmtDt(entity.ApprovedDate2)})  |  Cập nhật: {entity.LogLUBy ?? "—"} ({FmtDt(entity.LogLUDateTime)})"
            ],
            Kpis =
            [
                new VinaPdfKpi("Số lượng xe xuất", $"{details.Count} xe"),
                new VinaPdfKpi("Tổng giá trị xe", $"{totalValue:N0} đ"),
                new VinaPdfKpi("Kho xuất chính", storages),
                new VinaPdfKpi("Tiến độ bàn giao", $"{confirmedCount} / {details.Count} xe đã XN")
            ],
            Columns =
            [
                new VinaPdfColumn("STT", 0.35),
                new VinaPdfColumn("Mã xe / Số khung VIN", 1.75),
                new VinaPdfColumn("Dòng xe & Đặc tả", 1.55),
                new VinaPdfColumn("Màu sắc", 0.85),
                new VinaPdfColumn("Số máy", 0.9),
                new VinaPdfColumn("Kho & Vị trí bãi", 1.05),
                new VinaPdfColumn("Số SO / Bảo lãnh NH", 1.3),
                new VinaPdfColumn("Giá xe (VNĐ)", 1.0, AlignRight: true),
                new VinaPdfColumn("% TT / BL", 0.75, AlignRight: true),
                new VinaPdfColumn("Ngày xuất → DK", 1.15),
                new VinaPdfColumn("Xác nhận giao", 1.1)
            ],
            Rows = rows,
            SignOff = new VinaPdfSignOff(
                LeftRole: "NGƯỜI LẬP LỆNH",
                LeftName: entity.CreatedBy ?? "Nhân viên điều phối",
                RightRole: "GIÁM ĐỐC DUYỆT C2",
                RightName: entity.ApprovedBy2 ?? "(Chưa duyệt cấp 2)",
                DateLabel: $"Ngày {DateTime.Now:dd} tháng {DateTime.Now:MM} năm {DateTime.Now:yyyy}",
                CenterRole: "TRƯỞNG PHÒNG DUYỆT C1",
                CenterName: entity.ApprovedBy1 ?? "(Chưa duyệt cấp 1)"),
            FooterNote = $"VinaCore DMS Pro • Lệnh xuất xe {entity.DeliveryOrderNo} • Xuất lúc {DateTime.Now:dd/MM/yyyy HH:mm}"
        };

        return VinaPdfWriter.Generate(docReq);
    }
}
