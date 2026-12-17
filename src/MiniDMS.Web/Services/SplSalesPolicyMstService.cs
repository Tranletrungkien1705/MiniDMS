using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm SPL_SalesPolicyMst — port 1:1 SPLSalesPolicyMstController.SearchHQ/DL.</summary>
public class SplSalesPolicySearchFilter
{
    public string? SPSRCode { get; set; }
    public string? SPNo { get; set; }
    public string? SPSRType { get; set; }
    public string? FormBusinessSupportCode { get; set; }
    public string? FlagMstValid { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public DateTime? StartDateFrom { get; set; }
    public DateTime? StartDateTo { get; set; }
    public DateTime? EndDateFrom { get; set; }
    public DateTime? EndDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class SplSalesPolicyDetailInputItem
{
    public string ModelCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string? SpecDescription { get; set; }
    public decimal AmountSupport { get; set; }
    public string? YearOfManufacture { get; set; }
    public string? Remark { get; set; }
}

public class SplSalesPolicyDealerDetailInputItem
{
    public string ModelCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public decimal AmountSupport { get; set; }
    public string? YearOfManufacture { get; set; }
    public string? Remark { get; set; }
}

public class SplSalesPolicyCreateReq
{
    public string? SPSRCode { get; set; }
    public string? SPNo { get; set; }
    public string? FilePath { get; set; }
    public string? FileName { get; set; }
    public DateTime StartDate { get; set; } = DateTime.Today;
    public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(1);
    public string SPSRType { get; set; } = SplSalesPolicyConst.PolicyType.Moi;
    public string FormBusinessSupportCode { get; set; } = "HTBL";
    public string? SPSRRoot { get; set; }
    public string? Remark { get; set; }
    public List<SplSalesPolicyDetailInputItem> Details { get; set; } = [];
    public List<SplSalesPolicyDealerDetailInputItem> DealerDetails { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần SPL_SalesPolicyMst (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class SplSalesPolicyUpdateReq
{
    public string? SPNo { get; set; }
    public string? FilePath { get; set; }
    public string? FileName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? FormBusinessSupportCode { get; set; }
    public string? SPSRType { get; set; }
    public string? SPSRRoot { get; set; }
    public string? FlagMstValid { get; set; }
    public string? Remark { get; set; }
    public List<SplSalesPolicyDetailInputItem>? Details { get; set; }
    public List<SplSalesPolicyDealerDetailInputItem>? DealerDetails { get; set; }
}

public interface ISplSalesPolicyMstService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<SplSalesPolicyMst>> SearchAsync(SplSalesPolicySearchFilter filter);
    Task<SplSalesPolicyMst?> GetByIdAsync(int id);
    Task<SplSalesPolicyMst?> GetBySPSRCodeAsync(string spsrCode);
    Task<List<SplSalesPolicyMst>> GetByDealerCodeAsync(string dealerCode);
    Task<SplSalesPolicyMst> CreateHQAsync(SplSalesPolicyCreateReq req, string user);
    Task<SplSalesPolicyMst> UpdateHQAsync(string spsrCode, SplSalesPolicyUpdateReq req, string user);
    Task<SplSalesPolicyMst> UpdateStatusHQAsync(string spsrCode, string flagMstValid, string user);
    Task DeleteHQAsync(string spsrCode, string user);
    Task DeleteDtlHQAsync(string spsrCode, string modelCode, string specCode, string user);
    Task<byte[]> ExportExcelAsync(SplSalesPolicySearchFilter filter);
}

public class SplSalesPolicyMstService(AppDbContext db) : ISplSalesPolicyMstService
{
    static SplSalesPolicyMstService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"SPL-{DateTime.Now:yyyy}-";
        var existing = await db.SplSalesPolicyMsts.AsNoTracking()
            .Where(x => EF.Functions.Like(x.SPSRCode, $"{prefix}%"))
            .Select(x => x.SPSRCode).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D3}";
    }

    public async Task<PagedResult<SplSalesPolicyMst>> SearchAsync(SplSalesPolicySearchFilter f)
    {
        var q = db.SplSalesPolicyMsts.AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.DealerDetails)
            .Where(x => x.FlagActive == "1");

        if (!string.IsNullOrWhiteSpace(f.SPSRCode))
            q = q.Where(x => EF.Functions.Like(x.SPSRCode, $"%{f.SPSRCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.SPNo))
            q = q.Where(x => x.SPNo != null && EF.Functions.Like(x.SPNo, $"%{f.SPNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.SPSRType))
            q = q.Where(x => EF.Functions.Like(x.SPSRType, f.SPSRType.Trim()));
        if (!string.IsNullOrWhiteSpace(f.FormBusinessSupportCode))
        {
            var fbs = f.FormBusinessSupportCode.Trim();
            q = q.Where(x => x.FormBusinessSupportCode == fbs);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagMstValid))
            q = q.Where(x => x.FlagMstValid == f.FlagMstValid.Trim());
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
            q = q.Where(x => x.DealerDetails.Any(d => EF.Functions.Like(d.DealerCode, $"%{f.DealerCode.Trim()}%")));
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.ModelCode == mc));
        }
        if (f.StartDateFrom.HasValue)
            q = q.Where(x => x.StartDate >= f.StartDateFrom.Value.Date);
        if (f.StartDateTo.HasValue)
            q = q.Where(x => x.StartDate <= f.StartDateTo.Value.Date);
        if (f.EndDateFrom.HasValue)
            q = q.Where(x => x.EndDate >= f.EndDateFrom.Value.Date);
        if (f.EndDateTo.HasValue)
            q = q.Where(x => x.EndDate <= f.EndDateTo.Value.Date);

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<SplSalesPolicyMst>(items, total, idx, size);
    }

    public Task<SplSalesPolicyMst?> GetByIdAsync(int id)
        => db.SplSalesPolicyMsts.Include(x => x.Details).Include(x => x.DealerDetails).FirstOrDefaultAsync(x => x.Id == id);

    public Task<SplSalesPolicyMst?> GetBySPSRCodeAsync(string spsrCode)
    {
        var key = (spsrCode ?? "").Trim();
        return db.SplSalesPolicyMsts.Include(x => x.Details).Include(x => x.DealerDetails)
            .FirstOrDefaultAsync(x => EF.Functions.Like(x.SPSRCode, key));
    }

    public Task<List<SplSalesPolicyMst>> GetByDealerCodeAsync(string dealerCode)
    {
        var dl = (dealerCode ?? "").Trim();
        return db.SplSalesPolicyMsts.AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.DealerDetails)
            .Where(x => x.FlagActive == "1" && x.FlagMstValid == SplSalesPolicyConst.ValidFlag.Valid
                && (x.DealerDetails.Count == 0 || x.DealerDetails.Any(d => EF.Functions.Like(d.DealerCode, dl))))
            .OrderByDescending(x => x.StartDate)
            .AsNoTracking().ToListAsync();
    }

