using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Dlr_DriveTest — port 1:1 DlrDriveTestController.Search.</summary>
public class DlrDriveTestSearchFilter
{
    public string? DriveTestCode { get; set; }
    public string? DealerCode { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? DriveDTimeFrom { get; set; }
    public DateTime? DriveDTimeTo { get; set; }
    public string? DriverTestGroup { get; set; } // IN (comma-separated)
    public string? DriverTestStatus { get; set; } // IN (comma-separated)
    public string? CustomerCode { get; set; }
    public string? DrvTestPlateNo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrDriveTestCreateReq
{
    public string? DriveTestCode { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string? DriverTestGroup { get; set; } = DlrDriveTestConst.DriverTestGroups.Showroom;
    public string? DriverTestType { get; set; } = "DEMO";
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string? DrvTestPlateNo { get; set; }
    public DateTime DriveDTime { get; set; } = DateTime.Today;
    public string CustomerCode { get; set; } = "";
    public string? FullName { get; set; }
    public string? PhoneNo { get; set; }
    public string? Email { get; set; }
    public string? DriverLicenseNo { get; set; }
    public string? IDCardNo { get; set; }
    public string? Gender { get; set; }
    public string? RangeAgeCode { get; set; }
    public string? Address { get; set; }
    public string? DrvTestVIN { get; set; }
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;
}

public class DlrDriveTestUpdateReq
{
    public string? DriverTestGroup { get; set; }
    public string? DriverTestType { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? DrvTestPlateNo { get; set; }
    public DateTime? DriveDTime { get; set; }
    public string? FullName { get; set; }
    public string? PhoneNo { get; set; }
    public string? Email { get; set; }
    public string? DriverLicenseNo { get; set; }
    public string? IDCardNo { get; set; }
    public string? Gender { get; set; }
    public string? RangeAgeCode { get; set; }
    public string? Address { get; set; }
    public string? DrvTestVIN { get; set; }
    public string? FlagActive { get; set; }
}

public interface IDlrDriveTestService
{
    Task<PagedResult<DlrDriveTest>> SearchAsync(DlrDriveTestSearchFilter filter);
    Task<DlrDriveTest?> GetByIdAsync(int id);
    Task<DlrDriveTest?> GetByCodeAsync(string driveTestCode);
    Task<string> GetSeqAsync();
    Task<DlrDriveTest> CreateDLAsync(DlrDriveTestCreateReq req, string user);
    Task<DlrDriveTest> UpdateHQAsync(string driveTestCode, DlrDriveTestUpdateReq req, string user);
    Task<DlrDriveTest> ApproveHQAsync(string driveTestCode, bool reject, string user);
    Task DeleteHQAsync(string driveTestCode, string user);
    Task<byte[]> ExportExcelAsync(DlrDriveTestSearchFilter filter);
}

public class DlrDriveTestService(AppDbContext db) : IDlrDriveTestService
{
    static DlrDriveTestService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<DlrDriveTest>> SearchAsync(DlrDriveTestSearchFilter f)
    {
        var q = db.DlrDriveTests.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DriveTestCode))
        {
            var k = f.DriveTestCode.Trim();
            q = q.Where(x => x.DriveTestCode == k);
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
        if (f.DriveDTimeFrom.HasValue)
            q = q.Where(x => x.DriveDTime >= f.DriveDTimeFrom.Value.Date);
        if (f.DriveDTimeTo.HasValue)
            q = q.Where(x => x.DriveDTime <= f.DriveDTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DriverTestGroup))
        {
            var groups = f.DriverTestGroup.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (groups.Length > 0) q = q.Where(x => x.DriverTestGroup != null && groups.Contains(x.DriverTestGroup));
        }
        if (!string.IsNullOrWhiteSpace(f.DriverTestStatus))
        {
            var statuses = f.DriverTestStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.DriverTestStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.CustomerCode))
        {
            var pat = $"%{f.CustomerCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DrvTestPlateNo))
        {
            var pat = $"%{f.DrvTestPlateNo.Trim()}%";
            q = q.Where(x => x.DrvTestPlateNo != null && EF.Functions.Like(x.DrvTestPlateNo, pat));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<DlrDriveTest>(items, total, idx, size);
    }

    public Task<DlrDriveTest?> GetByIdAsync(int id)
        => db.DlrDriveTests.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<DlrDriveTest?> GetByCodeAsync(string driveTestCode)
    {
        var k = (driveTestCode ?? "").Trim();
        return db.DlrDriveTests.AsNoTracking().FirstOrDefaultAsync(x => x.DriveTestCode == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}DT";
        var existing = await db.DlrDriveTests.AsNoTracking()
            .Where(x => x.DriveTestCode.StartsWith(prefix))
            .Select(x => x.DriveTestCode).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<DlrDriveTest> CreateDLAsync(DlrDriveTestCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.DriveTestCode) ? await GetSeqAsync() : req.DriveTestCode.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_Create_InvalidDriveTestCode", "Mã hồ sơ lái thử (DriveTestCode) không hợp lệ.");
        if (await db.DlrDriveTests.AnyAsync(x => x.DriveTestCode == code))
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_CheckDB_DriveTestCodeExist", $"Mã hồ sơ lái thử '{code}' đã tồn tại.", 409);

        if (string.IsNullOrWhiteSpace(req.CustomerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_Create_InvalidCustomerCode", "Mã khách hàng (CustomerCode) không được trống.");
        if (string.IsNullOrWhiteSpace(req.DriverLicenseNo))
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_Create_InvalidDriverLisence", "Số giấy phép lái xe (DriverLicenseNo) không được trống.");
        if (string.IsNullOrWhiteSpace(req.ModelCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_Create_DL", "Mã model (ModelCode) không được trống.");
        if (req.DriveDTime == default)
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_Create_InvalidDriveDTime", "Ngày lái thử (DriveDTime) không hợp lệ.");

        var now = DateTime.UtcNow;
        var entity = new DlrDriveTest
        {
            DriveTestCode = code,
            DealerCode = string.IsNullOrWhiteSpace(req.DealerCode) ? "VS058" : req.DealerCode.Trim(),
            DealerName = req.DealerName?.Trim(),
            DriverTestGroup = req.DriverTestGroup?.Trim() ?? DlrDriveTestConst.DriverTestGroups.Showroom,
            DriverTestType = req.DriverTestType?.Trim(),
            ModelCode = req.ModelCode.Trim(),
            ModelName = req.ModelName?.Trim(),
            DrvTestPlateNo = req.DrvTestPlateNo?.Trim(),
            DriveDTime = req.DriveDTime,
            DriveDTimeCopy = req.DriveDTime.ToString("yyyy-MM-dd"),
            CustomerCode = req.CustomerCode.Trim(),
            FullName = req.FullName?.Trim(),
            PhoneNo = req.PhoneNo?.Trim(),
            Email = req.Email?.Trim(),
            DriverLicenseNo = req.DriverLicenseNo.Trim(),
            DriverLisence = req.DriverLicenseNo.Trim(),
            IDCardNo = req.IDCardNo?.Trim(),
            Gender = req.Gender?.Trim(),
            GenderCopy = req.Gender?.Trim(),
            RangeAgeCode = req.RangeAgeCode?.Trim(),
            Address = req.Address?.Trim(),
            DrvTestVIN = req.DrvTestVIN?.Trim(),
            DriverTestStatus = DlrDriveTestConst.Status.Pending,
            FlagActive = req.FlagActive == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };

        db.DlrDriveTests.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<DlrDriveTest> UpdateHQAsync(string driveTestCode, DlrDriveTestUpdateReq req, string user)
    {
        var k = (driveTestCode ?? "").Trim();
        var entity = await db.DlrDriveTests.FirstOrDefaultAsync(x => x.DriveTestCode == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_Update_DriverTestCodeNotFound", $"Không tìm thấy hồ sơ lái thử '{k}'.", 404);
        if (entity.DriverTestStatus != DlrDriveTestConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_Update_DriverTestStatusNotMatch", $"Chỉ hồ sơ trạng thái P mới được cập nhật (hiện tại: {entity.DriverTestStatus}).");

        if (req.DriverTestGroup != null) entity.DriverTestGroup = req.DriverTestGroup.Trim();
        if (req.DriverTestType != null) entity.DriverTestType = req.DriverTestType.Trim();
        if (req.ModelCode != null) entity.ModelCode = req.ModelCode.Trim();
        if (req.ModelName != null) entity.ModelName = req.ModelName.Trim();
        if (req.DrvTestPlateNo != null) entity.DrvTestPlateNo = req.DrvTestPlateNo.Trim();
        if (req.DriveDTime.HasValue)
        {
            entity.DriveDTime = req.DriveDTime.Value;
            entity.DriveDTimeCopy = req.DriveDTime.Value.ToString("yyyy-MM-dd");
        }
        if (req.FullName != null) entity.FullName = req.FullName.Trim();
        if (req.PhoneNo != null) entity.PhoneNo = req.PhoneNo.Trim();
        if (req.Email != null) entity.Email = req.Email.Trim();
        if (req.DriverLicenseNo != null)
        {
            entity.DriverLicenseNo = req.DriverLicenseNo.Trim();
            entity.DriverLisence = req.DriverLicenseNo.Trim();
        }
        if (req.IDCardNo != null) entity.IDCardNo = req.IDCardNo.Trim();
        if (req.Gender != null) { entity.Gender = req.Gender.Trim(); entity.GenderCopy = req.Gender.Trim(); }
        if (req.RangeAgeCode != null) entity.RangeAgeCode = req.RangeAgeCode.Trim();
        if (req.Address != null) entity.Address = req.Address.Trim();
        if (req.DrvTestVIN != null) entity.DrvTestVIN = req.DrvTestVIN.Trim();
        if (req.FlagActive != null) entity.FlagActive = req.FlagActive == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active;

        entity.LogLUDateTime = DateTime.UtcNow;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<DlrDriveTest> ApproveHQAsync(string driveTestCode, bool reject, string user)
    {
        var k = (driveTestCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_ApproveHQ_DriveTestCodeNullOrEmpty", "Mã hồ sơ lái thử không được trống.");

        var entity = await db.DlrDriveTests.FirstOrDefaultAsync(x => x.DriveTestCode == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_CheckDB_DriveTestCodeNotFound", $"Không tìm thấy hồ sơ lái thử '{k}'.", 404);
        if (entity.DriverTestStatus != DlrDriveTestConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_CheckDB_DrTestStatusNotMatched", $"Hồ sơ '{k}' phải ở trạng thái P mới được duyệt/từ chối (hiện tại: {entity.DriverTestStatus}).");

        var now = DateTime.UtcNow;
        entity.DriverTestStatus = reject ? DlrDriveTestConst.Status.Rejected : DlrDriveTestConst.Status.Approved;
        entity.ApprovedDate = now;
        entity.ApprovedBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteHQAsync(string driveTestCode, string user)
    {
        var k = (driveTestCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_DeleteHQ_DriveTestCodeNullOrEmpty", "Mã hồ sơ lái thử không được trống.");

        var entity = await db.DlrDriveTests.FirstOrDefaultAsync(x => x.DriveTestCode == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_CheckDB_DriveTestCodeNotFound", $"Không tìm thấy hồ sơ lái thử '{k}'.", 404);
        if (entity.DriverTestStatus != DlrDriveTestConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_DriveTest_CheckDB_DrTestStatusNotMatched", $"Chỉ hồ sơ trạng thái P mới được xóa (hiện tại: {entity.DriverTestStatus}).");

        db.DlrDriveTests.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(DlrDriveTestSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Dlr_DriveTest");
        string[] headers = ["Mã LT", "Đại lý", "Model", "Biển số", "Khách hàng", "GPLX", "Ngày lái thử", "Trạng thái"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.DriveTestCode;
            ws.Cells[r, 2].Value = x.DealerCode;
            ws.Cells[r, 3].Value = x.ModelCode;
            ws.Cells[r, 4].Value = x.DrvTestPlateNo;
            ws.Cells[r, 5].Value = x.FullName ?? x.CustomerCode;
            ws.Cells[r, 6].Value = x.DriverLicenseNo;
            ws.Cells[r, 7].Value = x.DriveDTime.ToString("yyyy-MM-dd");
            ws.Cells[r, 8].Value = x.DriverTestStatus;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
