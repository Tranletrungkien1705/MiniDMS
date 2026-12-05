using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm xe cập nhật giá — port 1:1 CarUpdPriceController.</summary>
public class CarUpdPriceSearchFilter
{
    public string? CarId { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? SOCode { get; set; }
    public string? PaymentStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarUpdPriceReq
{
    public string CarId { get; set; } = "";
    public decimal? UnitPriceActualNew { get; set; }
    public string CheckTestCar { get; set; } = CarVinConst.Flag.Active;
}

public interface ICarUpdPriceService
{
    Task<PagedResult<CarCar>> SearchAsync(CarUpdPriceSearchFilter filter);
    Task<CarCar> UpdatePriceHQAsync(CarUpdPriceReq req, bool isUserFromSales, string user);
    Task<List<CarCar>> ImportBatchHQAsync(List<CarUpdPriceReq> items, string user);
    Task<byte[]> ExportExcelAsync(CarUpdPriceSearchFilter filter);
    byte[] ExportTemplateExcel();
}

public class CarUpdPriceService(AppDbContext db) : ICarUpdPriceService
{
    static CarUpdPriceService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CarCar>> SearchAsync(CarUpdPriceSearchFilter f)
    {
        var q = db.CarCars.AsNoTracking().Where(x => x.FlagActive == CarVinConst.Flag.Active);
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
            var k = f.ModelCode.Trim();
            q = q.Where(x => x.ModelCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var k = f.SOCode.Trim();
            q = q.Where(x => x.SOCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentStatus))
        {
            var k = f.PaymentStatus.Trim();
            q = q.Where(x => x.PaymentStatus == k);
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.LogLUDateTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).ToListAsync();
        return new PagedResult<CarCar>(items, total, idx, size);
    }

    public async Task<CarCar> UpdatePriceHQAsync(CarUpdPriceReq req, bool isUserFromSales, string user)
    {
        var carId = (req.CarId ?? "").Trim();
        if (string.IsNullOrWhiteSpace(carId))
            throw new CarDomainException("ErridNDMSSales.CarUpdPrice_CreateHQ_CarIdNullOrEmpty", "Mã xe (CarId) không được trống.");

        var checkTestCar = (req.CheckTestCar ?? "").Trim();
        if (checkTestCar != CarVinConst.Flag.Active && checkTestCar != CarVinConst.Flag.Inactive)
            throw new CarDomainException("ErridNDMSSales.CarUpdPrice_Create_InvalidCheckTestCar", "CheckTestCar phải là '0' hoặc '1'.");

        if (!req.UnitPriceActualNew.HasValue)
            throw new CarDomainException("ErridNDMSSales.CarUpdPrice_CreateHQ_UnitPriceActualNewNullOrEmpty", "Giá mới (UnitPriceActualNew) không được trống.");
        if (req.UnitPriceActualNew.Value <= 0m)
            throw new CarDomainException("ErridNDMSSales.CarUpdPrice_CreateHQ_InvalidUnitPriceActualNew", "Giá mới (UnitPriceActualNew) phải lớn hơn 0.");

        var car = await db.CarCars.FirstOrDefaultAsync(x => x.CarId == carId && x.FlagActive == CarVinConst.Flag.Active)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe đang hoạt động '{carId}'.", 404);

        if (checkTestCar == CarVinConst.Flag.Active && car.FlagTestCar == CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_FlagTestCarIsActive", $"Xe '{carId}' là xe lái thử (FlagTestCar='1'), không được cập nhật giá.");

        if (car.PaymentStatus != CarCarConst.Stage.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_PaymentStatusNotMatched", $"Xe '{carId}' có PaymentStatus='{car.PaymentStatus}' != 'P', không được cập nhật giá.");

        if (isUserFromSales)
        {
            // Guard phòng Sales: không có bảo lãnh hiệu lực, thanh toán > 0, hợp đồng ĐL hoặc LXX hiệu lực
            var hasGrt = await db.PmtGuaranteeDetails.AsNoTracking()
                .AnyAsync(d => d.CarId == carId && d.GuaranteeDetailStatus != "R" && d.GuaranteeDetailStatus != "C");
            if (hasGrt)
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_ExistGrtDetail", $"Xe '{carId}' đã có bảo lãnh hiệu lực.");

            var pmtAmounts = await (
                from d in db.PmtPaymentDetails.AsNoTracking()
                join p in db.PmtPayments.AsNoTracking() on d.PmtPaymentId equals p.Id
                where d.CarId == carId && p.PaymentStatus != "C"
                select d.Amount
            ).ToListAsync();
            if (pmtAmounts.Sum() > 0m)
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_ExistPmtDetail", $"Xe '{carId}' đã phát sinh thanh toán > 0.");

            var hasCtr = await db.CtDealerContractDetails.AsNoTracking()
                .AnyAsync(d => d.CarId == carId && d.DlrCtrStatusDtl != "C");
            if (hasCtr)
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_ExistCT_DealerContractDetail", $"Xe '{carId}' đã thuộc hợp đồng đại lý hiệu lực.");

            var hasCdod = await db.CarDeliveryOrderDetails.AsNoTracking()
                .AnyAsync(d => d.CarId == carId && d.ConfirmStatus != "C");
            if (hasCdod)
                throw new CarDomainException("ErridNDMSSales.Car_Car_Update01_ExistCDOD", $"Xe '{carId}' đã có lệnh xuất xe (CDOD).");
        }

        car.UnitPriceActual = req.UnitPriceActualNew.Value;
        car.LogLUDateTime = DateTime.UtcNow;
        car.LogLUBy = user;
        await db.SaveChangesAsync();
        return car;
    }

    public async Task<List<CarCar>> ImportBatchHQAsync(List<CarUpdPriceReq> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarUpdPriceImportHQ_InvalidExcelFileEmpty", "Danh sách cập nhật giá trống.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            var id = (item.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(id))
                throw new CarDomainException("ErridNDMSSales.CarUpdPriceImportHQ_InvalidCarId", "CarId không được trống.");
            if (!seen.Add(id))
                throw new CarDomainException("ErridNDMSSales.CarUpdPriceImportHQ_InvalidCarIdDuplicate", $"Trùng CarId '{id}' trong danh sách.");
            if (!item.UnitPriceActualNew.HasValue || item.UnitPriceActualNew.Value <= 0m)
                throw new CarDomainException("ErridNDMSSales.CarUpdPriceImportHQ_InvalidUnitPriceActualNew", $"UnitPriceActualNew cho '{id}' không hợp lệ.");
        }

        var updated = new List<CarCar>();
        foreach (var item in items)
            updated.Add(await UpdatePriceHQAsync(item, false, user));
        return updated;
    }

    public async Task<byte[]> ExportExcelAsync(CarUpdPriceSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_CarForUpdPrice");
        string[] h = ["CarId", "DealerCode", "ModelCode", "SpecCode", "VIN", "PaymentStatus", "UnitPriceInit", "UnitPriceActual"];
        for (int c = 0; c < h.Length; c++) ws.Cells[1, c + 1].Value = h[c];
        int r = 2;
        foreach (var c in res.Items)
        {
            ws.Cells[r, 1].Value = c.CarId;
            ws.Cells[r, 2].Value = c.DealerCode;
            ws.Cells[r, 3].Value = c.ModelCode;
            ws.Cells[r, 4].Value = c.SpecCode;
            ws.Cells[r, 5].Value = c.VIN;
            ws.Cells[r, 6].Value = c.PaymentStatus;
            ws.Cells[r, 7].Value = c.UnitPriceInit;
            ws.Cells[r, 8].Value = c.UnitPriceActual;
            r++;
        }
        return pkg.GetAsByteArray();
    }

    public byte[] ExportTemplateExcel()
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_CarUpdPrice");
        ws.Cells[1, 1].Value = "CarId";
        ws.Cells[1, 2].Value = "UnitPriceActualNew";
        return pkg.GetAsByteArray();
    }
}
