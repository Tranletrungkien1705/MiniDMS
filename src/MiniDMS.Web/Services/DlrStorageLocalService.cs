using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Dlr_StorageLocal — port 1:1 DlrStorageLocalController.Search.</summary>
public class DlrStorageLocalSearchFilter
{
    public string? KeyWord { get; set; } // LIKE StorageCode / StorageName
    public string? FlagActive { get; set; } // ==
    public string? DealerCode { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrStorageLocalCreateReq
{
    public string StorageCode { get; set; } = "";
    public string StorageName { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string? FlagActive { get; set; } = CarVinConst.Flag.Active;
}

/// <summary>DTO cập nhật từng phần Dlr_StorageLocal (nullable chống wipe khi partial PUT).</summary>
public class DlrStorageLocalUpdateReq
{
    public string? StorageName { get; set; }
    public string? DealerName { get; set; }
    public string? FlagActive { get; set; }
}

public record DlrStorageLocalKey(string StorageCode, string DealerCode);

public interface IDlrStorageLocalService
{
    Task<PagedResult<DlrStorageLocal>> SearchAsync(DlrStorageLocalSearchFilter filter);
    Task<List<DlrStorageLocal>> GetAllActiveAsync(string? dealerCode = null);
    Task<DlrStorageLocal?> GetByIdAsync(int id);
    Task<DlrStorageLocal?> GetByKeyAsync(string storageCode, string dealerCode);
    Task<DlrStorageLocal> CreateAsync(DlrStorageLocalCreateReq req, string user);
    Task<DlrStorageLocal> UpdateAsync(string storageCode, string dealerCode, DlrStorageLocalUpdateReq req, string user);
    Task DeleteAsync(string storageCode, string dealerCode);
    Task<int> DeleteMultipleAsync(IEnumerable<DlrStorageLocalKey> keys);
    Task<byte[]> ExportExcelAsync(DlrStorageLocalSearchFilter filter);
}

public class DlrStorageLocalService(AppDbContext db) : IDlrStorageLocalService
{
    static DlrStorageLocalService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<DlrStorageLocal>> SearchAsync(DlrStorageLocalSearchFilter f)
    {
        var q = db.DlrStorageLocals.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.StorageCode, pat) || EF.Functions.Like(x.StorageName, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var flag = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == flag);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<DlrStorageLocal>(items, total, pageIndex, pageSize);
    }

    public Task<List<DlrStorageLocal>> GetAllActiveAsync(string? dealerCode = null)
    {
        var q = db.DlrStorageLocals.AsNoTracking().Where(x => x.FlagActive == CarVinConst.Flag.Active);
        if (!string.IsNullOrWhiteSpace(dealerCode))
        {
            var dc = dealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        return q.OrderBy(x => x.DealerCode).ThenBy(x => x.StorageCode).AsNoTracking().ToListAsync();
    }

    public Task<DlrStorageLocal?> GetByIdAsync(int id)
        => db.DlrStorageLocals.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<DlrStorageLocal?> GetByKeyAsync(string storageCode, string dealerCode)
    {
        if (string.IsNullOrWhiteSpace(storageCode) || string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_GetByStorageCodeAndDealerCode_InvalidKeyInput", "Mã kho và mã đại lý không được rỗng.");
        var sc = storageCode.Trim();
        var dc = dealerCode.Trim();
        return db.DlrStorageLocals.AsNoTracking().FirstOrDefaultAsync(x => x.StorageCode == sc && x.DealerCode == dc);
    }

    public async Task<DlrStorageLocal> CreateAsync(DlrStorageLocalCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Create_ObjectNull", "Dữ liệu đầu vào Dlr_StorageLocal không hợp lệ.");

        var storageCode = (req.StorageCode ?? "").Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();
        var storageName = (req.StorageName ?? "").Trim();

        if (string.IsNullOrWhiteSpace(storageCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Create_InvalidStorageCode", "Mã kho nội bộ (StorageCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Create_DealerCodeNullOrEmpty", "Mã đại lý (DealerCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(storageName))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Create_InvalidInput", "Tên kho nội bộ (StorageName) không được rỗng.");

        if (await db.DlrStorageLocals.AnyAsync(x => x.StorageCode == storageCode && x.DealerCode == dealerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_CheckDB_StorageGlobalExist", $"Kho '{storageCode}' của đại lý '{dealerCode}' đã tồn tại.", 409);

        var entity = new DlrStorageLocal
        {
            StorageCode = storageCode,
            StorageName = storageName,
            DealerCode = dealerCode,
            DealerName = req.DealerName?.Trim(),
            FlagActive = req.FlagActive == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active,
            LogLUDTimeUTC = DateTime.UtcNow,
            LogLUBy = user
        };

        db.DlrStorageLocals.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<DlrStorageLocal> UpdateAsync(string storageCode, string dealerCode, DlrStorageLocalUpdateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Update_ObjectNull", "Dữ liệu cập nhật Dlr_StorageLocal không hợp lệ.");
        if (string.IsNullOrWhiteSpace(storageCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Update_StorageCodeNullOrEmpty", "Mã kho (StorageCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Update_DealerCodeNullOrEmpty", "Mã đại lý (DealerCode) không được rỗng.");

        var sc = storageCode.Trim();
        var dc = dealerCode.Trim();
        var entity = await db.DlrStorageLocals.FirstOrDefaultAsync(x => x.StorageCode == sc && x.DealerCode == dc);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_CheckDB_StorageGlobalNotFound", $"Không tìm thấy kho '{sc}' của đại lý '{dc}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.StorageName != null)
            {
                if (string.IsNullOrWhiteSpace(req.StorageName))
                    throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Update_InvalidInput", "Tên kho không được rỗng.");
                entity.StorageName = req.StorageName.Trim();
            }
            if (req.DealerName != null)
                entity.DealerName = req.DealerName.Trim();
            if (req.FlagActive != null)
            {
                var fa = req.FlagActive.Trim();
                if (fa != CarVinConst.Flag.Active && fa != CarVinConst.Flag.Inactive)
                    throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Update_FlagActiveInvalid", $"Giá trị FlagActive '{fa}' không hợp lệ (chỉ nhận '1' hoặc '0').");
                entity.FlagActive = fa;
            }

            entity.LogLUDTimeUTC = DateTime.UtcNow;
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

    public async Task DeleteAsync(string storageCode, string dealerCode)
    {
        if (string.IsNullOrWhiteSpace(storageCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Delete_StorageCodeNullOrEmpty", "Mã kho (StorageCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_Delete_DealerCodeNullOrEmpty", "Mã đại lý (DealerCode) không được rỗng.");

        var sc = storageCode.Trim();
        var dc = dealerCode.Trim();
        var entity = await db.DlrStorageLocals.FirstOrDefaultAsync(x => x.StorageCode == sc && x.DealerCode == dc);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_CheckDB_StorageGlobalNotFound", $"Không tìm thấy kho '{sc}' của đại lý '{dc}'.", 404);

        db.DlrStorageLocals.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<int> DeleteMultipleAsync(IEnumerable<DlrStorageLocalKey> keys)
    {
        var keyList = (keys ?? []).Where(k => !string.IsNullOrWhiteSpace(k.StorageCode) && !string.IsNullOrWhiteSpace(k.DealerCode)).ToList();
        if (keyList.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_DeleteMultiple_ObjectNullOrEmpty", "Danh sách kho cần xóa không được rỗng.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var deleted = 0;
            foreach (var k in keyList)
            {
                var sc = k.StorageCode.Trim();
                var dc = k.DealerCode.Trim();
                var e = await db.DlrStorageLocals.FirstOrDefaultAsync(x => x.StorageCode == sc && x.DealerCode == dc);
                if (e != null)
                {
                    db.DlrStorageLocals.Remove(e);
                    deleted++;
                }
            }
            if (deleted == 0)
                throw new CarDomainException("ErridNDMSSales.Dlr_StorageLocal_CheckDB_StorageGlobalNotFound", "Không tìm thấy kho nào khớp danh sách cần xóa.", 404);

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return deleted;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(DlrStorageLocalSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Dlr_StorageLocal");
        var headers = new[] { "Mã kho", "Tên kho", "Mã đại lý", "Tên đại lý", "Hoạt động", "Cập nhật UTC" };
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int row = 2;
        foreach (var item in res.Items)
        {
            ws.Cells[row, 1].Value = item.StorageCode;
            ws.Cells[row, 2].Value = item.StorageName;
            ws.Cells[row, 3].Value = item.DealerCode;
            ws.Cells[row, 4].Value = item.DealerName;
            ws.Cells[row, 5].Value = item.FlagActive;
            ws.Cells[row, 6].Value = item.LogLUDTimeUTC.ToString("yyyy-MM-dd HH:mm");
            row++;
        }
        return pkg.GetAsByteArray();
    }
}