    public async Task<SplSalesPolicyMst> CreateHQAsync(SplSalesPolicyCreateReq req, string user)
    {
        var spsrCode = string.IsNullOrWhiteSpace(req.SPSRCode) ? await GetSeqAsync() : req.SPSRCode.Trim().ToUpperInvariant();
        if (spsrCode.Length < 5)
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Create_InvalidSPSRCode", $"Số chính sách '{spsrCode}' phải >= 5 ký tự.");
        if (string.IsNullOrWhiteSpace(req.FormBusinessSupportCode))
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Create_InvalidFormBusinessSupportCode", "Hình thức hỗ trợ (FormBusinessSupportCode) không được trống.");
        var spsrType = (req.SPSRType ?? "").Trim().ToUpperInvariant();
        if (spsrType is not (SplSalesPolicyConst.PolicyType.Moi or SplSalesPolicyConst.PolicyType.GiaHan))
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Create_InvalidSPSRType", $"Loại chính sách '{req.SPSRType}' không hợp lệ (MOI hoặc GIAHAN).");

        if (spsrType == SplSalesPolicyConst.PolicyType.GiaHan)
        {
            if (string.IsNullOrWhiteSpace(req.SPSRRoot))
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Create_InvalidSPSRRoot", "Chính sách GIAHAN bắt buộc nhập chính sách gốc (SPSRRoot).");
            var rootKey = req.SPSRRoot.Trim().ToUpperInvariant();
            if (!await db.SplSalesPolicyMsts.AnyAsync(x => EF.Functions.Like(x.SPSRCode, rootKey)))
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMstCreate_NoExistSPSRRoot", $"Chính sách gốc '{rootKey}' không tồn tại.", 404);
        }

        if (req.EndDate.Date < req.StartDate.Date)
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Create_HQ", "Ngày kết thúc phải >= ngày bắt đầu.");

        if (await db.SplSalesPolicyMsts.AnyAsync(x => EF.Functions.Like(x.SPSRCode, spsrCode)))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_SPLSalesPolicyMstExist", $"Chính sách '{spsrCode}' đã tồn tại.", 409);

        var details = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        var dealerDetails = (req.DealerDetails ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode) && !string.IsNullOrWhiteSpace(d.DealerCode)).ToList();
        if (details.Count == 0 && dealerDetails.Count == 0)
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Create_TableDetailBeBlank", "Phải có ít nhất 1 dòng chi tiết Model/Spec hoặc chi tiết Đại lý.");

