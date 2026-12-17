using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Car_TestCar — port 1:1 CarTestCarController.Search.</summary>
public class CarTestCarSearchFilter
{
    public string? TestCarCode { get; set; }
    public string? DealerCode { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? ApprovedDateFrom { get; set; }
    public DateTime? ApprovedDateTo { get; set; }
    public string? TestCarStatus { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? TestCarStatusDtl { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarTestCarCreateReq
{
    public string? TestCarCode { get; set; }
    public string DealerCode { get; set; } = "";
    public string? MD_DealerName { get; set; }
    public string? Remark { get; set; }
    public List<CarTestCarDtlInput> Details { get; set; } = [];
}

public class CarTestCarUpdateReq
{
    public string? DealerCode { get; set; }
    public string? MD_DealerName { get; set; }
    public string? Remark { get; set; }
    public List<CarTestCarDtlInput>? Details { get; set; }
}

public class CarTestCarDtlInput
{
    public string CarId { get; set; } = "";
    public DateTime EffDateStart { get; set; } = DateTime.Today;
    public DateTime EffDateEnd { get; set; } = DateTime.Today.AddDays(90);
}

public interface ICarTestCarService
{
    Task<PagedResult<CarTestCar>> SearchAsync(CarTestCarSearchFilter filter);
    Task<CarTestCar?> GetByIdAsync(int id);
    Task<CarTestCar?> GetByCodeAsync(string testCarCode);
    Task<string> GetSeqAsync();
    Task<CarTestCar> CreateDLAsync(CarTestCarCreateReq req, string user);
    Task<CarTestCar> UpdateDLAsync(string testCarCode, CarTestCarUpdateReq req, string user);
    Task DeleteDLAsync(string testCarCode, string user);
    Task<CarTestCar> ApproveAHQAsync(string testCarCode, string user);
    Task<CarTestCar> ApproveFHQAsync(string testCarCode, string user);
    Task<CarTestCar> RejectHQAsync(string testCarCode, string user);
    Task<CarTestCar> RejectDtlHQAsync(string testCarCode, List<string> carIds, string user);
    Task<CarTestCar> CancelDtlHQAsync(string testCarCode, List<string> carIds, string user);
    Task<byte[]> ExportExcelAsync(CarTestCarSearchFilter filter);
}

public class CarTestCarService(AppDbContext db) : ICarTestCarService
{
    static CarTestCarService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CarTestCar>> SearchAsync(CarTestCarSearchFilter f)
    {
        var q = db.CarTestCars.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.TestCarCode))
        {
            var pat = $"%{f.TestCarCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TestCarCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == k);
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.ApprovedDateFrom.HasValue)
            q = q.Where(x => x.ApprovedDate >= f.ApprovedDateFrom.Value.Date);
        if (f.ApprovedDateTo.HasValue)
            q = q.Where(x => x.ApprovedDate <= f.ApprovedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.TestCarStatus))
        {
            var k = f.TestCarStatus.Trim();
            q = q.Where(x => x.TestCarStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.TestCarStatusDtl))
        {
            var k = f.TestCarStatusDtl.Trim();
            q = q.Where(x => x.Details.Any(d => d.TestCarStatusDtl == k));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vin = f.VIN.Trim();
            var carIdsByVin = await db.CarCars.AsNoTracking().Where(c => c.VIN == vin).Select(c => c.CarId).ToListAsync();
            q = q.Where(x => x.Details.Any(d => carIdsByVin.Contains(d.CarId)));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CarTestCar>(items, total, idx, size);
    }

    public Task<CarTestCar?> GetByIdAsync(int id)
        => db.CarTestCars.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<CarTestCar?> GetByCodeAsync(string testCarCode)
    {
        var k = (testCarCode ?? "").Trim();
        return db.CarTestCars.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.TestCarCode == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}TC";
        var existing = await db.CarTestCars.AsNoTracking()
            .Where(x => x.TestCarCode.StartsWith(prefix))
            .Select(x => x.TestCarCode).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<CarTestCar> CreateDLAsync(CarTestCarCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.CarTestCarCreateDL_DealerCodeNullOrEmpty", "Mã đại lý (DealerCode) không được trống.");

        var code = string.IsNullOrWhiteSpace(req.TestCarCode) ? await GetSeqAsync() : req.TestCarCode.Trim();
        if (await db.CarTestCars.AnyAsync(x => x.TestCarCode == code))
            throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_TestCarExist", $"Số đề nghị xe lái thử '{code}' đã tồn tại.");

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_TestCar_Save_Input_DtlTblNotFound", "Danh sách xe chi tiết không được trống.");

        var now = DateTime.UtcNow;
        var master = new CarTestCar
        {
            TestCarCode = code,
            DealerCode = dealerCode,
            MD_DealerName = req.MD_DealerName?.Trim(),
            CreatedDate = now,
            CreatedBy = user,
            TestCarStatus = CarTestCarConst.Status.Pending,
            Remark = req.Remark?.Trim(),
            LogLUDateTime = now,
            LogLUBy = user
        };

        await ValidateAndBuildDetailsAsync(master, req.Details, now, user);
        db.CarTestCars.Add(master);
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<CarTestCar> UpdateDLAsync(string testCarCode, CarTestCarUpdateReq req, string user)
    {
        var code = (testCarCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.CarTestCarUpdateDL_TestCarCodeNullOrEmpty", "Số đề nghị (TestCarCode) không được trống.");

        var master = await db.CarTestCars.Include(x => x.Details).FirstOrDefaultAsync(x => x.TestCarCode == code)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_TestCarNotFound", $"Không tìm thấy đề nghị xe lái thử '{code}'.", 404);

        if (master.TestCarStatus != CarTestCarConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TestCar_Save_InvalidTestCarStatus", $"Đề nghị '{code}' phải ở trạng thái P mới được cập nhật.");

        var now = DateTime.UtcNow;
        // Partial PUT anti-wipe
        if (req.DealerCode != null) master.DealerCode = req.DealerCode.Trim();
        if (req.MD_DealerName != null) master.MD_DealerName = req.MD_DealerName.Trim();
        if (req.Remark != null) master.Remark = req.Remark.Trim();
        master.LUDateTime = now;
        master.LUBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;

        if (req.Details != null)
        {
            if (req.Details.Count == 0)
                throw new CarDomainException("ErridNDMSSales.Car_TestCar_Save_Input_DtlTblInvalid", "Danh sách chi tiết không được rỗng.");
            db.CarTestCarDtls.RemoveRange(master.Details);
            master.Details.Clear();
            await ValidateAndBuildDetailsAsync(master, req.Details, now, user);
        }

        await db.SaveChangesAsync();
        return master;
    }

    private async Task ValidateAndBuildDetailsAsync(CarTestCar master, List<CarTestCarDtlInput> inputs, DateTime now, string user)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in inputs)
        {
            var carId = (d.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId) || !seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Car_TestCar_Save_Input_DtlTblInvalid", $"Mã xe '{carId}' trống hoặc bị trùng trong đề nghị.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.CarId == carId && x.FlagActive == CarVinConst.Flag.Active)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe đang hoạt động '{carId}'.", 404);

            if (car.FlagTestCar == CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.Car_TestCar_Save_Input_InvalidCar", $"Xe '{carId}' đang là xe lái thử (FlagTestCar='1').");

            if (d.EffDateEnd.Date < d.EffDateStart.Date)
                throw new CarDomainException("ErridNDMSSales.Car_TestCar_Save_Input_InvalidEffDateEndAfterEffDateStart", $"Xe '{carId}' có EffDateEnd nhỏ hơn EffDateStart.");

            var dupActive = await db.CarTestCarDtls.AsNoTracking()
                .AnyAsync(x => x.CarId == carId && x.TestCarCode != master.TestCarCode && (x.TestCarStatusDtl == "P" || x.TestCarStatusDtl == "A" || x.TestCarStatusDtl == "F"));
            if (dupActive)
                throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckCarId_InvalidCarId", $"Xe '{carId}' đang thuộc một đề nghị xe lái thử khác (P/A/F).");

            master.Details.Add(new CarTestCarDtl
            {
                TestCarCode = master.TestCarCode,
                CarId = carId,
                EffDateStart = d.EffDateStart.Date,
                EffDateEnd = d.EffDateEnd.Date,
                TestCarStatusDtl = CarTestCarConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
    }

    public async Task DeleteDLAsync(string testCarCode, string user)
    {
        var code = (testCarCode ?? "").Trim();
        var master = await db.CarTestCars.Include(x => x.Details).FirstOrDefaultAsync(x => x.TestCarCode == code)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_TestCarNotFound", $"Không tìm thấy đề nghị '{code}'.", 404);

        if (master.TestCarStatus != CarTestCarConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_StatusNotMatched", $"Chỉ được xóa đề nghị '{code}' khi đang ở trạng thái P.");

        db.CarTestCars.Remove(master);
        await db.SaveChangesAsync();
    }

    public async Task<CarTestCar> ApproveAHQAsync(string testCarCode, string user)
    {
        var code = (testCarCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.CarTestCarApproveAHQ_TestCarCodeNullOrEmpty", "TestCarCode không được trống.");

        var master = await db.CarTestCars.Include(x => x.Details).FirstOrDefaultAsync(x => x.TestCarCode == code)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_TestCarNotFound", $"Không tìm thấy đề nghị '{code}'.", 404);

        if (master.TestCarStatus != CarTestCarConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_StatusNotMatched", $"Đề nghị '{code}' phải ở trạng thái P mới được duyệt A.");

        var now = DateTime.UtcNow;
        master.TestCarStatus = CarTestCarConst.Status.Approved;
        master.ApprovedDate = now;
        master.ApprovedBy = user;
        master.LUDateTime = now;
        master.LUBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.TestCarStatusDtl = CarTestCarConst.Status.Approved;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<CarTestCar> ApproveFHQAsync(string testCarCode, string user)
    {
        var code = (testCarCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.CarTestCarApproveFHQ_TestCarCodeNullOrEmpty", "TestCarCode không được trống.");

        var master = await db.CarTestCars.Include(x => x.Details).FirstOrDefaultAsync(x => x.TestCarCode == code)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_TestCarNotFound", $"Không tìm thấy đề nghị '{code}'.", 404);

        if (master.TestCarStatus != CarTestCarConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_StatusNotMatched", $"Đề nghị '{code}' phải ở trạng thái A mới được hoàn thành F.");

        var now = DateTime.UtcNow;
        master.TestCarStatus = CarTestCarConst.Status.Finished;
        master.FinishedDate = now;
        master.FinishedBy = user;
        master.LUDateTime = now;
        master.LUBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;

        foreach (var d in master.Details.Where(x => x.TestCarStatusDtl != CarTestCarConst.Status.Reject))
        {
            d.TestCarStatusDtl = CarTestCarConst.Status.Finished;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
            var car = await db.CarCars.FirstOrDefaultAsync(c => c.CarId == d.CarId);
            if (car != null)
            {
                car.FlagTestCar = CarVinConst.Flag.Active;
                car.LogLUDateTime = now;
                car.LogLUBy = user;
            }
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<CarTestCar> RejectHQAsync(string testCarCode, string user)
    {
        var code = (testCarCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.CarTestCarRejectHQ_TestCarCodeNullOrEmpty", "TestCarCode không được trống.");

        var master = await db.CarTestCars.Include(x => x.Details).FirstOrDefaultAsync(x => x.TestCarCode == code)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_TestCarNotFound", $"Không tìm thấy đề nghị '{code}'.", 404);

        if (master.TestCarStatus != CarTestCarConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_StatusNotMatched", $"Đề nghị '{code}' phải ở trạng thái P mới được từ chối.");

        var now = DateTime.UtcNow;
        master.TestCarStatus = CarTestCarConst.Status.Reject;
        master.LUDateTime = now;
        master.LUBy = user;
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        foreach (var d in master.Details)
        {
            d.TestCarStatusDtl = CarTestCarConst.Status.Reject;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<CarTestCar> RejectDtlHQAsync(string testCarCode, List<string> carIds, string user)
    {
        var code = (testCarCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.CarTestCarRejectDtlHQ_TestCarCodeNullOrEmpty", "TestCarCode không được trống.");
        if (carIds == null || carIds.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarTestCarRejectDtlHQ_DetailListNullOrEmpty", "Danh sách CarId từ chối không được trống.");

        var master = await db.CarTestCars.Include(x => x.Details).FirstOrDefaultAsync(x => x.TestCarCode == code)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_TestCarNotFound", $"Không tìm thấy đề nghị '{code}'.", 404);

        var now = DateTime.UtcNow;
        foreach (var raw in carIds)
        {
            var carId = (raw ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId))
                throw new CarDomainException("ErridNDMSSales.CarTestCarRejectDtlHQ_CarIdNullOrEmpty", "CarId không được trống.");
            var dtl = master.Details.FirstOrDefault(x => x.CarId == carId)
                ?? throw new CarDomainException("ErridNDMSSales.Car_TestCarDtl_CheckDB_TestCarNotFound", $"Không tìm thấy chi tiết '{carId}'.", 404);
            if (dtl.TestCarStatusDtl != CarTestCarConst.Status.Approved)
                throw new CarDomainException("ErridNDMSSales.Car_TestCarDtl_CheckDB_StatusNotMatched", $"Chi tiết '{carId}' phải ở trạng thái A mới được từ chối chi tiết.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
            if (car?.FlagTestCar == CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.Car_TestCarDtl_Reject_Input_InvalidCar", $"Xe '{carId}' đã bật FlagTestCar='1'.");

            dtl.TestCarStatusDtl = CarTestCarConst.Status.Reject;
            dtl.LogLUDateTime = now;
            dtl.LogLUBy = user;
        }
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<CarTestCar> CancelDtlHQAsync(string testCarCode, List<string> carIds, string user)
    {
        var code = (testCarCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.CarTestCarCancelDtlHQ_TestCarCodeNullOrEmpty", "TestCarCode không được trống.");
        if (carIds == null || carIds.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarTestCarCancelDtlHQ_DetailListNullOrEmpty", "Danh sách CarId hủy không được trống.");

        var master = await db.CarTestCars.Include(x => x.Details).FirstOrDefaultAsync(x => x.TestCarCode == code)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TestCar_CheckDB_TestCarNotFound", $"Không tìm thấy đề nghị '{code}'.", 404);

        var now = DateTime.UtcNow;
        foreach (var raw in carIds)
        {
            var carId = (raw ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId))
                throw new CarDomainException("ErridNDMSSales.CarTestCarCancelDtlHQ_CarIdNullOrEmpty", "CarId không được trống.");
            var dtl = master.Details.FirstOrDefault(x => x.CarId == carId)
                ?? throw new CarDomainException("ErridNDMSSales.Car_TestCarDtl_CheckDB_TestCarNotFound", $"Không tìm thấy chi tiết '{carId}'.", 404);
            if (dtl.TestCarStatusDtl != CarTestCarConst.Status.Finished)
                throw new CarDomainException("ErridNDMSSales.Car_TestCarDtl_CheckDB_StatusNotMatched", $"Chi tiết '{carId}' phải ở trạng thái F mới được hủy xe lái thử.");

            var car = await db.CarCars.FirstOrDefaultAsync(c => c.CarId == carId);
            if (car == null || car.FlagTestCar != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.Car_TestCarDtl_Cancel_Input_InvalidCar", $"Xe '{carId}' không ở trạng thái FlagTestCar='1'.");

            dtl.TestCarStatusDtl = CarTestCarConst.Status.Cancel;
            dtl.LogLUDateTime = now;
            dtl.LogLUBy = user;
            car.FlagTestCar = CarVinConst.Flag.Inactive;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }
        master.LogLUDateTime = now;
        master.LogLUBy = user;
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<byte[]> ExportExcelAsync(CarTestCarSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws1 = pkg.Workbook.Worksheets.Add("Car_TestCar");
        string[] h1 = ["TestCarCode", "DealerCode", "MD_DealerName", "CreatedDate", "ApprovedDate", "TestCarStatus"];
        for (int c = 0; c < h1.Length; c++) ws1.Cells[1, c + 1].Value = h1[c];
        var ws2 = pkg.Workbook.Worksheets.Add("Car_TestCarDtl");
        string[] h2 = ["TestCarCode", "CarId", "EffDateStart", "EffDateEnd", "TestCarStatusDtl"];
        for (int c = 0; c < h2.Length; c++) ws2.Cells[1, c + 1].Value = h2[c];
        int r1 = 2, r2 = 2;
        foreach (var m in res.Items)
        {
            ws1.Cells[r1, 1].Value = m.TestCarCode;
            ws1.Cells[r1, 2].Value = m.DealerCode;
            ws1.Cells[r1, 3].Value = m.MD_DealerName;
            ws1.Cells[r1, 4].Value = m.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws1.Cells[r1, 5].Value = m.ApprovedDate?.ToString("yyyy-MM-dd HH:mm");
            ws1.Cells[r1, 6].Value = m.TestCarStatus;
            r1++;
            foreach (var d in m.Details)
            {
                ws2.Cells[r2, 1].Value = d.TestCarCode;
                ws2.Cells[r2, 2].Value = d.CarId;
                ws2.Cells[r2, 3].Value = d.EffDateStart.ToString("yyyy-MM-dd");
                ws2.Cells[r2, 4].Value = d.EffDateEnd.ToString("yyyy-MM-dd");
                ws2.Cells[r2, 5].Value = d.TestCarStatusDtl;
                r2++;
            }
        }
        return pkg.GetAsByteArray();
    }
}
