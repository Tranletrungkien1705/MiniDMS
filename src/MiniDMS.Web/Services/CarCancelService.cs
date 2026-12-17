using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm CarCancel (trên Car_Car) — port 1:1 CarCancelController.Search.</summary>
public class CarCancelSearchFilter
{
    public string? CarId { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SOCode { get; set; }
    public string? CarCancelType { get; set; }
    public string? FlagEarlyCancel { get; set; }
    /// <summary>Mặc định '0' (xe đã hủy theo SalesService.CarCancelSelectItems L19848), truyền '1' hoặc 'ALL' để xem xe hoạt động.</summary>
    public string? FlagActive { get; set; } = CarVinConst.Flag.Inactive;
    public DateTime? CarCancelDateFrom { get; set; }
    public DateTime? CarCancelDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarCancelCreateReq
{
    public string CarId { get; set; } = "";
    public string CarCancelType { get; set; } = CarCarConst.CancelType.CN;
    public string? CarCancelRemark { get; set; }
}

public class CarCancelUpdateFlagReq
{
    public string? CarCancelRemark { get; set; }
    public string FlagMapVIN { get; set; } = CarVinConst.Flag.Active;
    public string FlagEarlyCancel { get; set; } = CarVinConst.Flag.Inactive;
    public string FlagCarDeliveryOrder { get; set; } = CarVinConst.Flag.Inactive;
    public string FlagTestCar { get; set; } = CarVinConst.Flag.Inactive;
}

public interface ICarCancelService
{
    Task<PagedResult<CarCar>> SearchAsync(CarCancelSearchFilter filter);
    Task<CarCar?> GetByCarIdAsync(string carId);
    Task<CarCar> CancelHQAsync(CarCancelCreateReq req, string user);
    Task<CarCar> UpdateFlagHQAsync(string carId, CarCancelUpdateFlagReq req, string user);
    Task<List<CarCar>> ActiveBatchHQAsync(List<string> carIds, string user);
    Task<List<CarCar>> CancelBatchHQAsync(List<CarCancelCreateReq> items, string user);
    Task<byte[]> ExportExcelAsync(CarCancelSearchFilter filter);
}

public class CarCancelService(AppDbContext db) : ICarCancelService
{
    static CarCancelService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CarCar>> SearchAsync(CarCancelSearchFilter f)
    {
        var q = db.CarCars.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.FlagActive) && !f.FlagActive.Equals("ALL", StringComparison.OrdinalIgnoreCase))
        {
            var fa = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var k = f.CarId.Trim();
            q = q.Where(x => x.CarId == k);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var models = f.ModelCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (models.Length > 0) q = q.Where(x => models.Contains(x.ModelCode));
        }
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var k = f.SOCode.Trim();
            q = q.Where(x => x.SOCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CarCancelType))
        {
            var k = f.CarCancelType.Trim();
            q = q.Where(x => x.CarCancelType == k);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagEarlyCancel))
        {
            var k = f.FlagEarlyCancel.Trim();
            q = q.Where(x => x.FlagEarlyCancel == k);
        }
        if (f.CarCancelDateFrom.HasValue)
            q = q.Where(x => x.CarCancelDate >= f.CarCancelDateFrom.Value.Date);
        if (f.CarCancelDateTo.HasValue)
            q = q.Where(x => x.CarCancelDate <= f.CarCancelDateTo.Value.Date);

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CarCancelDate ?? x.LogLUDateTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CarCar>(items, total, idx, size);
    }

    public Task<CarCar?> GetByCarIdAsync(string carId)
    {
        var key = (carId ?? "").Trim();
        return db.CarCars.FirstOrDefaultAsync(x => x.CarId == key);
    }

    public async Task<CarCar> CancelHQAsync(CarCancelCreateReq req, string user)
    {
        var carId = (req.CarId ?? "").Trim();
        if (string.IsNullOrWhiteSpace(carId))
            throw new CarDomainException("ErridNDMSSales.CarCancel_Create_CarIdNullOrEmpty", "Mã xe (CarId) không được trống.");

        var cancelType = (req.CarCancelType ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(cancelType))
            throw new CarDomainException("ErridNDMSSales.CarCancel_Create_CarCancelTypeNullOrEmpty", "Loại hủy xe không được trống.");
        if (cancelType == CarCarConst.CancelType.NONE)
            throw new CarDomainException("ErridNDMSSales.Car_Car_Cancel_InvalidCarCancelType", "Loại hủy xe không được là NONE.");

        var car = await db.CarCars.FirstOrDefaultAsync(x => x.CarId == carId)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe '{carId}'.", 404);

        await ValidateCancelGuardsAsync(car);

        var now = DateTime.UtcNow;
        car.FlagActive = CarVinConst.Flag.Inactive;
        car.CarCancelType = cancelType;
        car.CarCancelRemark = req.CarCancelRemark?.Trim();
        car.CarCancelDate = DateTime.Today;
        car.CarCancelBy = user;
        car.LogLUDateTime = now;
        car.LogLUBy = user;
        await db.SaveChangesAsync();
        return car;
    }

    public async Task<CarCar> UpdateFlagHQAsync(string carId, CarCancelUpdateFlagReq req, string user)
    {
        if (req.FlagMapVIN is not (CarVinConst.Flag.Active or CarVinConst.Flag.Inactive))
            throw new CarDomainException("ErridNDMSSales.Car_Car_UpdateFlag_InvalidFlagMapVIN", "FlagMapVIN phải là '0' hoặc '1'.");
        if (req.FlagEarlyCancel is not (CarVinConst.Flag.Active or CarVinConst.Flag.Inactive))
            throw new CarDomainException("ErridNDMSSales.Car_Car_UpdateFlag_InvalidFlagEarlyCancel", "FlagEarlyCancel phải là '0' hoặc '1'.");
        if (req.FlagCarDeliveryOrder is not (CarVinConst.Flag.Active or CarVinConst.Flag.Inactive))
            throw new CarDomainException("ErridNDMSSales.Car_Car_UpdateFlag_InvalidFlagCarDeliveryOrder", "FlagCarDeliveryOrder phải là '0' hoặc '1'.");
        if (req.FlagTestCar is not (CarVinConst.Flag.Active or CarVinConst.Flag.Inactive))
            throw new CarDomainException("ErridNDMSSales.Car_Car_UpdateFlag_InvalidFlagTestCar", "FlagTestCar phải là '0' hoặc '1'.");

        var car = await db.CarCars.FirstOrDefaultAsync(x => x.CarId == carId.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe '{carId}'.", 404);

        if (!string.IsNullOrWhiteSpace(car.VIN) && (req.FlagMapVIN != CarVinConst.Flag.Active || req.FlagEarlyCancel != CarVinConst.Flag.Inactive))
            throw new CarDomainException("ErridNDMSSales.Car_Car_UpdateFlag_CarIdMappedVIN_InvalidFlagMapVINorFlagEarlyCancel", $"Xe '{car.CarId}' đã map VIN '{car.VIN}', bắt buộc FlagMapVIN=1 và FlagEarlyCancel=0.");

        if (!string.IsNullOrWhiteSpace(req.CarCancelRemark) && car.FlagActive == CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.CarCancel_Update_FlagActiveNotMatch", "Chỉ được cập nhật ghi chú hủy xe khi xe đang ở trạng thái đã hủy (FlagActive=0).");

        if (req.CarCancelRemark != null) car.CarCancelRemark = req.CarCancelRemark.Trim();
        car.FlagMapVIN = req.FlagMapVIN;
        car.FlagEarlyCancel = req.FlagEarlyCancel;
        car.FlagCarDeliveryOrder = req.FlagCarDeliveryOrder;
        car.FlagTestCar = req.FlagTestCar;
        car.LogLUDateTime = DateTime.UtcNow;
        car.LogLUBy = user;
        await db.SaveChangesAsync();
        return car;
    }

    public async Task<List<CarCar>> ActiveBatchHQAsync(List<string> carIds, string user)
    {
        if (carIds == null || carIds.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_Car_UpdSpecial_PhucHoi_Input_CarTblNotFound", "Danh sách CarId phục hồi không được trống.");

        var now = DateTime.UtcNow;
        var result = new List<CarCar>();
        foreach (var rawId in carIds)
        {
            var id = (rawId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(id))
                throw new CarDomainException("ErridNDMSSales.Car_Car_CarCarReActive_CarIdNullOrEmpty", "CarId không được trống.");

            var car = await db.CarCars.FirstOrDefaultAsync(x => x.CarId == id)
                ?? throw new CarDomainException("ErridNDMSSales.Car_Car_UpdSpecial_PhucHoi_Input_CarTblInvalid", $"Không tìm thấy xe '{id}'.", 404);

            if (car.FlagActive != CarVinConst.Flag.Inactive)
                throw new CarDomainException("ErridNDMSSales.Car_Car_UpdSpecial_PhucHoi_NotAllowUpdate", $"Xe '{id}' không ở trạng thái đã hủy để phục hồi.");

            car.FlagActive = CarVinConst.Flag.Active;
            car.CarCancelType = CarCarConst.CancelType.NONE;
            car.CarCancelRemark = "";
            car.CarCancelDate = null;
            car.CarCancelBy = null;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
            result.Add(car);
        }
        await db.SaveChangesAsync();
        return result;
    }

    public async Task<List<CarCar>> CancelBatchHQAsync(List<CarCancelCreateReq> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_Car_UpdSpecial_HuyXe_Input_CarTblNotFound", "Danh sách CarId hủy xe không được trống.");

        var now = DateTime.UtcNow;
        var result = new List<CarCar>();
        foreach (var item in items)
        {
            var id = (item.CarId ?? "").Trim();
            var car = await db.CarCars.FirstOrDefaultAsync(x => x.CarId == id)
                ?? throw new CarDomainException("ErridNDMSSales.Car_Car_UpdSpecial_HuyXe_Input_CarTblInvalid", $"Không tìm thấy xe '{id}'.", 404);

            if (car.FlagActive != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.Car_Car_UpdSpecial_HuyXe_NotAllowUpdate", $"Xe '{id}' đã hủy trước đó.");

            await ValidateCancelGuardsAsync(car);
            car.FlagActive = CarVinConst.Flag.Inactive;
            car.CarCancelType = string.IsNullOrWhiteSpace(item.CarCancelType) ? CarCarConst.CancelType.NONE : item.CarCancelType.Trim().ToUpperInvariant();
            car.CarCancelRemark = item.CarCancelRemark?.Trim() ?? "Huy Xe";
            car.CarCancelDate = DateTime.Today;
            car.CarCancelBy = user;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
            result.Add(car);
        }
        await db.SaveChangesAsync();
        return result;
    }

    private async Task ValidateCancelGuardsAsync(CarCar car)
    {
        if (car.FlagActive != CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive", $"Xe '{car.CarId}' không ở trạng thái hoạt động.");
        if (car.PaymentStatus != CarCarConst.Stage.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidPaymentStatus", $"Xe '{car.CarId}' có PaymentStatus='{car.PaymentStatus}', không thể hủy.");
        if (car.DeliveryStatus is not (CarCarConst.Stage.Null or CarCarConst.Stage.Pending))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidDeliveryStatus", $"Xe '{car.CarId}' có DeliveryStatus='{car.DeliveryStatus}', không thể hủy.");
        if (!string.IsNullOrWhiteSpace(car.VIN))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFree", $"Xe '{car.CarId}' đã map VIN '{car.VIN}', không thể hủy.");

        var paidAmounts = await (
            from d in db.PmtPaymentDetails.AsNoTracking()
            join p in db.PmtPayments.AsNoTracking() on d.PmtPaymentId equals p.Id
            where d.CarId == car.CarId && (p.PaymentStatus == CarCarConst.Stage.Approved || p.PaymentStatus == CarCarConst.Stage.Finished)
            select d.Amount
        ).ToListAsync();
        var paidTotal = paidAmounts.Sum();
        if (paidTotal != 0m)
            throw new CarDomainException("ErridNDMSSales.Car_Car_Cancel_PaymentMustBeZero", $"Xe '{car.CarId}' đã có thanh toán duyệt/hoàn thành ({paidTotal:N0}), không thể hủy.");

        var hasDeliveryOrder = await db.CarDeliveryOrderDetails.AsNoTracking()
            .AnyAsync(x => x.CarId == car.CarId && (x.ConfirmStatus == "P" || x.ConfirmStatus == "A" || x.ConfirmStatus == "F"));
        if (hasDeliveryOrder)
            throw new CarDomainException("ErridNDMSSales.Car_Car_Cancel_CarDeliveryOrderExisting", $"Xe '{car.CarId}' đã có lệnh xuất xe (LXX), không thể hủy.");
    }

    public async Task<byte[]> ExportExcelAsync(CarCancelSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 200;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("CarCancel");
        string[] headers = ["CarId", "DealerCode", "DlrCtrNo", "SOCode", "ModelCode", "SpecCode", "ColorCode", "VIN", "FlagActive", "FlagEarlyCancel", "CarCancelType", "CarCancelDate", "CarCancelRemark"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.CarId;
            ws.Cells[r, 2].Value = x.DealerCode;
            ws.Cells[r, 3].Value = x.DlrCtrNo;
            ws.Cells[r, 4].Value = x.SOCode;
            ws.Cells[r, 5].Value = x.ModelCode;
            ws.Cells[r, 6].Value = x.SpecCode;
            ws.Cells[r, 7].Value = x.ColorCode;
            ws.Cells[r, 8].Value = x.VIN;
            ws.Cells[r, 9].Value = x.FlagActive;
            ws.Cells[r, 10].Value = x.FlagEarlyCancel;
            ws.Cells[r, 11].Value = x.CarCancelType;
            ws.Cells[r, 12].Value = x.CarCancelDate?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 13].Value = x.CarCancelRemark;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