        ValidateDetails(details, dealerDetails);

        var now = DateTime.UtcNow;
        var entity = new SplSalesPolicyMst
        {
            SPSRCode = spsrCode,
            SPNo = req.SPNo?.Trim(),
            FilePath = req.FilePath?.Trim(),
            FileName = req.FileName?.Trim(),
            StartDate = req.StartDate.Date,
            EndDate = req.EndDate.Date,
            SPSRType = spsrType,
            FormBusinessSupportCode = req.FormBusinessSupportCode.Trim().ToUpperInvariant(),
            SPSRRoot = req.SPSRRoot?.Trim().ToUpperInvariant(),
            Remark = req.Remark?.Trim(),
            FlagMstValid = SplSalesPolicyConst.ValidFlag.Valid,
            FlagActive = "1",
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = details.Select(d => new SplSalesPolicyMstDetail
            {
                SPSRCode = spsrCode,
                ModelCode = d.ModelCode.Trim().ToUpperInvariant(),
                SpecCode = d.SpecCode.Trim().ToUpperInvariant(),
                SpecDescription = d.SpecDescription?.Trim(),
                AmountSupport = Math.Round(d.AmountSupport, 0),
                YearOfManufacture = d.YearOfManufacture?.Trim(),
                Remark = d.Remark?.Trim(),
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList(),
            DealerDetails = dealerDetails.Select(d => new SplSalesPolicyMstDetailDealer
            {
                SPSRCode = spsrCode,
                ModelCode = d.ModelCode.Trim().ToUpperInvariant(),
                SpecCode = d.SpecCode.Trim().ToUpperInvariant(),
                DealerCode = d.DealerCode.Trim().ToUpperInvariant(),
                AmountSupport = Math.Round(d.AmountSupport, 0),
                YearOfManufacture = d.YearOfManufacture?.Trim(),
                Remark = d.Remark?.Trim(),
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            }).ToList()
        };

        db.SplSalesPolicyMsts.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<SplSalesPolicyMst> UpdateHQAsync(string spsrCode, SplSalesPolicyUpdateReq req, string user)
    {
        var entity = await GetBySPSRCodeAsync(spsrCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_SPLSalesPolicyMstNotFound", $"Không tìm thấy chính sách '{spsrCode}'.", 404);

        if (req.SPNo != null) entity.SPNo = req.SPNo.Trim();
        if (req.FilePath != null) entity.FilePath = req.FilePath.Trim();
        if (req.FileName != null) entity.FileName = req.FileName.Trim();
        if (req.StartDate.HasValue) entity.StartDate = req.StartDate.Value.Date;
        if (req.EndDate.HasValue) entity.EndDate = req.EndDate.Value.Date;
        if (entity.EndDate.Date < entity.StartDate.Date)
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Update_HQ", "Ngày kết thúc phải >= ngày bắt đầu.");
        if (req.FormBusinessSupportCode != null) entity.FormBusinessSupportCode = req.FormBusinessSupportCode.Trim().ToUpperInvariant();
        if (req.SPSRType != null)
        {
            var nextType = req.SPSRType.Trim().ToUpperInvariant();
            if (nextType is not (SplSalesPolicyConst.PolicyType.Moi or SplSalesPolicyConst.PolicyType.GiaHan))
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Create_InvalidSPSRType", $"Loại chính sách '{req.SPSRType}' không hợp lệ.");
            entity.SPSRType = nextType;
        }
        if (req.SPSRRoot != null)
        {
            var rootKey = req.SPSRRoot.Trim().ToUpperInvariant();
            if (!string.IsNullOrEmpty(rootKey) && !await db.SplSalesPolicyMsts.AnyAsync(x => EF.Functions.Like(x.SPSRCode, rootKey)))
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Update_NoExistSPSRRoot", $"Chính sách gốc '{rootKey}' không tồn tại.", 404);
            entity.SPSRRoot = string.IsNullOrEmpty(rootKey) ? null : rootKey;
        }
        if (entity.SPSRType == SplSalesPolicyConst.PolicyType.GiaHan && string.IsNullOrWhiteSpace(entity.SPSRRoot))
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Update_InvalidSPSRRoot", "Chính sách GIAHAN bắt buộc nhập chính sách gốc (SPSRRoot).");
        if (req.FlagMstValid != null)
        {
            var fmv = req.FlagMstValid.Trim();
            if (fmv is not (SplSalesPolicyConst.ValidFlag.Valid or SplSalesPolicyConst.ValidFlag.Invalid))
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Update_InvalidFlagMstValid", $"FlagMstValid '{req.FlagMstValid}' phải là '0' hoặc '1'.");
            entity.FlagMstValid = fmv;
        }
        if (req.Remark != null) entity.Remark = req.Remark.Trim();

        var now = DateTime.UtcNow;
        if (req.Details != null)
        {
            var valid = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
            if (valid.Count == 0 && (req.DealerDetails == null ? entity.DealerDetails.Count == 0 : req.DealerDetails.Count == 0))
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Update_TableDetailBeBlank", "Danh sách chi tiết chính sách không được trống.");
            ValidateDetails(valid, []);
            db.SplSalesPolicyMstDetails.RemoveRange(entity.Details);
            entity.Details.Clear();
            foreach (var d in valid)
            {
                entity.Details.Add(new SplSalesPolicyMstDetail
                {
                    SPSRCode = entity.SPSRCode,
                    ModelCode = d.ModelCode.Trim().ToUpperInvariant(),
                    SpecCode = d.SpecCode.Trim().ToUpperInvariant(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    AmountSupport = Math.Round(d.AmountSupport, 0),
                    YearOfManufacture = d.YearOfManufacture?.Trim(),
                    Remark = d.Remark?.Trim(),
                    CreatedDate = now,
                    CreatedBy = user,
                    LogLUDateTime = now,
                    LogLUBy = user
                });
            }
        }
        if (req.DealerDetails != null)
        {
            var validDl = req.DealerDetails.Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode) && !string.IsNullOrWhiteSpace(d.DealerCode)).ToList();
            ValidateDetails([], validDl);
            db.SplSalesPolicyMstDetailDealers.RemoveRange(entity.DealerDetails);
            entity.DealerDetails.Clear();
            foreach (var d in validDl)
            {
                entity.DealerDetails.Add(new SplSalesPolicyMstDetailDealer
                {
                    SPSRCode = entity.SPSRCode,
                    ModelCode = d.ModelCode.Trim().ToUpperInvariant(),
                    SpecCode = d.SpecCode.Trim().ToUpperInvariant(),
                    DealerCode = d.DealerCode.Trim().ToUpperInvariant(),
                    AmountSupport = Math.Round(d.AmountSupport, 0),
                    YearOfManufacture = d.YearOfManufacture?.Trim(),
                    Remark = d.Remark?.Trim(),
                    CreatedDate = now,
                    CreatedBy = user,
                    LogLUDateTime = now,
                    LogLUBy = user
                });
            }
        }

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<SplSalesPolicyMst> UpdateStatusHQAsync(string spsrCode, string flagMstValid, string user)
    {
        var entity = await GetBySPSRCodeAsync(spsrCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_SPLSalesPolicyMstNotFound", $"Không tìm thấy chính sách '{spsrCode}'.", 404);
        var fmv = (flagMstValid ?? "").Trim();
        if (fmv is not (SplSalesPolicyConst.ValidFlag.Valid or SplSalesPolicyConst.ValidFlag.Invalid))
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Update_InvalidFlagMstValid", $"FlagMstValid '{flagMstValid}' phải là '0' hoặc '1'.");
        entity.FlagMstValid = fmv;
        entity.LogLUDateTime = DateTime.UtcNow;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteHQAsync(string spsrCode, string user)
    {
        var entity = await GetBySPSRCodeAsync(spsrCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_SPLSalesPolicyMstNotFound", $"Không tìm thấy chính sách '{spsrCode}'.", 404);

        // SalesPolicy.cs:5814 — Chặn xóa nếu đã có chính sách GIAHAN tham chiếu hoặc đã gắn đề nghị chiết khấu
        if (await db.SplSalesPolicyMsts.AnyAsync(x => x.SPSRRoot != null && EF.Functions.Like(x.SPSRRoot, entity.SPSRCode)))
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Delete_IsSPSRRootInOtherSPSRCode", $"Chính sách '{entity.SPSRCode}' đã được chọn làm chính sách gốc cho chính sách gia hạn khác.");

        if (await db.PrdPaymentReqDiscounts.AnyAsync(x => EF.Functions.Like(x.SPSRCode, entity.SPSRCode)))
            throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMst_Delete_SalesPolicyExistPaymentReqDiscount", $"Chính sách '{entity.SPSRCode}' đã phát sinh đề nghị thanh toán chiết khấu (PRD).");

        db.SplSalesPolicyMsts.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task DeleteDtlHQAsync(string spsrCode, string modelCode, string specCode, string user)
    {
        var entity = await GetBySPSRCodeAsync(spsrCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_SPLSalesPolicyMstNotFound", $"Không tìm thấy chính sách '{spsrCode}'.", 404);
        var dtl = entity.Details.FirstOrDefault(d =>
            d.ModelCode.Equals(modelCode.Trim(), StringComparison.OrdinalIgnoreCase) &&
            d.SpecCode.Equals(specCode.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_SPLSalesPolicyMstDtlNotFound", $"Không tìm thấy chi tiết '{modelCode}/{specCode}' trong chính sách '{spsrCode}'.", 404);

        db.SplSalesPolicyMstDetails.Remove(dtl);
        entity.LogLUDateTime = DateTime.UtcNow;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(SplSalesPolicySearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("SPL_SalesPolicyMst");
        var headers = new[] { "SPSRCode", "SPNo", "SPSRType", "FormBusinessSupportCode", "StartDate", "EndDate", "FlagMstValid", "ModelCode", "SpecCode", "AmountSupport", "YearOfManufacture", "Remark" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }
        int row = 2;
        foreach (var p in data.Items)
        {
            foreach (var d in p.Details)
            {
                ws.Cells[row, 1].Value = p.SPSRCode;
                ws.Cells[row, 2].Value = p.SPNo;
                ws.Cells[row, 3].Value = p.SPSRType;
                ws.Cells[row, 4].Value = p.FormBusinessSupportCode;
                ws.Cells[row, 5].Value = p.StartDate.ToString("yyyy-MM-dd");
                ws.Cells[row, 6].Value = p.EndDate.ToString("yyyy-MM-dd");
                ws.Cells[row, 7].Value = SplSalesPolicyConst.ValidFlag.Get(p.FlagMstValid);
                ws.Cells[row, 8].Value = d.ModelCode;
                ws.Cells[row, 9].Value = d.SpecCode;
                ws.Cells[row, 10].Value = d.AmountSupport;
                ws.Cells[row, 11].Value = d.YearOfManufacture;
                ws.Cells[row, 12].Value = p.Remark;
                row++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private static void ValidateDetails(List<SplSalesPolicyDetailInputItem> details, List<SplSalesPolicyDealerDetailInputItem> dealerDetails)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in details)
        {
            var key = $"{d.ModelCode.Trim()}|{d.SpecCode.Trim()}";
            if (!seen.Add(key))
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMstCreate_DuplicateKeyDetail", $"Trùng cặp Model|Spec '{key}' trong chi tiết.");
            if (d.AmountSupport < 0)
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMstCreate_InvalidAmountSupport", $"Mức hỗ trợ AmountSupport không được âm ({d.AmountSupport}).");
        }
        var seenDl = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in dealerDetails)
        {
            var key = $"{d.ModelCode.Trim()}|{d.SpecCode.Trim()}|{d.DealerCode.Trim()}";
            if (!seenDl.Add(key))
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMstCreate_DuplicateKeyDetail", $"Trùng cặp Model|Spec|Dealer '{key}'.");
            if (d.AmountSupport < 0)
                throw new CarDomainException("ErridNDMSSales.SPL_SalesPolicyMstCreate_InvalidAmountSupport", $"Mức hỗ trợ đại lý không được âm ({d.AmountSupport}).");
        }
    }
}
