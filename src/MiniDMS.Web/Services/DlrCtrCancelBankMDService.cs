using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DMS40_DlrCtr_CancelBankMD — port 1:1 DlrCtrCancelBankMDController.Search.</summary>
public class DlrCtrCancelBankMDSearchFilter
{
    public string? CancelBankMDNo { get; set; }     // LIKE
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public string? DlrCtrNo { get; set; }           // LIKE
    public string? BankCodeMD { get; set; }         // =
    public string? CancelBankMDStatus { get; set; } // IN
    public string? DealerCode { get; set; }         // =
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrCtrCancelBankMDCreateReq
{
    public string? CancelBankMDNo { get; set; }
    public string DlrCtrNo { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string? BankCodeMD { get; set; }
    public string? MBBankName { get; set; }
    public string? RemarkDlr { get; set; }
}

public interface IDlrCtrCancelBankMDService
{
    Task<PagedResult<Dms40DlrCtrCancelBankMD>> SearchAsync(DlrCtrCancelBankMDSearchFilter filter);
    Task<Dms40DlrCtrCancelBankMD?> GetByIdAsync(int id);
    Task<Dms40DlrCtrCancelBankMD?> GetByNoAsync(string cancelBankMDNo);
    Task<string> GetSeqAsync();
    Task<Dms40DlrCtrCancelBankMD> CreateDLAsync(DlrCtrCancelBankMDCreateReq req, string user);
    Task<Dms40DlrCtrCancelBankMD> BankApproveAsync(string cancelBankMDNo, string? remarkBank, string user);
    Task<Dms40DlrCtrCancelBankMD> BankRejectAsync(string cancelBankMDNo, string? remarkBank, string user);
    Task<Dms40DlrCtrCancelBankMD> ApproveHQAsync(string cancelBankMDNo, string? remarkBank, string user);
    Task<Dms40DlrCtrCancelBankMD> RejectHQAsync(string cancelBankMDNo, string? remarkBank, string user);
    Task DeleteDLAsync(string cancelBankMDNo, string user);
    Task<byte[]> ExportExcelAsync(DlrCtrCancelBankMDSearchFilter filter);
}

public class DlrCtrCancelBankMDService(AppDbContext db) : IDlrCtrCancelBankMDService
{
    static DlrCtrCancelBankMDService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public async Task<PagedResult<Dms40DlrCtrCancelBankMD>> SearchAsync(DlrCtrCancelBankMDSearchFilter f)
    {
        var q = db.Dms40DlrCtrCancelBankMDs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.CancelBankMDNo))
        {
            var pat = $"%{EscapeLike(f.CancelBankMDNo.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.CancelBankMDNo, pat, "\\"));
        }
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime <= f.CreateDTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var pat = $"%{EscapeLike(f.DlrCtrNo.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.DlrCtrNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCodeMD))
        {
            var k = f.BankCodeMD.Trim();
            q = q.Where(x => x.BankCodeMD == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CancelBankMDStatus))
        {
            var statuses = f.CancelBankMDStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.CancelBankMDStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == k);
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<Dms40DlrCtrCancelBankMD>(items, total, idx, size);
    }

