using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DMS40_CT_DealerContract — port 1:1 CTDealerContractController.Search.</summary>
public class CtDealerContractSearchFilter
{
    public string? DlrCtrNo { get; set; }
    public string? DealerCode { get; set; }
    public string? CarId { get; set; }
    public string? DlrSignStatus { get; set; }
    public string? HTCSignStatus { get; set; }
    public string? DlrCtrStatus { get; set; }
    public string? BankCodeMD { get; set; }
    public string? FlagDlrCtrAdjust { get; set; }
    public string? DCPType { get; set; }
    public DateTime? ContractDateFrom { get; set; }
    public DateTime? ContractDateTo { get; set; }
    public DateTime? CreateDateFrom { get; set; }
    public DateTime? CreateDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CtDealerContractDetailInputItem
{
    public string CarId { get; set; } = "";
    public string OriginNo { get; set; } = "";
    public string? ProductionYear { get; set; }
    public string? SOCode { get; set; }
    public string? OSOSOType { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? Color_Int_Ext_VN { get; set; }
    public string? Color_Int_Ext_EN { get; set; }
    public decimal UnitPrice { get; set; }
    public string? AssemblyStatus { get; set; }
    public string? NumberOfSeats { get; set; }
    public string? Source { get; set; }
    public string? Remark { get; set; }
}

public class CtDealerContractCreateReq
{
    public string? DlrCtrNo { get; set; }
    public string? DlrCtrNoParent { get; set; }
    public string DealerCode { get; set; } = "";
    public string DCPType { get; set; } = CtDealerContractConst.DcpType.DepositAndGuarantee;
    public DateTime? ContractDate { get; set; }
    public string? Remark { get; set; }
    public List<CtDealerContractDetailInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần CT_DealerContract (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class CtDealerContractUpdateReq
{
    public string? DCPType { get; set; }
    public DateTime? ContractDate { get; set; }
    public string? Remark { get; set; }
    public List<CtDealerContractDetailInputItem>? Details { get; set; }
}

public record CtDealerContractApproveFileReq(string FileName, string? Remark);
public record CtDealerContractBankReq(string BankCodeMD, string? BankNameMD);

public interface ICtDealerContractService
{
    Task<string> GetSeqCTDealerContractAsync();
    Task<string> GetSeqCTDealerContractAdjustAsync(string dlrCtrNoParent);
    Task<PagedResult<CtDealerContract>> SearchAsync(CtDealerContractSearchFilter filter);
    Task<CtDealerContract?> GetByIdAsync(int id);
    Task<CtDealerContract?> GetByDlrCtrNoAsync(string dlrCtrNo);
    Task<CtDealerContract> CreateDLAsync(CtDealerContractCreateReq req, string user);
    Task<CtDealerContract> CreateAdjustHQAsync(CtDealerContractCreateReq req, string user);
    Task<CtDealerContract> UpdateDLAsync(string dlrCtrNo, CtDealerContractUpdateReq req, string user);
    Task<CtDealerContract> UpdateBankCodeDLAsync(string dlrCtrNo, CtDealerContractBankReq req, string user);
    Task<CtDealerContract> ApproveDLAsync(string dlrCtrNo, CtDealerContractApproveFileReq req, string user);
    Task<CtDealerContract> Approve1HQAsync(string dlrCtrNo, string? remark, string user);
    Task<CtDealerContract> Approve2HQAsync(string dlrCtrNo, CtDealerContractApproveFileReq req, string user);
    Task<CtDealerContract> CancelDLAsync(string dlrCtrNo, string? remark, string user);
    Task<CtDealerContract> RejectHQAsync(string dlrCtrNo, string? remark, string user);
    Task DeleteAsync(string dlrCtrNo, string user);
    Task<byte[]> ExportExcelAsync(CtDealerContractSearchFilter filter);
}

public class CtDealerContractService(AppDbContext db) : ICtDealerContractService
{
    static CtDealerContractService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqCTDealerContractAsync()
    {
        var prefix = $"HD-{DateTime.Now:yyMM}-";
        var existing = await db.CtDealerContracts.AsNoTracking()
            .Where(x => EF.Functions.Like(x.DlrCtrNo, $"{prefix}%"))
            .Select(x => x.DlrCtrNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            var tail = no[prefix.Length..].Split('-')[0];
            if (int.TryParse(tail, out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<string> GetSeqCTDealerContractAdjustAsync(string dlrCtrNoParent)
    {
        var parent = (dlrCtrNoParent ?? "").Trim();
        if (string.IsNullOrWhiteSpace(parent))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateAdjustHQ_Input_DlrCtrNoParentIsEmpty", "Số hợp đồng gốc không được để trống.");
        var count = await db.CtDealerContracts.AsNoTracking().CountAsync(x => x.DlrCtrNoParent == parent);
        return $"{parent}-DC{count + 1}";
    }

    public async Task<PagedResult<CtDealerContract>> SearchAsync(CtDealerContractSearchFilter f)
    {
        var q = db.CtDealerContracts.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var pat = $"%{f.DlrCtrNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DlrCtrNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dl = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dl);
        }
        if (!string.IsNullOrWhiteSpace(f.BankCodeMD))
        {
            var bk = f.BankCodeMD.Trim();
            q = q.Where(x => x.BankCodeMD == bk);
        }
        if (!string.IsNullOrWhiteSpace(f.DlrSignStatus))
        {
            var st = f.DlrSignStatus.Trim();
            q = q.Where(x => x.DlrSignStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.HTCSignStatus))
        {
            var st = f.HTCSignStatus.Trim();
            q = q.Where(x => x.HTCSignStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.DlrCtrStatus))
        {
            var st = f.DlrCtrStatus.Trim();
            q = q.Where(x => x.DlrCtrStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagDlrCtrAdjust))
        {
            var flg = f.FlagDlrCtrAdjust.Trim();
            q = q.Where(x => x.FlagDlrCtrAdjust == flg);
        }
        if (!string.IsNullOrWhiteSpace(f.DCPType))
        {
            var dcp = f.DCPType.Trim();
            q = q.Where(x => x.DCPType == dcp);
        }
        if (f.ContractDateFrom.HasValue)
        {
            var d = f.ContractDateFrom.Value.Date;
            q = q.Where(x => x.ContractDate >= d);
        }
        if (f.ContractDateTo.HasValue)
        {
            var d = f.ContractDateTo.Value.Date.AddDays(1);
            q = q.Where(x => x.ContractDate < d);
        }
        if (f.CreateDateFrom.HasValue)
        {
            var d = f.CreateDateFrom.Value.Date;
            q = q.Where(x => x.CreateDTime >= d);
        }
        if (f.CreateDateTo.HasValue)
        {
            var d = f.CreateDateTo.Value.Date.AddDays(1);
            q = q.Where(x => x.CreateDTime < d);
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<CtDealerContract>(items, total, pageIndex, pageSize);
    }

    public Task<CtDealerContract?> GetByIdAsync(int id)
        => db.CtDealerContracts.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<CtDealerContract?> GetByDlrCtrNoAsync(string dlrCtrNo)
    {
        if (string.IsNullOrWhiteSpace(dlrCtrNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_GetByDlrCtrNo_DlrCtrNoIsEmpty", "Số hợp đồng DlrCtrNo không được để trống.");
        var key = dlrCtrNo.Trim();
        return db.CtDealerContracts.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
    }

    public async Task<CtDealerContract> CreateDLAsync(CtDealerContractCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateDL_InvalidInput", "Dữ liệu đầu vào hợp đồng không hợp lệ.");

        var dlrCtrNo = (req.DlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dlrCtrNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateDL_Input_DlrCtrNoIsEmpty", "Số hợp đồng DlrCtrNo không được để trống.");

        var dcpType = (req.DCPType ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dcpType))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateDL_Input_InvalidDCPType", "Phương thức thanh toán DCPType không được để trống.");

        if (string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateDL_InvalidInput", "Mã đại lý DealerCode không được để trống.");

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Save_Input_DMS40_CT_DealerContractDetailTblNotFound", "Bảng chi tiết hợp đồng không được để trống.");

        if (await db.CtDealerContracts.AnyAsync(x => x.DlrCtrNo == dlrCtrNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateDL_DlrCtrNoExisted", $"Số hợp đồng '{dlrCtrNo}' đã tồn tại.", 409);

        var now = DateTime.Now;
        var details = await BuildDetailsAsync(dlrCtrNo, req.Details, isAdjust: false, user, now);
        var (depPct, grtPct, grtDays, depEndDays, grtEndDays, dutyPct) = ResolvePaymentTerms(dcpType);

        var entity = new CtDealerContract
        {
            DlrCtrNo = dlrCtrNo,
            DCPType = dcpType,
            DealerCode = req.DealerCode.Trim(),
            ContractDate = req.ContractDate ?? now.Date,
            TotalAmount = details.Sum(x => x.TotalMoney),
            FlagDlrCtrAdjust = "0",
            DlrSignStatus = CtDealerContractConst.SignStatus.Pending,
            HTCSignStatus = CtDealerContractConst.SignStatus.Pending,
            DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.NotSign,
            DepositPercent = depPct,
            GuaranteePercent = grtPct,
            GuaranteeDays = grtDays,
            DepositDutyEndDays = depEndDays,
            GuaranteeEndDays = grtEndDays,
            DutyCompletePercent = dutyPct,
            Remark = req.Remark?.Trim(),
            CreateDTime = now,
            CreateBy = user,
            LUDTime = now,
            LUBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = details
        };

        db.CtDealerContracts.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CtDealerContract> CreateAdjustHQAsync(CtDealerContractCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateAdjustHQ_InvalidInput", "Dữ liệu tạo hợp đồng điều chỉnh không hợp lệ.");

        var dlrCtrNo = (req.DlrCtrNo ?? "").Trim();
        var parentNo = (req.DlrCtrNoParent ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dlrCtrNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateAdjustHQ_Input_DlrCtrNoIsEmpty", "Số hợp đồng điều chỉnh không được để trống.");
        if (string.IsNullOrWhiteSpace(parentNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateAdjustHQ_Input_DlrCtrNoParentIsEmpty", "Số hợp đồng gốc (DlrCtrNoParent) không được để trống.");

        var parent = await db.CtDealerContracts.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == parentNo);
        if (parent == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng gốc '{parentNo}'.", 404);
        if (parent.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.Signed)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", $"Hợp đồng gốc '{parentNo}' có trạng thái '{parent.DlrCtrStatus}', yêu cầu S để tạo điều chỉnh.", 409);

        if (await db.CtDealerContracts.AnyAsync(x => x.DlrCtrNo == dlrCtrNo))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateAdjustHQ_DlrCtrNoExisted", $"Số hợp đồng điều chỉnh '{dlrCtrNo}' đã tồn tại.", 409);

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_SaveAdjust_Input_DMS40_CT_DealerContractDetailTblNotFound", "Chi tiết hợp đồng điều chỉnh không được để trống.");

        var now = DateTime.Now;
        var details = await BuildDetailsAsync(dlrCtrNo, req.Details, isAdjust: true, user, now);
        var dcpType = string.IsNullOrWhiteSpace(req.DCPType) ? parent.DCPType : req.DCPType.Trim();
        var (depPct, grtPct, grtDays, depEndDays, grtEndDays, dutyPct) = ResolvePaymentTerms(dcpType);

        var entity = new CtDealerContract
        {
            DlrCtrNo = dlrCtrNo,
            DlrCtrNoParent = parent.DlrCtrNo,
            DCPType = dcpType,
            DealerCode = string.IsNullOrWhiteSpace(req.DealerCode) ? parent.DealerCode : req.DealerCode.Trim(),
            BankCodeMD = parent.BankCodeMD,
            BankNameMD = parent.BankNameMD,
            ContractDate = req.ContractDate ?? now.Date,
            TotalAmount = details.Sum(x => x.TotalMoney),
            FlagDlrCtrAdjust = "1",
            DlrSignStatus = CtDealerContractConst.SignStatus.Pending,
            HTCSignStatus = CtDealerContractConst.SignStatus.Pending,
            DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.NotSign,
            DepositPercent = depPct,
            GuaranteePercent = grtPct,
            GuaranteeDays = grtDays,
            DepositDutyEndDays = depEndDays,
            GuaranteeEndDays = grtEndDays,
            DutyCompletePercent = dutyPct,
            Remark = req.Remark?.Trim(),
            CreateDTime = now,
            CreateBy = user,
            LUDTime = now,
            LUBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = details
        };

        db.CtDealerContracts.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CtDealerContract> UpdateDLAsync(string dlrCtrNo, CtDealerContractUpdateReq req, string user)
    {
        var key = (dlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_UpdateDL_Input_DlrCtrNoIsEmpty", "Số hợp đồng DlrCtrNo không được để trống.");

        var entity = await db.CtDealerContracts.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_UpdateDL_DlrCtrNoNotExisted", $"Không tìm thấy hợp đồng '{key}'.", 404);

        if (entity.DlrSignStatus != CtDealerContractConst.SignStatus.Pending || entity.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Save_InvalidDlrSignStatus", $"Hợp đồng '{key}' đang ở trạng thái DlrSignStatus='{entity.DlrSignStatus}', DlrCtrStatus='{entity.DlrCtrStatus}', không được phép sửa.", 409);

        var now = DateTime.Now;
        if (!string.IsNullOrWhiteSpace(req.DCPType))
        {
            entity.DCPType = req.DCPType.Trim();
            var (depPct, grtPct, grtDays, depEndDays, grtEndDays, dutyPct) = ResolvePaymentTerms(entity.DCPType);
            entity.DepositPercent = depPct;
            entity.GuaranteePercent = grtPct;
            entity.GuaranteeDays = grtDays;
            entity.DepositDutyEndDays = depEndDays;
            entity.GuaranteeEndDays = grtEndDays;
            entity.DutyCompletePercent = dutyPct;
        }
        entity.ContractDate = req.ContractDate ?? entity.ContractDate;
        entity.Remark = req.Remark ?? entity.Remark;

        if (req.Details != null)
        {
            if (req.Details.Count == 0)
                throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Save_Input_DMS40_CT_DealerContractDetailTblNotFound", "Chi tiết hợp đồng không được để trống.");
            db.CtDealerContractDetails.RemoveRange(entity.Details);
            entity.Details = await BuildDetailsAsync(entity.DlrCtrNo, req.Details, entity.FlagDlrCtrAdjust == "1", user, now);
            entity.TotalAmount = entity.Details.Sum(x => x.TotalMoney);
        }

        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CtDealerContract> UpdateBankCodeDLAsync(string dlrCtrNo, CtDealerContractBankReq req, string user)
    {
        var key = (dlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_UpdateBankCode_Input_DlrCtrNoIsEmpty", "Số hợp đồng DlrCtrNo không được để trống.");
        if (req == null || string.IsNullOrWhiteSpace(req.BankCodeMD))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_UpdateBankCode_Input_BankCodeMDIsEmpty", "Mã ngân hàng bảo lãnh BankCodeMD không được để trống.");

        var entity = await db.CtDealerContracts.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng '{key}'.", 404);

        if (entity.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.Signed)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", $"Hợp đồng '{key}' phải ở trạng thái Đã ký (S) mới gán được ngân hàng bảo lãnh.", 409);

        if (!string.IsNullOrWhiteSpace(entity.BankCodeMD))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Update_InvalidExistBankCodeMD", $"Hợp đồng '{key}' đã gán ngân hàng '{entity.BankCodeMD}'.", 409);

        if (entity.DCPType == CtDealerContractConst.DcpType.Full100)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_UpdateBankCodeMD_InvalidDCPType100", "Không được gán ngân hàng bảo lãnh cho hợp đồng thanh toán 100%.", 409);

        var now = DateTime.Now;
        entity.BankCodeMD = req.BankCodeMD.Trim();
        entity.BankNameMD = req.BankNameMD?.Trim() ?? entity.BankCodeMD;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CtDealerContract> ApproveDLAsync(string dlrCtrNo, CtDealerContractApproveFileReq req, string user)
    {
        var key = (dlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_ApproveDL_Input_DlrCtrNoIsEmpty", "Số hợp đồng không được để trống.");

        var entity = await db.CtDealerContracts.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng '{key}'.", 404);

        if (entity.DlrSignStatus != CtDealerContractConst.SignStatus.Pending || entity.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", $"Hợp đồng '{key}' không ở trạng thái chờ đại lý ký (P/NS).", 409);

        var fileName = (req?.FileName ?? "").Trim();
        ValidatePdfFileName(fileName,
            "ErridNDMSSales.DMS40_CT_DealerContract_DlrApprove_Input_FileNameIsEmpty",
            "ErridNDMSSales.DMS40_CT_DealerContract_DlrApprove_Input_InvalidFileType",
            "ErridNDMSSales.DMS40_CT_DealerContract_DlrApprove_Input_InvalidFileName");

        var now = DateTime.Now;
        entity.FileName = fileName;
        entity.FilePath = $"/files/contracts/{fileName}";
        entity.FileUrl = $"/files/contracts/{fileName}";
        if (!string.IsNullOrWhiteSpace(req?.Remark)) entity.Remark = req.Remark.Trim();
        entity.DlrSignStatus = CtDealerContractConst.SignStatus.Approved;
        entity.DlrApprDTime = now;
        entity.DlrApprBy = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CtDealerContract> Approve1HQAsync(string dlrCtrNo, string? remark, string user)
    {
        var key = (dlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Approve1HQ_Input_DlrCtrNoIsEmpty", "Số hợp đồng không được để trống.");

        var entity = await db.CtDealerContracts.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng '{key}'.", 404);

        if (entity.DlrSignStatus != CtDealerContractConst.SignStatus.Approved || entity.HTCSignStatus != CtDealerContractConst.SignStatus.Pending || entity.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", $"Hợp đồng '{key}' phải được Đại lý ký (A) và HTC chưa duyệt (P).", 409);

        var now = DateTime.Now;
        if (!string.IsNullOrWhiteSpace(remark)) entity.Remark = remark.Trim();
        entity.HTCSignStatus = CtDealerContractConst.SignStatus.Approved1;
        entity.HTCAppr1DTime = now;
        entity.HTCAppr1By = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CtDealerContract> Approve2HQAsync(string dlrCtrNo, CtDealerContractApproveFileReq req, string user)
    {
        var key = (dlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Approve2HQ_Input_DlrCtrNoIsEmpty", "Số hợp đồng không được để trống.");

        var entity = await db.CtDealerContracts.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng '{key}'.", 404);

        if (entity.DlrSignStatus != CtDealerContractConst.SignStatus.Approved || entity.HTCSignStatus != CtDealerContractConst.SignStatus.Approved1 || entity.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", $"Hợp đồng '{key}' phải ở trạng thái HTC đã duyệt cấp 1 (A1).", 409);

        var fileName = (req?.FileName ?? "").Trim();
        ValidatePdfFileName(fileName,
            "ErridNDMSSales.DMS40_CT_DealerContract_HTCApprove2_Input_FileNameIsEmpty",
            "ErridNDMSSales.DMS40_CT_DealerContract_HTCApprove2_Input_InvalidFileType",
            "ErridNDMSSales.DMS40_CT_DealerContract_HTCApprove2_Input_InvalidFileName");

        var now = DateTime.Now;
        entity.FileName = fileName;
        entity.FilePath = $"/files/contracts/{fileName}";
        entity.FileUrl = $"/files/contracts/{fileName}";
        if (!string.IsNullOrWhiteSpace(req?.Remark)) entity.Remark = req.Remark.Trim();
        entity.HTCSignStatus = CtDealerContractConst.SignStatus.Approved2;
        entity.DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Signed;
        entity.HTCAppr2DTime = now;
        entity.HTCAppr2By = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.DlrCtrStatusDtl = CtDealerContractConst.DlrCtrStatus.Signed;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
            var car = await db.CarCars.FirstOrDefaultAsync(c => c.CarId == d.CarId);
            if (car != null)
            {
                car.DlrCtrNo = entity.DlrCtrNo;
                car.LogLUDateTime = now;
                car.LogLUBy = user;
            }
        }

        if (entity.FlagDlrCtrAdjust == "1" && !string.IsNullOrWhiteSpace(entity.DlrCtrNoParent))
        {
            var parent = await db.CtDealerContracts.FirstOrDefaultAsync(x => x.DlrCtrNo == entity.DlrCtrNoParent);
            if (parent != null)
            {
                parent.DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Adjusted;
                parent.LogLUDateTime = now;
                parent.LogLUBy = user;
            }
        }

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CtDealerContract> CancelDLAsync(string dlrCtrNo, string? remark, string user)
    {
        var key = (dlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CancelDL_DlrCtrNoIsEmpty", "Số hợp đồng không được để trống.");

        var entity = await db.CtDealerContracts.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng '{key}'.", 404);

        if (entity.DlrSignStatus != CtDealerContractConst.SignStatus.Approved || entity.HTCSignStatus != CtDealerContractConst.SignStatus.Pending || entity.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", $"Hợp đồng '{key}' không thể hủy phía đại lý ở trạng thái hiện tại (yêu cầu DlrSign=A, HTCSign=P, Status=NS).", 409);

        var now = DateTime.Now;
        entity.DlrSignStatus = CtDealerContractConst.SignStatus.Cancel;
        entity.DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Cancel;
        if (!string.IsNullOrWhiteSpace(remark)) entity.Remark = remark.Trim();
        entity.CancelDTime = now;
        entity.CancelBy = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        foreach (var d in entity.Details)
        {
            d.DlrCtrStatusDtl = CtDealerContractConst.DlrCtrStatus.Cancel;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CtDealerContract> RejectHQAsync(string dlrCtrNo, string? remark, string user)
    {
        var key = (dlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_RejectHQ_DlrCtrNoIsEmpty", "Số hợp đồng không được để trống.");

        var entity = await db.CtDealerContracts.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng '{key}'.", 404);

        if (entity.DlrSignStatus != CtDealerContractConst.SignStatus.Approved || entity.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_StatusNotMatched", $"Hợp đồng '{key}' chưa được ĐL ký (DlrSign=A) hoặc đã ký/hủy ({entity.DlrCtrStatus}), không thể từ chối.", 409);

        var now = DateTime.Now;
        entity.HTCSignStatus = CtDealerContractConst.SignStatus.Rejected;
        entity.DlrCtrStatus = CtDealerContractConst.DlrCtrStatus.Cancel;
        if (!string.IsNullOrWhiteSpace(remark)) entity.Remark = remark.Trim();
        entity.RejectDTime = now;
        entity.RejectBy = user;
        entity.LUDTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        foreach (var d in entity.Details)
        {
            d.DlrCtrStatusDtl = CtDealerContractConst.DlrCtrStatus.Cancel;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(string dlrCtrNo, string user)
    {
        var key = (dlrCtrNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Delete_Input_DlrCtrNoIsEmpty", "Số hợp đồng không được để trống.");

        var entity = await db.CtDealerContracts.Include(x => x.Details).FirstOrDefaultAsync(x => x.DlrCtrNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckDB_CT_DealerContractNotFound", $"Không tìm thấy hợp đồng '{key}'.", 404);

        if (entity.DlrSignStatus != CtDealerContractConst.SignStatus.Pending || entity.DlrCtrStatus != CtDealerContractConst.DlrCtrStatus.NotSign)
            throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_Save_InvalidDlrSignStatus", $"Chỉ được xóa hợp đồng chưa ký (P/NS).", 409);

        db.CtDealerContracts.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CtDealerContractSearchFilter filter)
    {
        var res = await SearchAsync(new CtDealerContractSearchFilter
        {
            DlrCtrNo = filter.DlrCtrNo,
            DealerCode = filter.DealerCode,
            CarId = filter.CarId,
            DlrSignStatus = filter.DlrSignStatus,
            HTCSignStatus = filter.HTCSignStatus,
            DlrCtrStatus = filter.DlrCtrStatus,
            BankCodeMD = filter.BankCodeMD,
            FlagDlrCtrAdjust = filter.FlagDlrCtrAdjust,
            DCPType = filter.DCPType,
            ContractDateFrom = filter.ContractDateFrom,
            ContractDateTo = filter.ContractDateTo,
            PageIndex = 0,
            PageSize = 200
        });

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("CT_DealerContract");
        string[] headers = ["STT", "DlrCtrNo", "DealerCode", "DCPType", "BankCodeMD", "ContractDate", "DlrSignStatus", "HTCSignStatus", "DlrCtrStatus", "CarId", "ModelCode", "SpecCode", "ColorCode", "OriginNo", "UnitPrice", "TotalMoney"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2, stt = 0;
        foreach (var h in res.Items)
        {
            foreach (var d in h.Details)
            {
                stt++;
                ws.Cells[r, 1].Value = stt;
                ws.Cells[r, 2].Value = h.DlrCtrNo;
                ws.Cells[r, 3].Value = h.DealerCode;
                ws.Cells[r, 4].Value = h.DCPType;
                ws.Cells[r, 5].Value = h.BankCodeMD;
                ws.Cells[r, 6].Value = h.ContractDate?.ToString("yyyy-MM-dd");
                ws.Cells[r, 7].Value = h.DlrSignStatus;
                ws.Cells[r, 8].Value = h.HTCSignStatus;
                ws.Cells[r, 9].Value = h.DlrCtrStatus;
                ws.Cells[r, 10].Value = d.CarId;
                ws.Cells[r, 11].Value = d.ModelCode;
                ws.Cells[r, 12].Value = d.SpecCode;
                ws.Cells[r, 13].Value = d.ColorCode;
                ws.Cells[r, 14].Value = d.OriginNo;
                ws.Cells[r, 15].Value = d.UnitPrice;
                ws.Cells[r, 16].Value = d.TotalMoney;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private async Task<List<CtDealerContractDetail>> BuildDetailsAsync(string dlrCtrNo, List<CtDealerContractDetailInputItem> items, bool isAdjust, string user, DateTime now)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var list = new List<CtDealerContractDetail>();
        foreach (var item in items)
        {
            var carId = (item.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId) || !seen.Add(carId))
                throw new CarDomainException(
                    isAdjust ? "ErridNDMSSales.DMS40_CT_DealerContract_CreateAdjustHQ_Input_Detail_CarIdIsEmpty" : "ErridNDMSSales.DMS40_CT_DealerContract_CreateDL_Input_Detail_CarIdIsEmpty",
                    $"CarId '{carId}' trống hoặc trùng lặp trong hợp đồng.");

            if (string.IsNullOrWhiteSpace(item.OriginNo))
                throw new CarDomainException(
                    isAdjust ? "ErridNDMSSales.DMS40_CT_DealerContract_CreateAdjustHQ_Input_Detail_OriginNoEmpty" : "ErridNDMSSales.DMS40_CT_DealerContract_CreateDL_Input_Detail_OriginNoIsEmpty",
                    $"OriginNo của xe '{carId}' không được để trống.");

            if (isAdjust && string.IsNullOrWhiteSpace(item.ProductionYear))
                throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CreateAdjustHQ_Input_Detail_ProductionYearEmpty", $"ProductionYear của xe '{carId}' không được để trống khi điều chỉnh.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.CarId == carId);
            if (!isAdjust)
            {
                var usedInActive = await db.CtDealerContractDetails.AsNoTracking()
                    .AnyAsync(d => d.CarId == carId && d.DlrCtrNo != dlrCtrNo && d.Contract != null
                        && (d.Contract.DlrCtrStatus == CtDealerContractConst.DlrCtrStatus.NotSign || d.Contract.DlrCtrStatus == CtDealerContractConst.DlrCtrStatus.Signed));
                if (usedInActive)
                    throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_CheckCar_Input_ExistContractInvalidStatus", $"Xe '{carId}' đã thuộc hợp đồng khác đang hiệu lực (NS/S).", 409);
            }
            if (isAdjust && car != null && car.FlagActive == CarVinConst.Flag.Inactive)
                throw new CarDomainException("ErridNDMSSales.DMS40_CT_DealerContract_SaveAdjust_CarCancelled", $"Xe '{carId}' đã bị hủy (FlagActive=0), không được tạo hợp đồng điều chỉnh.", 409);

            var unitPrice = item.UnitPrice > 0 ? item.UnitPrice : (car?.UnitPriceActual ?? 0m);
            list.Add(new CtDealerContractDetail
            {
                DlrCtrNo = dlrCtrNo,
                CarId = carId,
                SOCode = item.SOCode?.Trim() ?? car?.SOCode,
                OSOSOType = item.OSOSOType?.Trim(),
                ModelCode = item.ModelCode?.Trim() ?? car?.ModelCode,
                ModelName = item.ModelName?.Trim(),
                SpecCode = item.SpecCode?.Trim() ?? car?.SpecCode,
                SpecDescription = item.SpecDescription?.Trim() ?? car?.SpecDescription,
                ColorCode = item.ColorCode?.Trim() ?? car?.ColorCode,
                Color_Int_Ext_VN = item.Color_Int_Ext_VN?.Trim(),
                Color_Int_Ext_EN = item.Color_Int_Ext_EN?.Trim(),
                OriginNo = item.OriginNo.Trim(),
                ProductionYear = item.ProductionYear?.Trim(),
                UnitPrice = unitPrice,
                UnitPriceActual = unitPrice,
                AssemblyStatus = item.AssemblyStatus?.Trim() ?? car?.AssemblyStatus,
                NumberOfSeats = item.NumberOfSeats?.Trim(),
                Source = item.Source?.Trim(),
                Quantity = 1,
                TotalMoney = unitPrice,
                DlrCtrStatusDtl = CtDealerContractConst.DlrCtrStatus.NotSign,
                Remark = item.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
        return list;
    }

    private static (decimal depPct, decimal grtPct, int grtDays, int depEndDays, int grtEndDays, decimal dutyPct) ResolvePaymentTerms(string dcpType)
        => dcpType.Equals(CtDealerContractConst.DcpType.Full100, StringComparison.OrdinalIgnoreCase)
            ? (100m, 0m, 0, 5, 0, 100m)
            : dcpType.Equals(CtDealerContractConst.DcpType.Guarantee, StringComparison.OrdinalIgnoreCase)
                ? (0m, 100m, 30, 0, 15, 100m)
                : (20m, 80m, 30, 7, 15, 100m);

    private static void ValidatePdfFileName(string fileName, string emptyErr, string typeErr, string nameErr)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            throw new CarDomainException(emptyErr, "Tên file hợp đồng PDF đã ký số không được để trống.");
        if (!Path.GetExtension(fileName).Equals(".PDF", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException(typeErr, $"File '{fileName}' phải có định dạng .pdf.");
        if (Path.GetFileNameWithoutExtension(fileName).Length < 5)
            throw new CarDomainException(nameErr, $"Tên file '{fileName}' không hợp lệ.");
    }
}
