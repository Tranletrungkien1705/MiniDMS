using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DMS40_DlrCtr_CancelMinutes — port 1:1 DlrCtrCancelMinutesController.Search.</summary>
public class DlrCtrCancelMinutesSearchFilter
{
    public string? DealerCode { get; set; } // ==
    public string? CancelMinutesNo { get; set; } // LIKE
    public string? DlrCtrNo { get; set; } // LIKE
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public string? DlrSignCcMnStatus { get; set; } // ==
    public string? HTCSignCcMnStatus { get; set; } // ==
    public string? CancelMinutesStatus { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrCtrCancelMinutesCreateReq
{
    public string? CancelMinutesNo { get; set; }
    public string DlrCtrNo { get; set; } = "";
    public string? DealerCode { get; set; }
    public string? Remark { get; set; }
}

public interface IDlrCtrCancelMinutesService
{
    Task<PagedResult<Dms40DlrCtrCancelMinutes>> SearchAsync(DlrCtrCancelMinutesSearchFilter filter);
    Task<Dms40DlrCtrCancelMinutes?> GetByIdAsync(int id);
    Task<Dms40DlrCtrCancelMinutes?> GetByNoAsync(string cancelMinutesNo);
    Task<string> GetSeqAsync();
    Task<Dms40DlrCtrCancelMinutes> CreateDLAsync(DlrCtrCancelMinutesCreateReq req, string user);
    Task DeleteDLAsync(string cancelMinutesNo, string user);
    Task<Dms40DlrCtrCancelMinutes> ApproveDLAsync(string cancelMinutesNo, string fileName, string user);
    Task<Dms40DlrCtrCancelMinutes> Approve1HQAsync(string cancelMinutesNo, string user);
    Task<Dms40DlrCtrCancelMinutes> Approve2HQAsync(string cancelMinutesNo, string fileName, string user);
    Task<Dms40DlrCtrCancelMinutes> CancelDLAsync(string cancelMinutesNo, string user);
    Task<Dms40DlrCtrCancelMinutes> RejectHQAsync(string cancelMinutesNo, string user);
    Task<byte[]> ExportExcelAsync(DlrCtrCancelMinutesSearchFilter filter);
}

public class DlrCtrCancelMinutesService(AppDbContext db) : IDlrCtrCancelMinutesService
{
    static DlrCtrCancelMinutesService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<Dms40DlrCtrCancelMinutes>> SearchAsync(DlrCtrCancelMinutesSearchFilter f)
    {
        var q = db.Dms40DlrCtrCancelMinutes.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CancelMinutesNo))
        {
            var pat = $"%{f.CancelMinutesNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CancelMinutesNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var pat = $"%{f.DlrCtrNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DlrCtrNo, pat));
        }
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime <= f.CreateDTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DlrSignCcMnStatus))
        {
            var k = f.DlrSignCcMnStatus.Trim();
            q = q.Where(x => x.DlrSignCcMnStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.HTCSignCcMnStatus))
        {
            var k = f.HTCSignCcMnStatus.Trim();
            q = q.Where(x => x.HTCSignCcMnStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CancelMinutesStatus))
        {
            var k = f.CancelMinutesStatus.Trim();
            q = q.Where(x => x.CancelMinutesStatus == k);
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<Dms40DlrCtrCancelMinutes>(items, total, pageIndex, pageSize);
    }

    public Task<Dms40DlrCtrCancelMinutes?> GetByIdAsync(int id)
        => db.Dms40DlrCtrCancelMinutes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<Dms40DlrCtrCancelMinutes?> GetByNoAsync(string cancelMinutesNo)
    {
        var key = cancelMinutesNo.Trim();
        return db.Dms40DlrCtrCancelMinutes.AsNoTracking().FirstOrDefaultAsync(x => x.CancelMinutesNo == key);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}BBH";
        var existing = await db.Dms40DlrCtrCancelMinutes.AsNoTracking()
            .Where(x => EF.Functions.Like(x.CancelMinutesNo, $"{prefix}%"))
            .Select(x => x.CancelMinutesNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<Dms40DlrCtrCancelMinutes> CreateDLAsync(DlrCtrCancelMinutesCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CreateDL_InvalidInput", "Dữ liệu đầu vào DMS40_DlrCtr_CancelMinutes không hợp lệ.");

        var no = (req.CancelMinutesNo ?? "").Trim();
        var dlrCtrNo = (req.DlrCtrNo ?? "").Trim();

        if (string.IsNullOrWhiteSpace(no))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CreateDL_Input_CancelMinutesNoIsEmpty", "Số biên bản hủy (CancelMinutesNo) không được rỗng.");
        if (string.IsNullOrWhiteSpace(dlrCtrNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CreateDL_Input_DlrCtrNoIsEmpty", "Số hợp đồng (DlrCtrNo) không được rỗng.");

        var existing = await db.Dms40DlrCtrCancelMinutes.FirstOrDefaultAsync(x => x.CancelMinutesNo == no);
        if (existing != null)
        {
            if (existing.DlrSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Pending
                || existing.CancelMinutesStatus != DlrCtrCancelMinutesConst.MinutesStatus.NotSign)
                throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_Save_InvalidDlrSignCcMnStatus", $"Biên bản hủy '{no}' đã ký/chuyển trạng thái, không thể ghi đè.", 409);
        }
        else
        {
            var activeOther = await db.Dms40DlrCtrCancelMinutes.AsNoTracking()
                .FirstOrDefaultAsync(x => x.DlrCtrNo == dlrCtrNo && x.CancelMinutesStatus != DlrCtrCancelMinutesConst.MinutesStatus.Cancel);
            if (activeOther != null)
                throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_Save_ExistCancelMinutesNoNotCancel", $"Hợp đồng '{dlrCtrNo}' đang có biên bản hủy '{activeOther.CancelMinutesNo}' chưa hủy.", 409);
        }

        var ctr = await db.CtDealerContracts.AsNoTracking().FirstOrDefaultAsync(c => c.DlrCtrNo == dlrCtrNo);
        if (ctr != null)
        {
            if (ctr.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.Signed
                || ctr.DlrSignStatus != CtDealerContractConst.SignStatus.Approved
                || ctr.HTCSignStatus != CtDealerContractConst.SignStatus.Approved2)
                throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_Save_DL", $"Hợp đồng '{dlrCtrNo}' phải đủ ĐL ký A / HTC ký A2 / trạng thái S mới được lập biên bản hủy.");
        }

        var carIdsForCtr = db.CarCars.AsNoTracking().Where(c => c.DlrCtrNo == dlrCtrNo).Select(c => c.CarId);
        var hasActiveDo = await db.CarDeliveryOrderDetails.AsNoTracking()
            .AnyAsync(d => carIdsForCtr.Contains(d.CarId) && d.ConfirmStatus != CarDeliveryOrderConst.Status.Cancel && d.ConfirmStatus != "R");
        if (hasActiveDo)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Check_CarDeliveryOrder_NotExistOrStatusCancel_Invalid", $"Hợp đồng '{dlrCtrNo}' đang có lệnh xuất xe chưa hủy.", 409);

        var hasActiveGrt = await db.PmtGuaranteeDetails.AsNoTracking()
            .AnyAsync(g => g.DlrCtrNo == dlrCtrNo && g.GuaranteeDetailStatus != "C" && g.GuaranteeDetailStatus != "R");
        if (hasActiveGrt)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Check_PmtGuarantee_NotExistOrStatusCancel_Invalid", $"Hợp đồng '{dlrCtrNo}' đang có bảo lãnh ngân hàng chưa hủy.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            if (existing != null)
            {
                existing.DlrCtrNo = dlrCtrNo;
                existing.DealerCode = req.DealerCode?.Trim() ?? ctr?.DealerCode ?? existing.DealerCode;
                existing.Remark = req.Remark?.Trim();
                existing.LogLUDateTime = now;
                existing.LogLUBy = user;
                await db.SaveChangesAsync();
                await tx.CommitAsync();
                return existing;
            }

            var entity = new Dms40DlrCtrCancelMinutes
            {
                CancelMinutesNo = no,
                DlrCtrNo = dlrCtrNo,
                DealerCode = req.DealerCode?.Trim() ?? ctr?.DealerCode,
                CreateDTime = now,
                CreateDate = now.Date,
                CreateBy = user,
                DlrSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Pending,
                HTCSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Pending,
                CancelMinutesStatus = DlrCtrCancelMinutesConst.MinutesStatus.NotSign,
                Remark = req.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            };

            db.Dms40DlrCtrCancelMinutes.Add(entity);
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

    public async Task DeleteDLAsync(string cancelMinutesNo, string user)
    {
        if (string.IsNullOrWhiteSpace(cancelMinutesNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_DeleteDL_Input_CancelMinutesNoIsEmpty", "Số biên bản hủy không được rỗng.");

        var key = cancelMinutesNo.Trim();
        var e = await db.Dms40DlrCtrCancelMinutes.FirstOrDefaultAsync(x => x.CancelMinutesNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_DlrCtr_CancelMinutesNotFound", $"Không tìm thấy biên bản hủy '{key}'.", 404);

        if (e.DlrSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Pending
            || e.HTCSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Pending
            || e.CancelMinutesStatus != DlrCtrCancelMinutesConst.MinutesStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_StatusNotMatched", $"Chỉ được xóa biên bản hủy ở trạng thái P/P/NS.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.Dms40DlrCtrCancelMinutes.Remove(e);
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

    public async Task<Dms40DlrCtrCancelMinutes> ApproveDLAsync(string cancelMinutesNo, string fileName, string user)
    {
        if (string.IsNullOrWhiteSpace(cancelMinutesNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_ApproveDL_Input_CancelMinutesNoIsEmpty", "Số biên bản hủy không được rỗng.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_DlrApprove_Input_FileNameIsEmpty", "Tên file ký số (FileName) không được rỗng.");
        if (!fileName.Trim().EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_DlrApprove_Input_InvalidFileType", "File ký biên bản hủy phải là định dạng .pdf.");

        var key = cancelMinutesNo.Trim();
        var e = await db.Dms40DlrCtrCancelMinutes.FirstOrDefaultAsync(x => x.CancelMinutesNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_DlrCtr_CancelMinutesNotFound", $"Không tìm thấy biên bản hủy '{key}'.", 404);

        if (e.DlrSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Pending
            || e.HTCSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Pending
            || e.CancelMinutesStatus != DlrCtrCancelMinutesConst.MinutesStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_StatusNotMatched", $"Trạng thái hiện tại ({e.DlrSignCcMnStatus}/{e.HTCSignCcMnStatus}/{e.CancelMinutesStatus}) không hợp lệ để đại lý ký duyệt.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var cleanFile = fileName.Trim();
            e.DlrSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Approved;
            e.DlrApprDTime = now;
            e.DlrApprDate = now.Date;
            e.DlrApprBy = user;
            e.FileName = cleanFile;
            e.FilePath = $"/uploads/cancel-minutes/{cleanFile}";
            e.FileUrl = $"/files/cancel-minutes/{cleanFile}";
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<Dms40DlrCtrCancelMinutes> Approve1HQAsync(string cancelMinutesNo, string user)
    {
        if (string.IsNullOrWhiteSpace(cancelMinutesNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_Approve1HQ_Input_CancelMinutesNoIsEmpty", "Số biên bản hủy không được rỗng.");

        var key = cancelMinutesNo.Trim();
        var e = await db.Dms40DlrCtrCancelMinutes.FirstOrDefaultAsync(x => x.CancelMinutesNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_DlrCtr_CancelMinutesNotFound", $"Không tìm thấy biên bản hủy '{key}'.", 404);

        if (e.DlrSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Approved
            || e.HTCSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Pending
            || e.CancelMinutesStatus != DlrCtrCancelMinutesConst.MinutesStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_StatusNotMatched", $"Biên bản hủy '{key}' phải ở trạng thái ĐL đã ký (A) và HTC chờ duyệt (P).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTCSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Approved1;
            e.HTCAppr1DTime = now;
            e.HTCAppr1By = user;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<Dms40DlrCtrCancelMinutes> Approve2HQAsync(string cancelMinutesNo, string fileName, string user)
    {
        if (string.IsNullOrWhiteSpace(cancelMinutesNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_Approve2HQ_Input_CancelMinutesNoIsEmpty", "Số biên bản hủy không được rỗng.");
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_HTCAppr2_Input_FileNameIsEmpty", "Tên file ký số HTC (FileName) không được rỗng.");
        if (!fileName.Trim().EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_HTCAppr2_Input_InvalidFileType", "File ký biên bản hủy phải là định dạng .pdf.");

        var key = cancelMinutesNo.Trim();
        var e = await db.Dms40DlrCtrCancelMinutes.FirstOrDefaultAsync(x => x.CancelMinutesNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_DlrCtr_CancelMinutesNotFound", $"Không tìm thấy biên bản hủy '{key}'.", 404);

        if (e.DlrSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Approved
            || e.HTCSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Approved1
            || e.CancelMinutesStatus != DlrCtrCancelMinutesConst.MinutesStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_StatusNotMatched", $"Biên bản hủy '{key}' phải được HTC duyệt C1 (A1) trước khi ký C2.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var cleanFile = fileName.Trim();
            e.HTCSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Approved2;
            e.CancelMinutesStatus = DlrCtrCancelMinutesConst.MinutesStatus.Signed;
            e.HTCAppr2DTime = now;
            e.HTCAppr2Date = now.Date;
            e.HTCAppr2By = user;
            e.FileName = cleanFile;
            e.FilePath = $"/uploads/cancel-minutes/{cleanFile}";
            e.FileUrl = $"/files/cancel-minutes/{cleanFile}";
            e.LogLUDateTime = now;
            e.LogLUBy = user;

            var ctr = await db.CtDealerContracts.FirstOrDefaultAsync(c => c.DlrCtrNo == e.DlrCtrNo);
            if (ctr != null)
            {
                ctr.DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Cancel;
                ctr.CancelMinutesNo = e.CancelMinutesNo;
                ctr.LogLUDateTime = now;
                ctr.LogLUBy = user;
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<Dms40DlrCtrCancelMinutes> CancelDLAsync(string cancelMinutesNo, string user)
    {
        if (string.IsNullOrWhiteSpace(cancelMinutesNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CancelDL_Input_CancelMinutesNoIsEmpty", "Số biên bản hủy không được rỗng.");

        var key = cancelMinutesNo.Trim();
        var e = await db.Dms40DlrCtrCancelMinutes.FirstOrDefaultAsync(x => x.CancelMinutesNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_DlrCtr_CancelMinutesNotFound", $"Không tìm thấy biên bản hủy '{key}'.", 404);

        if (e.DlrSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Approved
            || e.HTCSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Pending
            || e.CancelMinutesStatus != DlrCtrCancelMinutesConst.MinutesStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_StatusNotMatched", $"Chỉ được hủy khi ĐL đã ký (A) và HTC chưa duyệt (P).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.DlrSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Cancel;
            e.CancelMinutesStatus = DlrCtrCancelMinutesConst.MinutesStatus.Cancel;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<Dms40DlrCtrCancelMinutes> RejectHQAsync(string cancelMinutesNo, string user)
    {
        if (string.IsNullOrWhiteSpace(cancelMinutesNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_RejectHQ_Input_CancelMinutesNoIsEmpty", "Số biên bản hủy không được rỗng.");

        var key = cancelMinutesNo.Trim();
        var e = await db.Dms40DlrCtrCancelMinutes.FirstOrDefaultAsync(x => x.CancelMinutesNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_DlrCtr_CancelMinutesNotFound", $"Không tìm thấy biên bản hủy '{key}'.", 404);

        if (e.DlrSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Approved
            || (e.HTCSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Pending && e.HTCSignCcMnStatus != DlrCtrCancelMinutesConst.SignStatus.Approved1)
            || e.CancelMinutesStatus != DlrCtrCancelMinutesConst.MinutesStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelMinutes_CheckDB_StatusNotMatched", $"Biên bản hủy '{key}' không ở trạng thái cho phép HTC từ chối.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTCSignCcMnStatus = DlrCtrCancelMinutesConst.SignStatus.Rejected;
            e.CancelMinutesStatus = DlrCtrCancelMinutesConst.MinutesStatus.Cancel;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(DlrCtrCancelMinutesSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("DMS40_DlrCtr_CancelMinutes");
        var headers = new[] { "Số BB hủy", "Số HĐ ĐL", "Mã ĐL", "Ngày tạo", "Ngày ký ĐL", "Ngày ký HTC", "TT ĐL ký", "TT HTC ký", "TT BB hủy", "File ký" };
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int row = 2;
        foreach (var item in res.Items)
        {
            ws.Cells[row, 1].Value = item.CancelMinutesNo;
            ws.Cells[row, 2].Value = item.DlrCtrNo;
            ws.Cells[row, 3].Value = item.DealerCode;
            ws.Cells[row, 4].Value = item.CreateDTime.ToString("yyyy-MM-dd");
            ws.Cells[row, 5].Value = item.DlrApprDTime?.ToString("yyyy-MM-dd");
            ws.Cells[row, 6].Value = item.HTCAppr2DTime?.ToString("yyyy-MM-dd");
            ws.Cells[row, 7].Value = item.DlrSignCcMnStatus;
            ws.Cells[row, 8].Value = item.HTCSignCcMnStatus;
            ws.Cells[row, 9].Value = item.CancelMinutesStatus;
            ws.Cells[row, 10].Value = item.FileName;
            row++;
        }
        return pkg.GetAsByteArray();
    }
}
