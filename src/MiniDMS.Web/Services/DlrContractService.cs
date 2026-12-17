using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Dlr_Contract — port 1:1 DlrContractController.Search.</summary>
public class DlrContractSearchFilter
{
    public string? DealerCode { get; set; }        // IN (comma-separated)
    public string? DlrContractNo { get; set; }     // LIKE
    public string? DlrContractNoUser { get; set; } // LIKE
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public string? FullName { get; set; }          // LIKE
    public string? SMCode { get; set; }            // IN (comma-separated)
    public string? ModelCode { get; set; }         // LIKE on Details
    public string? IDCardNo { get; set; }          // LIKE
    public string? FlagDealFinish { get; set; }    // IN
    public string? DlrCtrStatus { get; set; }      // =
    public string? CtrCarId { get; set; }          // = on Cars
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrContractCarInput
{
    public string? CtrCarId { get; set; }
    public string SpecCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string? ModelName { get; set; }
    public string? SpecDescription { get; set; }
    public string ColorCode { get; set; } = "";
    public string? ColorPairVn { get; set; }
    public string? ColorPairEn { get; set; }
    public DateTime? DlvExpectedDate { get; set; }
    public decimal VAT { get; set; } = 10m;
    public decimal UPAfterVAT { get; set; }
}

public class DlrContractCreateReq
{
    public string? DlrContractNo { get; set; }
    public string? DlrContractNoUser { get; set; }
    public string DealerCode { get; set; } = "";
    public string? AreaNameDealer { get; set; }
    public string? SalesGroupType { get; set; }
    public string? SalesType { get; set; }
    public string? FlagBanNgang { get; set; }
    public string? DealerCodeBuyer { get; set; }
    public string? CustomerCode { get; set; }
    public string? FullName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNo { get; set; }
    public string? IDCardNo { get; set; }
    public string? SMCode { get; set; }
    public string? SMName { get; set; }
    public string? PmtType { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public DateTime? ContractDate { get; set; }
    public string? CustomerCode_Driver { get; set; }
    public string? CustomerName_Driver { get; set; }
    public string? DealerSaleCode { get; set; }
    public string? DealerSaleName { get; set; }
    public string? Remark { get; set; }
    public List<DlrContractCarInput> Cars { get; set; } = [];
}

public class DlrContractUpdateReq
{
    public string? DlrContractNoUser { get; set; }
    public string? SalesType { get; set; }
    public string? FullName { get; set; }
    public string? Address { get; set; }
    public string? PhoneNo { get; set; }
    public string? IDCardNo { get; set; }
    public string? SMCode { get; set; }
    public string? SMName { get; set; }
    public string? PmtType { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public DateTime? ContractDate { get; set; }
    public string? DealerSaleCode { get; set; }
    public string? DealerSaleName { get; set; }
    public string? FlagDealFinish { get; set; }
    public string? Remark { get; set; }
    public List<DlrContractCarInput>? Cars { get; set; }
}

public class DlrContractTermsReq
{
    public string? ContractFNo { get; set; }
    public string? Note { get; set; }
    public string? Promotion { get; set; }
    public string? TimePayment { get; set; }
    public string? MethodPayment { get; set; }
    public string? TimeAndAddressDelivery { get; set; }
    public string? TimeOwnerTransfer { get; set; }
    public string? RightAndResponsibilityPartySeller { get; set; }
    public string? RightAndResponsibilityPartyBuyer { get; set; }
    public string? Warrantly { get; set; }
    public string? OtherTerms { get; set; }
    public string? Remark { get; set; }
    public string? DlrDirectorName { get; set; }
    public string? DlrPosition { get; set; }
    public string? DlrNote { get; set; }
    public string? CusAccountBank { get; set; }
}

public interface IDlrContractService
{
    Task<PagedResult<DlrContract>> SearchAsync(DlrContractSearchFilter filter);
    Task<DlrContract?> GetByIdAsync(int id);
    Task<DlrContract?> GetByNoAsync(string dlrContractNo);
    Task<string> GetSeqAsync();
    Task<DlrContract> CreateDLAsync(DlrContractCreateReq req, string user);
    Task<DlrContract> UpdateDLAsync(string dlrContractNo, DlrContractUpdateReq req, string user);
    Task<DlrContract> UpdateTermsAsync(string dlrContractNo, DlrContractTermsReq req, string user);
    Task<DlrContract> ApproveAsync(string dlrContractNo, string user);
    Task<DlrContract> CancelAsync(string dlrContractNo, string user);
    Task DeleteDLAsync(string dlrContractNo, string user);
    Task<byte[]> ExportExcelAsync(DlrContractSearchFilter filter);
}

public class DlrContractService(AppDbContext db) : IDlrContractService
{
    static DlrContractService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public async Task<PagedResult<DlrContract>> SearchAsync(DlrContractSearchFilter f)
    {
        var q = db.DlrContracts.AsNoTracking().Include(x => x.Details).Include(x => x.Cars).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var codes = f.DealerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (codes.Length > 0) q = q.Where(x => codes.Contains(x.DealerCode));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrContractNo))
        {
            var pat = $"%{EscapeLike(f.DlrContractNo.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.DlrContractNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrContractNoUser))
        {
            var pat = $"%{EscapeLike(f.DlrContractNoUser.Trim())}%";
            q = q.Where(x => x.DlrContractNoUser != null && EF.Functions.Like(x.DlrContractNoUser, pat, "\\"));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.FullName))
        {
            var pat = $"%{EscapeLike(f.FullName.Trim())}%";
            q = q.Where(x => x.FullName != null && EF.Functions.Like(x.FullName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.SMCode))
        {
            var codes = f.SMCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (codes.Length > 0) q = q.Where(x => x.SMCode != null && codes.Contains(x.SMCode));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = $"%{EscapeLike(f.ModelCode.Trim())}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.ModelCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.IDCardNo))
        {
            var pat = $"%{EscapeLike(f.IDCardNo.Trim())}%";
            q = q.Where(x => x.IDCardNo != null && EF.Functions.Like(x.IDCardNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagDealFinish))
        {
            var flags = f.FlagDealFinish.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (flags.Length > 0) q = q.Where(x => flags.Contains(x.FlagDealFinish));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrCtrStatus))
        {
            var st = f.DlrCtrStatus.Trim();
            q = q.Where(x => x.DlrCtrStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.CtrCarId))
        {
            var cid = f.CtrCarId.Trim();
            q = q.Where(x => x.Cars.Any(c => c.CtrCarId == cid));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<DlrContract>(items, total, idx, size);
    }

    public Task<DlrContract?> GetByIdAsync(int id)
        => db.DlrContracts.AsNoTracking().Include(x => x.Details).Include(x => x.Cars).FirstOrDefaultAsync(x => x.Id == id);

    public Task<DlrContract?> GetByNoAsync(string dlrContractNo)
    {
        var k = (dlrContractNo ?? "").Trim();
        return db.DlrContracts.AsNoTracking().Include(x => x.Details).Include(x => x.Cars).FirstOrDefaultAsync(x => x.DlrContractNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}HD";
        var existing = await db.DlrContracts.AsNoTracking()
            .Where(x => x.DlrContractNo.StartsWith(prefix))
            .Select(x => x.DlrContractNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<DlrContract> CreateDLAsync(DlrContractCreateReq req, string user)
    {
        var no = string.IsNullOrWhiteSpace(req.DlrContractNo) ? await GetSeqAsync() : req.DlrContractNo.Trim();
        if (no.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_InvalidDlrContractNo", "Số hợp đồng bán lẻ không hợp lệ.");
        if (string.IsNullOrWhiteSpace(req.DlrContractNoUser))
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_InvalidDlrContractNoUser", "Số hợp đồng User (DlrContractNoUser) không được trống.");
        if (string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_DL", "Mã đại lý (DealerCode) không được trống.");
        var ctrDate = (req.ContractDate ?? DateTime.Today).Date;
        if (ctrDate > DateTime.Today)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_InvalidContractDate", "Ngày ký hợp đồng (ContractDate) không được lớn hơn ngày hiện tại.");
        if (await db.DlrContracts.AnyAsync(x => x.DlrContractNo == no))
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CheckDB_ContractExist", $"Hợp đồng bán lẻ '{no}' đã tồn tại.", 409);
        if (req.Cars == null || req.Cars.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_TableDetailBeBlank", "Danh sách xe hợp đồng bán lẻ không được trống.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var master = new DlrContract
            {
                DlrContractNo = no,
                DlrContractNoUser = req.DlrContractNoUser.Trim(),
                DealerCode = req.DealerCode.Trim(),
                AreaNameDealer = req.AreaNameDealer?.Trim(),
                SalesGroupType = req.SalesGroupType?.Trim() ?? "CN",
                SalesType = req.SalesType?.Trim() ?? "BANLE",
                FlagBanNgang = req.FlagBanNgang == CarVinConst.Flag.Active ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive,
                DealerCodeBuyer = req.DealerCodeBuyer?.Trim(),
                CustomerCode = req.CustomerCode?.Trim(),
                FullName = req.FullName?.Trim(),
                Address = req.Address?.Trim(),
                PhoneNo = req.PhoneNo?.Trim(),
                IDCardNo = req.IDCardNo?.Trim(),
                SMCode = req.SMCode?.Trim(),
                SMName = req.SMName?.Trim(),
                PmtType = req.PmtType?.Trim() ?? DlrContractConst.PmtType.TienMat,
                BankCode = req.BankCode?.Trim(),
                BankName = req.BankName?.Trim(),
                ContractDate = ctrDate,
                CreatedDate = now,
                CreateBy = user,
                DlrCtrStatus = DlrContractConst.Status.Pending,
                FlagDealFinish = CarVinConst.Flag.Inactive,
                CustomerCode_Driver = req.CustomerCode_Driver?.Trim(),
                CustomerName_Driver = req.CustomerName_Driver?.Trim(),
                DealerSaleCode = req.DealerSaleCode?.Trim(),
                DealerSaleName = req.DealerSaleName?.Trim(),
                Remark = req.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            };

            BuildCarsAndDetails(master, req.Cars, user, now);
            db.DlrContracts.Add(master);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<DlrContract> UpdateDLAsync(string dlrContractNo, DlrContractUpdateReq req, string user)
    {
        var k = (dlrContractNo ?? "").Trim();
        var master = await db.DlrContracts.Include(x => x.Details).Include(x => x.Cars).FirstOrDefaultAsync(x => x.DlrContractNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CheckDB_ContractNotFound", $"Không tìm thấy hợp đồng bán lẻ '{k}'.", 404);
        if (master.DlrCtrStatus != DlrContractConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CheckDB_DlrCtrStatusNotMatched", $"Chỉ hợp đồng trạng thái P mới được cập nhật (hiện tại: {master.DlrCtrStatus}).");
        if (master.Cars.Any(c => c.FlagCancel == "Y" || c.FlagCancel == "1" || c.FlagDelivery == "Y" || c.FlagDelivery == "1"))
            throw new CarDomainException("ErridNDMSSales.DlrContract_Update_HasCancelledOrDeliveredCar", "Hợp đồng có xe đã hủy hoặc đã giao, không thể sửa.", 409);
        if (req.DlrContractNoUser != null && string.IsNullOrWhiteSpace(req.DlrContractNoUser))
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_InvalidDlrContractNoUser", "Số hợp đồng User (DlrContractNoUser) không được trống.");
        if (req.ContractDate.HasValue && req.ContractDate.Value.Date > DateTime.Today)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_InvalidContractDate", "Ngày ký hợp đồng (ContractDate) không được lớn hơn ngày hiện tại.");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.DlrContractNoUser != null) master.DlrContractNoUser = req.DlrContractNoUser.Trim();
            if (req.SalesType != null) master.SalesType = req.SalesType.Trim();
            if (req.FullName != null) master.FullName = req.FullName.Trim();
            if (req.Address != null) master.Address = req.Address.Trim();
            if (req.PhoneNo != null) master.PhoneNo = req.PhoneNo.Trim();
            if (req.IDCardNo != null) master.IDCardNo = req.IDCardNo.Trim();
            if (req.SMCode != null) master.SMCode = req.SMCode.Trim();
            if (req.SMName != null) master.SMName = req.SMName.Trim();
            if (req.PmtType != null) master.PmtType = req.PmtType.Trim();
            if (req.BankCode != null) master.BankCode = req.BankCode.Trim();
            if (req.BankName != null) master.BankName = req.BankName.Trim();
            if (req.ContractDate.HasValue) master.ContractDate = req.ContractDate.Value.Date;
            if (req.DealerSaleCode != null) master.DealerSaleCode = req.DealerSaleCode.Trim();
            if (req.DealerSaleName != null) master.DealerSaleName = req.DealerSaleName.Trim();
            if (req.FlagDealFinish != null) master.FlagDealFinish = req.FlagDealFinish == CarVinConst.Flag.Active ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive;
            if (req.Remark != null) master.Remark = req.Remark.Trim();

            var now = DateTime.UtcNow;
            if (req.Cars != null)
            {
                if (req.Cars.Count == 0)
                    throw new CarDomainException("ErridNDMSSales.DlrContract_Update_Input_ContractCarTblInvalid", "Danh sách xe hợp đồng không được trống.");
                db.DlrContractCars.RemoveRange(master.Cars);
                db.DlrContractDtls.RemoveRange(master.Details);
                master.Cars.Clear();
                master.Details.Clear();
                BuildCarsAndDetails(master, req.Cars, user, now);
            }

            master.UpdateDTime = now;
            master.UpdateBy = user;
            master.LogLUDateTime = now;
            master.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<DlrContract> UpdateTermsAsync(string dlrContractNo, DlrContractTermsReq req, string user)
    {
        var k = (dlrContractNo ?? "").Trim();
        var master = await db.DlrContracts.Include(x => x.Details).Include(x => x.Cars).FirstOrDefaultAsync(x => x.DlrContractNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CheckDB_ContractNotFound", $"Không tìm thấy hợp đồng '{k}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.ContractFNo != null) master.ContractFNo = req.ContractFNo.Trim();
            if (req.Note != null) master.Note = req.Note.Trim();
            if (req.Promotion != null) master.Promotion = req.Promotion.Trim();
            if (req.TimePayment != null) master.TimePayment = req.TimePayment.Trim();
            if (req.MethodPayment != null) master.MethodPayment = req.MethodPayment.Trim();
            if (req.TimeAndAddressDelivery != null) master.TimeAndAddressDelivery = req.TimeAndAddressDelivery.Trim();
            if (req.TimeOwnerTransfer != null) master.TimeOwnerTransfer = req.TimeOwnerTransfer.Trim();
            if (req.RightAndResponsibilityPartySeller != null) master.RightAndResponsibilityPartySeller = req.RightAndResponsibilityPartySeller.Trim();
            if (req.RightAndResponsibilityPartyBuyer != null) master.RightAndResponsibilityPartyBuyer = req.RightAndResponsibilityPartyBuyer.Trim();
            if (req.Warrantly != null) master.Warrantly = req.Warrantly.Trim();
            if (req.OtherTerms != null) master.OtherTerms = req.OtherTerms.Trim();
            if (req.Remark != null) master.Remark = req.Remark.Trim();
            if (req.DlrDirectorName != null) master.DlrDirectorName = req.DlrDirectorName.Trim();
            if (req.DlrPosition != null) master.DlrPosition = req.DlrPosition.Trim();
            if (req.DlrNote != null) master.DlrNote = req.DlrNote.Trim();
            if (req.CusAccountBank != null) master.CusAccountBank = req.CusAccountBank.Trim();

            var now = DateTime.UtcNow;
            master.LastestFormDateTime = now;
            master.UpdateDTime = now;
            master.UpdateBy = user;
            master.LogLUDateTime = now;
            master.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<DlrContract> ApproveAsync(string dlrContractNo, string user)
    {
        var k = (dlrContractNo ?? "").Trim();
        var master = await db.DlrContracts.Include(x => x.Details).Include(x => x.Cars).FirstOrDefaultAsync(x => x.DlrContractNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CheckDB_ContractNotFound", $"Không tìm thấy hợp đồng '{k}'.", 404);
        if (master.DlrCtrStatus != DlrContractConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_ApproveMulti_InvalidStatus", $"Chỉ hợp đồng trạng thái P mới được duyệt (hiện tại: {master.DlrCtrStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            master.DlrCtrStatus = DlrContractConst.Status.Approved;
            master.ApproveDTime = now;
            master.ApproveBy = user;
            master.LogLUDateTime = now;
            master.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<DlrContract> CancelAsync(string dlrContractNo, string user)
    {
        var k = (dlrContractNo ?? "").Trim();
        var master = await db.DlrContracts.Include(x => x.Details).Include(x => x.Cars).FirstOrDefaultAsync(x => x.DlrContractNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CheckDB_ContractNotFound", $"Không tìm thấy hợp đồng '{k}'.", 404);
        if (master.DlrCtrStatus != DlrContractConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CancelMulti_InvalidStatus", $"Chỉ hợp đồng trạng thái P mới được hủy (hiện tại: {master.DlrCtrStatus}).", 409);
        if (master.FlagDealFinish == CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CancelMulti_InvalidStatus", "Hợp đồng đã hoàn thành giao dịch, không thể hủy.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            master.DlrCtrStatus = DlrContractConst.Status.Cancel;
            master.CancelDTime = now;
            master.CancelBy = user;
            master.LogLUDateTime = now;
            master.LogLUBy = user;
            foreach (var c in master.Cars) { c.FlagCancel = "Y"; c.LogLUDateTime = now; c.LogLUBy = user; }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteDLAsync(string dlrContractNo, string user)
    {
        var k = (dlrContractNo ?? "").Trim();
        var master = await db.DlrContracts.Include(x => x.Details).Include(x => x.Cars).FirstOrDefaultAsync(x => x.DlrContractNo == k)
            ?? throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CheckDB_ContractNotFound", $"Không tìm thấy hợp đồng '{k}'.", 404);
        if (master.DlrCtrStatus != DlrContractConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_CheckDB_DlrCtrStatusNotMatched", $"Chỉ hợp đồng trạng thái P mới được xóa (hiện tại: {master.DlrCtrStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.DlrContracts.Remove(master);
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

    private static void BuildCarsAndDetails(DlrContract master, List<DlrContractCarInput> inputs, string user, DateTime now)
    {
        if (inputs.Count > 100)
            throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_TotalQtyIsMax", "Tổng số lượng xe trong hợp đồng bán lẻ tối đa 100 xe.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int idx = 0;
        foreach (var c in inputs)
        {
            idx++;
            if (string.IsNullOrWhiteSpace(c.SpecCode) || string.IsNullOrWhiteSpace(c.ModelCode) || string.IsNullOrWhiteSpace(c.ColorCode))
                throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_TableDetailBeBlank", "SpecCode, ModelCode và ColorCode của xe không được trống.");
            if (c.VAT < 0)
                throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_DetailVATLessThanZero", "Thuế suất VAT không được âm.");
            if (c.VAT > 100m)
                throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_DetailVATIsNotNumeric", "Thuế suất VAT không được vượt quá 100%.");
            if (c.DlvExpectedDate.HasValue && master.ContractDate.HasValue && c.DlvExpectedDate.Value.Date < master.ContractDate.Value.Date)
                throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_InvalidDetailDlvExpectedDate_ContractDate", "Ngày giao xe dự kiến không được nhỏ hơn ngày ký hợp đồng.");
            if (c.UPAfterVAT < 0)
                throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_DetailUPAfterVATLessThanZero", "Giá bán sau VAT không được âm.");

            var carId = string.IsNullOrWhiteSpace(c.CtrCarId) ? $"{master.DlrContractNo}.{idx:D2}" : c.CtrCarId.Trim();
            if (!seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Dlr_Contract_Create_DuplicateKeyDetail", $"Mã xe '{carId}' bị trùng trong hợp đồng.");

            var upBefore = c.VAT > 0 ? Math.Round(c.UPAfterVAT / (1m + c.VAT / 100m), 0) : c.UPAfterVAT;
            var valVat = c.UPAfterVAT - upBefore;

            master.Cars.Add(new DlrContractCar
            {
                DlrContractNo = master.DlrContractNo,
                CtrCarId = carId,
                SpecCode = c.SpecCode.Trim(),
                ModelCode = c.ModelCode.Trim(),
                ColorCode = c.ColorCode.Trim(),
                ModelName = c.ModelName?.Trim(),
                SpecDescription = c.SpecDescription?.Trim(),
                ColorPairVn = c.ColorPairVn?.Trim(),
                ColorPairEn = c.ColorPairEn?.Trim(),
                DlvExpectedDate = c.DlvExpectedDate,
                VAT = c.VAT,
                UPAfterVAT = c.UPAfterVAT,
                UPBeforeVAT = upBefore,
                ValVAT = valVat,
                FlagCancel = "0",
                FlagDelivery = "0",
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        // Re-aggregate per-VIN cars thành Dlr_ContractDtl theo (ModelCode, SpecCode, ColorCode)
        foreach (var g in master.Cars.GroupBy(x => new { x.ModelCode, x.SpecCode, x.ColorCode }))
        {
            var first = g.First();
            var qty = g.Count();
            var total = g.Sum(x => x.UPAfterVAT);
            master.Details.Add(new DlrContractDtl
            {
                DlrContractNo = master.DlrContractNo,
                ModelCode = g.Key.ModelCode,
                ModelName = first.ModelName,
                SpecCode = g.Key.SpecCode,
                SpecDescription = first.SpecDescription,
                ColorCode = g.Key.ColorCode,
                ColorPairVn = first.ColorPairVn,
                ColorPairEn = first.ColorPairEn,
                Qty = qty,
                DlvExpectedDate = first.DlvExpectedDate,
                UnitPrice = qty > 0 ? Math.Round(total / qty, 0) : 0m,
                TotalPrice = total
            });
        }
    }

    public async Task<byte[]> ExportExcelAsync(DlrContractSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Dlr_Contract");
        string[] headers = ["Số HĐBL", "Số HĐ User", "Đại lý", "Khách hàng", "SĐT", "SL xe", "Tổng tiền", "Trạng thái", "Ngày tạo"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.DlrContractNo;
            ws.Cells[r, 2].Value = x.DlrContractNoUser;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.FullName;
            ws.Cells[r, 5].Value = x.PhoneNo;
            ws.Cells[r, 6].Value = x.Cars.Count;
            ws.Cells[r, 7].Value = x.Cars.Sum(c => c.UPAfterVAT);
            ws.Cells[r, 8].Value = x.DlrCtrStatus;
            ws.Cells[r, 9].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
