using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm PDI_VIN — port 1:1 PDIVINController.Search & SearchWHForPL.</summary>
public class PdiVinSearchFilter
{
    public string? VIN { get; set; }                        // LIKE
    public string? OrderNoMMSDelivery { get; set; }         // LIKE
    public string? OrderNoMMS { get; set; }                 // LIKE
    public string? OrdCategoryTypeMMS { get; set; }         // =
    public string? OrdCategoryTypeMMSDelivery { get; set; } // =
    public string? OrdMonthMMSDelivery { get; set; }        // =
    public string? PDIStorageStatus { get; set; }           // =
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PdiVinCreateReq
{
    public string VIN { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public string ColorCode { get; set; } = "";
    public string? ColorName { get; set; }
    public string? OrderNoMMS { get; set; }
    public string? OrdCategoryTypeMMS { get; set; }
    public string? OrdMonthMMS { get; set; }
    public string? OrderNoMMSDelivery { get; set; }
    public string? OrdCategoryTypeMMSDelivery { get; set; }
    public string? OrdMonthMMSDelivery { get; set; }
    public string? EngineNo { get; set; }
    public string? KeyNo { get; set; }
    public string? VINYear { get; set; }
    public string? RefNo { get; set; }
    public string? WorkOrderNo { get; set; }
    public string? Remark { get; set; }
}

public class PdiVinUpdateReq
{
    public string? EngineNo { get; set; }
    public string? KeyNo { get; set; }
    public string? AVNSerialNo { get; set; }
    public string? BatteryNo { get; set; }
    public string? AVNCode { get; set; }
    public string? VINYear { get; set; }
    public string? OrderNoMMSDelivery { get; set; }
    public string? FlagActive { get; set; }
    public string? Remark { get; set; }
}

public interface IPdiVinService
{
    Task<PagedResult<PdiVin>> SearchAsync(PdiVinSearchFilter filter);
    Task<PdiVin?> GetByIdAsync(int id);
    Task<PdiVin?> GetByVinAsync(string vin);
    Task<PdiVin> CreateHQAsync(PdiVinCreateReq req, string user);
    Task<PdiVin> UpdateHQAsync(string vin, PdiVinUpdateReq req, string user);
    Task<PdiVin> UpdateStatusHQAsync(string vin, string newStatus, string? remark, string user, string? flagActive = null);
    Task DeleteHQAsync(string vin, string user);
    Task<byte[]> ExportExcelAsync(PdiVinSearchFilter filter);
}

public class PdiVinService(AppDbContext db) : IPdiVinService
{
    static PdiVinService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public async Task<PagedResult<PdiVin>> SearchAsync(PdiVinSearchFilter f)
    {
        var q = db.PdiVins.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{EscapeLike(f.VIN.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.VIN, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.OrderNoMMSDelivery))
        {
            var pat = $"%{EscapeLike(f.OrderNoMMSDelivery.Trim())}%";
            q = q.Where(x => x.OrderNoMMSDelivery != null && EF.Functions.Like(x.OrderNoMMSDelivery, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.OrderNoMMS))
        {
            var pat = $"%{EscapeLike(f.OrderNoMMS.Trim())}%";
            q = q.Where(x => x.OrderNoMMS != null && EF.Functions.Like(x.OrderNoMMS, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.OrdCategoryTypeMMS))
        {
            var k = f.OrdCategoryTypeMMS.Trim();
            q = q.Where(x => x.OrdCategoryTypeMMS == k);
        }
        if (!string.IsNullOrWhiteSpace(f.OrdCategoryTypeMMSDelivery))
        {
            var k = f.OrdCategoryTypeMMSDelivery.Trim();
            q = q.Where(x => x.OrdCategoryTypeMMSDelivery == k);
        }
        if (!string.IsNullOrWhiteSpace(f.OrdMonthMMSDelivery))
        {
            var k = f.OrdMonthMMSDelivery.Trim();
            q = q.Where(x => x.OrdMonthMMSDelivery == k);
        }
        if (!string.IsNullOrWhiteSpace(f.PDIStorageStatus))
        {
            var k = f.PDIStorageStatus.Trim();
            q = q.Where(x => x.PDIStorageStatus == k);
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<PdiVin>(items, total, idx, size);
    }

    public Task<PdiVin?> GetByIdAsync(int id)
        => db.PdiVins.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<PdiVin?> GetByVinAsync(string vin)
    {
        var k = (vin ?? "").Trim();
        return db.PdiVins.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == k);
    }

    public async Task<PdiVin> CreateHQAsync(PdiVinCreateReq req, string user)
    {
        var vin = (req.VIN ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(vin) || vin.Length < 6)
            throw new CarDomainException("ErridNDMSSales.PDIVINImportForPLHQ_InvalidVIN", "Số khung VIN không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.ModelCode) || string.IsNullOrWhiteSpace(req.SpecCode))
            throw new CarDomainException("ErridNDMSSales.PDIVINImportForPLHQ_InvalidSpecCode", "ModelCode và SpecCode không được trống.");
        if (string.IsNullOrWhiteSpace(req.ColorCode))
            throw new CarDomainException("ErridNDMSSales.PDIVINImportForPLHQ_InvalidColorCode", "ColorCode không được trống.");
        if (await db.PdiVins.AnyAsync(x => x.VIN == vin))
            throw new CarDomainException("ErridNDMSSales.PDI_VIN_CheckDB_VINExist", $"VIN '{vin}' đã tồn tại trong PDI_VIN.", 409);

        var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == vin);
        if (carVin != null)
        {
            if (!string.Equals(carVin.ModelCode, req.ModelCode.Trim(), StringComparison.OrdinalIgnoreCase)
                || !string.Equals(carVin.SpecCode, req.SpecCode.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.PDIVINImportForPLHQ_InvalidSpecCode", $"Model/Spec '{req.ModelCode}/{req.SpecCode}' không khớp với Car_VIN '{carVin.ModelCode}/{carVin.SpecCode}'.", 409);
            if (!string.Equals(carVin.ColorCode, req.ColorCode.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.PDIVINImportForPLHQ_InvalidColorCode", $"ColorCode '{req.ColorCode}' không khớp với Car_VIN '{carVin.ColorCode}'.", 409);
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var entity = new PdiVin
            {
                VIN = vin,
                ModelCode = req.ModelCode.Trim(),
                ModelName = req.ModelName?.Trim(),
                SpecCode = req.SpecCode.Trim(),
                SpecDescription = req.SpecDescription?.Trim(),
                ColorCode = req.ColorCode.Trim(),
                ColorName = req.ColorName?.Trim(),
                OrderNoMMS = req.OrderNoMMS?.Trim(),
                OrdCategoryTypeMMS = req.OrdCategoryTypeMMS?.Trim(),
                OrdMonthMMS = req.OrdMonthMMS?.Trim(),
                OrderNoMMSDelivery = req.OrderNoMMSDelivery?.Trim(),
                OrdCategoryTypeMMSDelivery = req.OrdCategoryTypeMMSDelivery?.Trim(),
                OrdMonthMMSDelivery = req.OrdMonthMMSDelivery?.Trim(),
                EngineNo = req.EngineNo?.Trim(),
                KeyNo = req.KeyNo?.Trim(),
                VINYear = req.VINYear?.Trim(),
                RefNo = req.RefNo?.Trim(),
                WorkOrderNo = req.WorkOrderNo?.Trim(),
                Remark = req.Remark?.Trim(),
                PDIStorageStatus = PdiVinConst.StorageStatus.Pending,
                FlagActive = CarVinConst.Flag.Active,
                CreatedDTime = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.PdiVins.Add(entity);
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

    public async Task<PdiVin> UpdateHQAsync(string vin, PdiVinUpdateReq req, string user)
    {
        var k = (vin ?? "").Trim();
        var entity = await db.PdiVins.FirstOrDefaultAsync(x => x.VIN == k)
            ?? throw new CarDomainException("ErridNDMSSales.PDI_VIN_CheckDB_VINNotFound", $"Không tìm thấy PDI_VIN '{k}'.", 404);
        if (entity.PDIStorageStatus != PdiVinConst.StorageStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.PDI_VIN_CheckDB_PDIStorageStatusNotMatched", $"Chỉ PDI_VIN trạng thái P mới được cập nhật (hiện tại: {entity.PDIStorageStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.EngineNo != null) entity.EngineNo = req.EngineNo.Trim();
            if (req.KeyNo != null) entity.KeyNo = req.KeyNo.Trim();
            if (req.AVNSerialNo != null) entity.AVNSerialNo = req.AVNSerialNo.Trim();
            if (req.BatteryNo != null) entity.BatteryNo = req.BatteryNo.Trim();
            if (req.AVNCode != null) entity.AVNCode = req.AVNCode.Trim();
            if (req.VINYear != null) entity.VINYear = req.VINYear.Trim();
            if (req.OrderNoMMSDelivery != null) entity.OrderNoMMSDelivery = req.OrderNoMMSDelivery.Trim();
            if (req.FlagActive != null) entity.FlagActive = req.FlagActive == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active;
            if (req.Remark != null) entity.Remark = req.Remark.Trim();

            entity.LogLUDateTime = DateTime.UtcNow;
            entity.LogLUBy = user;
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

    public async Task<PdiVin> UpdateStatusHQAsync(string vin, string newStatus, string? remark, string user, string? flagActive = null)
    {
        var k = (vin ?? "").Trim();
        var st = (newStatus ?? "").Trim().ToUpperInvariant();
        if (!PdiVinConst.StorageStatus.Labels.ContainsKey(st))
            throw new CarDomainException("ErridNDMSSales.PDI_VIN_UpdateStatusX_Input_PDI_VINTblInvalid", $"Trạng thái '{newStatus}' không hợp lệ.");

        var entity = await db.PdiVins.FirstOrDefaultAsync(x => x.VIN == k)
            ?? throw new CarDomainException("ErridNDMSSales.PDI_VIN_CheckDB_VINNotFound", $"Không tìm thấy PDI_VIN '{k}'.", 404);

        // Chuyển trạng thái theo vòng đời P -> P/A/C/R, A -> F/C; cập nhật FlagActive chỉ khi P
        if (entity.PDIStorageStatus == PdiVinConst.StorageStatus.Cancel || entity.PDIStorageStatus == PdiVinConst.StorageStatus.Finished)
            throw new CarDomainException("ErridNDMSSales.PDI_VIN_CheckDB_PDIStorageStatusNotMatched", $"VIN '{k}' đang ở trạng thái {entity.PDIStorageStatus}, không thể đổi trạng thái.", 409);
        if (flagActive != null && entity.PDIStorageStatus != PdiVinConst.StorageStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.PDI_VIN_CheckDB_PDIStorageStatusNotMatched", $"Chỉ PDI_VIN trạng thái P mới được đổi FlagActive (hiện tại: {entity.PDIStorageStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.PDIStorageStatus = st;
            if (flagActive != null)
                entity.FlagActive = flagActive == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active;
            if (st == PdiVinConst.StorageStatus.Approved)
            {
                entity.PLDTime = now;
                entity.PLBy = user;
            }
            else if (st == PdiVinConst.StorageStatus.Finished)
            {
                entity.FinishDTime = now;
            }
            if (!string.IsNullOrWhiteSpace(remark)) entity.Remark = remark.Trim();
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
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

    public async Task DeleteHQAsync(string vin, string user)
    {
        var k = (vin ?? "").Trim();
        var entity = await db.PdiVins.FirstOrDefaultAsync(x => x.VIN == k)
            ?? throw new CarDomainException("ErridNDMSSales.PDI_VIN_CheckDB_VINNotFound", $"Không tìm thấy PDI_VIN '{k}'.", 404);
        if (entity.PDIStorageStatus != PdiVinConst.StorageStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.PDI_VIN_CheckDB_PDIStorageStatusNotMatched", $"Chỉ PDI_VIN trạng thái P mới được xóa (hiện tại: {entity.PDIStorageStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.PdiVins.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(PdiVinSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("PDI_VIN");
        string[] headers = ["VIN", "Model", "Spec", "Màu", "ĐH MMS Giao", "Số máy", "Trạng thái PDI", "Ngày tạo"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.VIN;
            ws.Cells[r, 2].Value = x.ModelCode;
            ws.Cells[r, 3].Value = x.SpecCode;
            ws.Cells[r, 4].Value = x.ColorCode;
            ws.Cells[r, 5].Value = x.OrderNoMMSDelivery;
            ws.Cells[r, 6].Value = x.EngineNo;
            ws.Cells[r, 7].Value = x.PDIStorageStatus;
            ws.Cells[r, 8].Value = x.CreatedDTime.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