    public Task<Dms40DlrCtrCancelBankMD?> GetByIdAsync(int id)
        => db.Dms40DlrCtrCancelBankMDs.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<Dms40DlrCtrCancelBankMD?> GetByNoAsync(string cancelBankMDNo)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        return db.Dms40DlrCtrCancelBankMDs.AsNoTracking().FirstOrDefaultAsync(x => x.CancelBankMDNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}CBMD";
        var existing = await db.Dms40DlrCtrCancelBankMDs.AsNoTracking()
            .Where(x => x.CancelBankMDNo.StartsWith(prefix))
            .Select(x => x.CancelBankMDNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<Dms40DlrCtrCancelBankMD> CreateDLAsync(DlrCtrCancelBankMDCreateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.DlrCtrNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CreateDL_Input_DlrCtrNoIsEmpty", "Số hợp đồng (DlrCtrNo) không được trống.");
        if (string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CreateDL_InvalidInput", "Mã đại lý (DealerCode) không được trống.");

        var code = string.IsNullOrWhiteSpace(req.CancelBankMDNo) ? await GetSeqAsync() : req.CancelBankMDNo.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CreateDL_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không hợp lệ.");
        if (await db.Dms40DlrCtrCancelBankMDs.AnyAsync(x => x.CancelBankMDNo == code))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDExist", $"Yêu cầu hủy NHBL '{code}' đã tồn tại.", 409);

        var dlrCtrNo = req.DlrCtrNo.Trim();
        var ctr = await db.CtDealerContracts.FirstOrDefaultAsync(c => c.DlrCtrNo == dlrCtrNo)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng đại lý '{dlrCtrNo}'.", 404);
        if (ctr.DlrSignStatus != CtDealerContractConst.SignStatus.Approved
            || ctr.HTCSignStatus != CtDealerContractConst.SignStatus.Approved2
            || ctr.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.Signed)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", $"Hợp đồng '{dlrCtrNo}' chưa ký hoàn tất (DlrSign=A, HTCSign=A2, DlrCtrStatus=S).", 409);

        var hasOther = await db.Dms40DlrCtrCancelBankMDs.AnyAsync(x =>
            x.DlrCtrNo == dlrCtrNo
            && x.CancelBankMDNo != code
            && x.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Rejected
            && x.CancelBankMDStatus != "C"
            && x.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Finished);
        if (hasOther)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_ExistCancelBankMD_NotCancel", $"Hợp đồng '{dlrCtrNo}' đã có yêu cầu hủy NHBL chưa kết thúc/từ chối.", 409);

        var hasGuarantee = await db.PmtGuaranteeDetails.AnyAsync(d =>
            d.DlrCtrNo == dlrCtrNo && d.Guarantee != null && d.Guarantee.GuaranteeStatus != CarCarConst.Stage.Cancel);
        if (hasGuarantee)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_ExistGuarantee", $"Hợp đồng '{dlrCtrNo}' đã phát sinh bảo lãnh thanh toán chưa hủy.", 409);

        var hasPayment = await db.PmtPaymentDetails.AnyAsync(d =>
            d.DlrCtrNo == dlrCtrNo && d.Payment != null && d.Payment.PaymentStatus != CarCarConst.Stage.Cancel);
        if (hasPayment)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_ExistGuarantee", $"Hợp đồng '{dlrCtrNo}' đã phát sinh thanh toán chưa hủy.", 409);

        var hasActiveChild = await db.CtDealerContracts.AnyAsync(c =>
            c.DlrCtrNoParent == dlrCtrNo && c.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.Cancel);
        if (hasActiveChild)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_ExistDlrCtrNoChild_NotCancel", $"Hợp đồng '{dlrCtrNo}' đang có hợp đồng điều chỉnh con chưa hủy.", 409);

        var hasMinutes = await db.Dms40DlrCtrCancelMinutes.AnyAsync(x => x.DlrCtrNo == dlrCtrNo && x.CancelMinutesStatus != "C");
        if (hasMinutes)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_ExistCancelMinutesNo_NotCancel", $"Hợp đồng '{dlrCtrNo}' đang có biên bản hủy chưa hủy.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var entity = new Dms40DlrCtrCancelBankMD
            {
                CancelBankMDNo = code,
                DlrCtrNo = dlrCtrNo,
                DealerCode = req.DealerCode.Trim(),
                BankCodeMD = string.IsNullOrWhiteSpace(req.BankCodeMD) ? ctr.BankCodeMD : req.BankCodeMD.Trim(),
                MBBankName = string.IsNullOrWhiteSpace(req.MBBankName) ? ctr.BankNameMD : req.MBBankName.Trim(),
                RemarkDlr = req.RemarkDlr?.Trim(),
                CancelBankMDStatus = DlrCtrCancelBankMDConst.Status.Pending,
                CreateDTime = now,
                CreatedBy = user,
                LUDTime = now,
                LUBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.Dms40DlrCtrCancelBankMDs.Add(entity);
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

    public async Task<Dms40DlrCtrCancelBankMD> BankApproveAsync(string cancelBankMDNo, string? remarkBank, string user)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_ApproveHQ_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không được trống.");
        var entity = await db.Dms40DlrCtrCancelBankMDs.FirstOrDefaultAsync(x => x.CancelBankMDNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDNotFound", $"Không tìm thấy yêu cầu hủy NHBL '{k}'.", 404);
        if (entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_StatusNotMatched", $"Trạng thái '{entity.CancelBankMDStatus}' không hợp lệ để Ngân hàng duyệt giải chấp (yêu cầu P).", 409);

        var now = DateTime.UtcNow;
        entity.CancelBankMDStatus = DlrCtrCancelBankMDConst.Status.Approved;
        if (!string.IsNullOrWhiteSpace(remarkBank)) entity.RemarkBank = remarkBank.Trim();
        entity.ApprovedDTime = now;
        entity.ApprovedBy = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public Task<Dms40DlrCtrCancelBankMD> BankRejectAsync(string cancelBankMDNo, string? remarkBank, string user)
        => RejectHQAsync(cancelBankMDNo, remarkBank, user);

    public async Task<Dms40DlrCtrCancelBankMD> ApproveHQAsync(string cancelBankMDNo, string? remarkBank, string user)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_ApproveHQ_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không được trống.");
        var entity = await db.Dms40DlrCtrCancelBankMDs.FirstOrDefaultAsync(x => x.CancelBankMDNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDNotFound", $"Không tìm thấy yêu cầu hủy NHBL '{k}'.", 404);
        if (entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Pending && entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_StatusNotMatched", $"Trạng thái '{entity.CancelBankMDStatus}' không hợp lệ để duyệt hoàn thành.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.CancelBankMDStatus = DlrCtrCancelBankMDConst.Status.Finished;
            if (!string.IsNullOrWhiteSpace(remarkBank)) entity.RemarkBank = remarkBank.Trim();
            entity.ApprovedDTime = now;
            entity.ApprovedBy = user;
            entity.FinishDTime = now;
            entity.FinishBy = user;
            entity.LUDTime = now;
            entity.LUBy = user;
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;

            // Biz/DMS40.0.34.Contract.cs:15056-15110: Hủy NHBL chỉ gỡ BankCodeMD = null trên HĐĐL và HĐ cha/liên kết, KHÔNG hủy hợp đồng!
            var ctr = await db.CtDealerContracts.FirstOrDefaultAsync(c => c.DlrCtrNo == entity.DlrCtrNo);
            if (ctr != null)
            {
                ctr.BankCodeMD = null;
                ctr.BankNameMD = null;
                ctr.LogLUDateTime = now;
                ctr.LogLUBy = user;

                if (!string.IsNullOrWhiteSpace(ctr.DlrCtrNoParent))
                {
                    var parentCtr = await db.CtDealerContracts.FirstOrDefaultAsync(c => c.DlrCtrNo == ctr.DlrCtrNoParent);
                    if (parentCtr != null)
                    {
                        parentCtr.BankCodeMD = null;
                        parentCtr.BankNameMD = null;
                        parentCtr.LogLUDateTime = now;
                        parentCtr.LogLUBy = user;
                    }
                }
            }
            var childCtrs = await db.CtDealerContracts.Where(c => c.DlrCtrNoParent == entity.DlrCtrNo).ToListAsync();
            foreach (var child in childCtrs)
            {
                child.BankCodeMD = null;
                child.BankNameMD = null;
                child.LogLUDateTime = now;
                child.LogLUBy = user;
            }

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

    public async Task<Dms40DlrCtrCancelBankMD> RejectHQAsync(string cancelBankMDNo, string? remarkBank, string user)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_RejectHQ_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không được trống.");
        var entity = await db.Dms40DlrCtrCancelBankMDs.FirstOrDefaultAsync(x => x.CancelBankMDNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDNotFound", $"Không tìm thấy yêu cầu hủy NHBL '{k}'.", 404);
        if (entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Pending && entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_StatusNotMatched", $"Trạng thái '{entity.CancelBankMDStatus}' không hợp lệ để từ chối.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            entity.CancelBankMDStatus = DlrCtrCancelBankMDConst.Status.Rejected;
            if (!string.IsNullOrWhiteSpace(remarkBank)) entity.RemarkBank = remarkBank.Trim();
            entity.RejectDTime = now;
            entity.RejectBy = user;
            entity.LUDTime = now;
            entity.LUBy = user;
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

    public async Task DeleteDLAsync(string cancelBankMDNo, string user)
    {
        var k = (cancelBankMDNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_DeleteDL_Input_CancelBankMDNoIsEmpty", "Mã hủy NHBL không được trống.");
        var entity = await db.Dms40DlrCtrCancelBankMDs.FirstOrDefaultAsync(x => x.CancelBankMDNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_CheckDB_DlrCtr_CancelBankMDNotFound", $"Không tìm thấy yêu cầu hủy NHBL '{k}'.", 404);
        if (entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Pending && entity.CancelBankMDStatus != DlrCtrCancelBankMDConst.Status.Rejected)
            throw new CarDomainException("ErridNDMSSales.DMS40_DlrCtr_CancelBankMD_Save_InvalidCancelBankMDStatus", $"Chỉ yêu cầu trạng thái P/R mới được xóa (hiện tại: {entity.CancelBankMDStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.Dms40DlrCtrCancelBankMDs.Remove(entity);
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

    public async Task<byte[]> ExportExcelAsync(DlrCtrCancelBankMDSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("CancelBankMD");
        string[] headers = ["Mã hủy NHBL", "Số HĐĐL", "Đại lý", "NH BL", "Trạng thái", "Ngày tạo", "Ghi chú ĐL"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.CancelBankMDNo;
            ws.Cells[r, 2].Value = x.DlrCtrNo;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.BankCodeMD;
            ws.Cells[r, 5].Value = x.CancelBankMDStatus;
            ws.Cells[r, 6].Value = x.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 7].Value = x.RemarkDlr;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
