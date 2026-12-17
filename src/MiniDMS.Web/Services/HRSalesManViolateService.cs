using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm HR_SalesManViolate — port 1:1 HRSalesManViolateController.SearchHQ / SearchDL.</summary>
public class HRSalesManViolateSearchFilter
{
    public string? SMHyundaiCode { get; set; } // ==
    public string? SMName { get; set; } // LIKE
    public string? IdentityCardNo { get; set; } // ==
    public string? SMPhoneNo { get; set; } // ==
    public string? DealerCode { get; set; } // ==
    public int? ViolateNumber { get; set; } // ==
    public string? ViolateTypeId { get; set; } // ==
    public DateTime? ViolateDateStart { get; set; } // >=
    public DateTime? ViolateDateEnd { get; set; } // <=
    public DateTime? ViolateDateEndFrom { get; set; } // >=
    public DateTime? ViolateDateEndTo { get; set; } // <=
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class HRSalesManViolateCreateReq
{
    public string SMCode { get; set; } = "";
    public string SMHyundaiCode { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string ViolateTypeId { get; set; } = HRSalesManViolateConst.ViolateType.TamThoi;
    public DateTime? ViolateDateStart { get; set; }
    public DateTime? ViolateDateEnd { get; set; }
    public string? Remark { get; set; }
}

public class HRSalesManViolateUpdateReq
{
    public DateTime? ViolateDateStart { get; set; }
    public DateTime? ViolateDateEnd { get; set; }
    public string? Remark { get; set; }
}

public interface IHRSalesManViolateService
{
    Task<PagedResult<HRSalesManViolate>> SearchAsync(HRSalesManViolateSearchFilter filter);
    Task<HRSalesManViolate?> GetByIdAsync(int id);
    Task<HRSalesManViolate?> GetByKeyAsync(string smCode, int violateNumber);
    Task<MstSalesMan?> GetSalesManByHyundaiCodeAsync(string smHyundaiCode);
    Task<HRSalesManViolate> CreateHQAsync(HRSalesManViolateCreateReq req, string user);
    Task<HRSalesManViolate> UpdateHQAsync(string smCode, int violateNumber, HRSalesManViolateUpdateReq req, string user);
    Task<byte[]> ExportExcelAsync(HRSalesManViolateSearchFilter filter);
}

public class HRSalesManViolateService(AppDbContext db) : IHRSalesManViolateService
{
    static HRSalesManViolateService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<PagedResult<HRSalesManViolate>> SearchAsync(HRSalesManViolateSearchFilter f)
    {
        var q = db.HRSalesManViolates.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.SMHyundaiCode))
        {
            var code = f.SMHyundaiCode.Trim();
            q = q.Where(x => x.SMHyundaiCode == code);
        }
        if (!string.IsNullOrWhiteSpace(f.SMName))
        {
            var pat = LikePat(f.SMName);
            q = q.Where(x => x.SMName != null && EF.Functions.Like(x.SMName, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.IdentityCardNo))
        {
            var idNo = f.IdentityCardNo.Trim();
            q = q.Where(x => x.IdentityCardNo == idNo);
        }
        if (!string.IsNullOrWhiteSpace(f.SMPhoneNo))
        {
            var phone = f.SMPhoneNo.Trim();
            q = q.Where(x => x.SMPhoneNo == phone);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (f.ViolateNumber.HasValue)
            q = q.Where(x => x.ViolateNumber == f.ViolateNumber.Value);
        if (!string.IsNullOrWhiteSpace(f.ViolateTypeId))
        {
            var vt = f.ViolateTypeId.Trim();
            q = q.Where(x => x.ViolateTypeId == vt);
        }
        if (f.ViolateDateStart.HasValue)
            q = q.Where(x => x.ViolateDateStart >= f.ViolateDateStart.Value.Date);
        if (f.ViolateDateEnd.HasValue)
            q = q.Where(x => x.ViolateDateEnd != null && x.ViolateDateEnd <= f.ViolateDateEnd.Value.Date);
        if (f.ViolateDateEndFrom.HasValue)
            q = q.Where(x => x.ViolateDateEnd != null && x.ViolateDateEnd >= f.ViolateDateEndFrom.Value.Date);
        if (f.ViolateDateEndTo.HasValue)
            q = q.Where(x => x.ViolateDateEnd != null && x.ViolateDateEnd <= f.ViolateDateEndTo.Value.Date);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .AsNoTracking().ToListAsync();
        return new PagedResult<HRSalesManViolate>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<HRSalesManViolate?> GetByIdAsync(int id)
        => await db.HRSalesManViolates.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<HRSalesManViolate?> GetByKeyAsync(string smCode, int violateNumber)
    {
        var code = smCode.Trim();
        return await db.HRSalesManViolates.AsNoTracking().FirstOrDefaultAsync(x => x.SMCode == code && x.ViolateNumber == violateNumber);
    }

    public async Task<MstSalesMan?> GetSalesManByHyundaiCodeAsync(string smHyundaiCode)
    {
        if (string.IsNullOrWhiteSpace(smHyundaiCode))
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateGetBySMHyundaiCode_SMHyundaiCodeNullOrEmpty", "Mã NV Hyundai không được rỗng.");

        var code = smHyundaiCode.Trim();
        var sm = await db.MstSalesMen.AsNoTracking().FirstOrDefaultAsync(x => x.SMHyundaiCode == code);
        if (sm == null)
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateGetBySMHyundaiCode_SMHyundaiCodeNotFound", $"Không tìm thấy nhân viên '{code}'.", 404);
        if (sm.SMStatus == MstSalesManConst.Status.NghiViec)
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateGetBySMHyundaiCode_SMStatusInvalid", $"Nhân viên '{code}' đang ở trạng thái nghỉ việc.", 409);
        return sm;
    }

    public async Task<HRSalesManViolate> CreateHQAsync(HRSalesManViolateCreateReq req, string user)
    {
        var smCode = (req.SMCode ?? "").Trim();
        var smHyundaiCode = (req.SMHyundaiCode ?? "").Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();
        var violateTypeId = (req.ViolateTypeId ?? "").Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(smHyundaiCode))
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateCreateHQ_SMHyundaiCodeNullOrEmpty", "Mã NV Hyundai không được rỗng.");
        if (string.IsNullOrWhiteSpace(smCode))
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateCreateHQ_SMCodeNullOrEmpty", "Mã nhân viên (SMCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateCreateHQ_DealerCodeNullOrEmpty", "Mã đại lý không được rỗng.");
        if (string.IsNullOrWhiteSpace(violateTypeId))
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateCreateHQ_ViolateTypeIdNullOrEmpty", "Loại vi phạm chế tài không được rỗng.");
        if (violateTypeId != HRSalesManViolateConst.ViolateType.TamThoi && violateTypeId != HRSalesManViolateConst.ViolateType.VinhVien)
            throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_ViolateTypeIdInvalid", $"Loại vi phạm '{violateTypeId}' không hợp lệ (chỉ TT hoặc VV).");
        if (!req.ViolateDateStart.HasValue)
            throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_ViolateDateStartNotNull", "Ngày bắt đầu chế tài không được trống.");

        var sm = await db.MstSalesMen.AsNoTracking().FirstOrDefaultAsync(x => x.SMCode == smCode);
        if (sm == null || sm.FlagActive != "1")
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateGetBySMHyundaiCode_SMHyundaiCodeNotFound", $"Không tìm thấy nhân viên đang hoạt động '{smCode}'.", 404);
        if (!string.Equals(sm.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_DealerCodeNotMatch", $"Mã đại lý '{dealerCode}' không khớp hồ sơ nhân viên '{sm.DealerCode}'.", 409);
        if (!string.Equals(sm.SMHyundaiCode, smHyundaiCode, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_SMHyundaiCodeNotMatch", $"Mã NV Hyundai '{smHyundaiCode}' không khớp hồ sơ '{sm.SMHyundaiCode}'.", 409);

        var lastViolate = await db.HRSalesManViolates.AsNoTracking()
            .Where(x => x.SMCode == smCode && x.FlagActive == "1")
            .OrderByDescending(x => x.ViolateNumber)
            .FirstOrDefaultAsync();

        if (lastViolate != null && lastViolate.ViolateTypeId == HRSalesManViolateConst.ViolateType.VinhVien)
            throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_ViolateTypeIdNotMatch", "Nhân sự đã vi phạm chế tài Vĩnh viễn!", 409);

        var nextNo = (lastViolate?.ViolateNumber ?? 0) + 1;
        var dStart = req.ViolateDateStart.Value.Date;
        DateTime? dEnd = req.ViolateDateEnd?.Date;

        if (violateTypeId == HRSalesManViolateConst.ViolateType.TamThoi)
        {
            if (!dEnd.HasValue)
                throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_ViolateDateEndNotNull", "Ngày kết thúc chế tài tạm thời không được trống.");
            if (dEnd.Value <= DateTime.Today)
                throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_ViolateDateEndSmallThanToDay", "Ngày kết thúc chế tài phải lớn hơn ngày hôm nay.");
            if (lastViolate?.ViolateDateEnd != null && dStart <= lastViolate.ViolateDateEnd.Value.Date)
                throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_ViolateDateStartSmallThanViolateDateEnd_Last", "Ngày bắt đầu phải lớn hơn ngày kết thúc chế tài gần nhất.", 409);
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var entity = new HRSalesManViolate
            {
                SMCode = smCode,
                ViolateNumber = nextNo,
                DealerCode = dealerCode,
                ViolateDateStart = dStart,
                ViolateDateEnd = dEnd,
                ViolateTypeId = violateTypeId,
                ViolateTypeName = HRSalesManViolateConst.ViolateType.Get(violateTypeId),
                SMHyundaiCode = smHyundaiCode,
                SMName = sm.SMName,
                SMDateOfBirth = sm.SMDateOfBirth,
                IdentityCardNo = sm.IdentityCardNo,
                SMPhoneNo = sm.SMPhoneNo,
                SMType = sm.SMType,
                msmt_SMTypeName = sm.SMType,
                SMStatus = sm.SMStatus,
                SMStatusView = MstSalesManConst.Status.Get(sm.SMStatus),
                Remark = req.Remark?.Trim(),
                FlagActive = "1",
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.HRSalesManViolates.Add(entity);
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

    public async Task<HRSalesManViolate> UpdateHQAsync(string smCode, int violateNumber, HRSalesManViolateUpdateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(smCode))
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateUpdateHQ_SMCodeNullOrEmpty", "Mã nhân viên (SMCode) không được rỗng.");
        if (violateNumber <= 0)
            throw new CarDomainException("ErridNDMSSales.HRSalesManViolateUpdateHQ_ViolateNumberNullOrEmpty", "Lần vi phạm không hợp lệ.");

        var code = smCode.Trim();
        var entity = await db.HRSalesManViolates.FirstOrDefaultAsync(x => x.SMCode == code && x.ViolateNumber == violateNumber && x.FlagActive == "1");
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_HRSalesManViolateNotFound", $"Không tìm thấy vi phạm lần {violateNumber} của '{code}'.", 404);

        var maxViolateNo = await db.HRSalesManViolates.AsNoTracking()
            .Where(x => x.SMCode == code && x.FlagActive == "1")
            .MaxAsync(x => x.ViolateNumber);
        if (violateNumber != maxViolateNo)
            throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Update_ViolateNumberNotMatch", "Chỉ được cập nhật lần vi phạm gần nhất.", 409);

        var newStart = req.ViolateDateStart?.Date ?? entity.ViolateDateStart;
        var newEnd = req.ViolateDateEnd?.Date ?? entity.ViolateDateEnd;

        if (entity.ViolateTypeId == HRSalesManViolateConst.ViolateType.VinhVien)
        {
            if (req.ViolateDateEnd.HasValue)
                throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Update_ViolateDateEndNotNull", "Vi phạm Vĩnh viễn (VV) không được nhập ngày kết thúc.");
        }
        else if (entity.ViolateTypeId == HRSalesManViolateConst.ViolateType.TamThoi)
        {
            if (!newEnd.HasValue)
                throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Update_ViolateDateEndNotNull", "Ngày kết thúc chế tài tạm thời không được trống.");
            if (newEnd.Value <= DateTime.Today)
                throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_ViolateDateEndSmallThanToDay", "Ngày kết thúc chế tài phải lớn hơn ngày hôm nay.");
            if (newEnd.Value <= newStart)
                throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Update_InvalidDateStartAndDateEnd", "Ngày kết thúc phải lớn hơn ngày bắt đầu.");
            if (violateNumber != 1)
            {
                var prev = await db.HRSalesManViolates.AsNoTracking()
                    .Where(x => x.SMCode == code && x.FlagActive == "1" && x.ViolateNumber < violateNumber)
                    .OrderByDescending(x => x.ViolateNumber)
                    .FirstOrDefaultAsync();
                if (prev?.ViolateDateEnd != null && newStart <= prev.ViolateDateEnd.Value.Date)
                    throw new CarDomainException("ErridNDMSSales.HR_SalesManViolate_Create_ViolateDateStartSmallThanViolateDateEnd_Last",
                        "Ngày bắt đầu phải lớn hơn ngày kết thúc chế tài gần nhất.", 409);
            }
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            if (req.ViolateDateStart.HasValue) entity.ViolateDateStart = newStart;
            if (req.ViolateDateEnd.HasValue) entity.ViolateDateEnd = newEnd;
            if (req.Remark != null) entity.Remark = req.Remark.Trim();
            entity.UpdateDTime = now;
            entity.UpdateBy = user;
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

    public async Task<byte[]> ExportExcelAsync(HRSalesManViolateSearchFilter f)
    {
        f.PageIndex = 0;
        f.PageSize = 2000;
        var res = await SearchAsync(f);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("HR_SalesManViolate");
        string[] headers = ["SMHyundaiCode", "DealerCode", "SMName", "IdentityCardNo", "SMPhoneNo", "ViolateTypeId", "ViolateNumber", "ViolateDateStart", "ViolateDateEnd", "Remark"];
        for (int c = 0; c < headers.Length; c++) ws.Cells[1, c + 1].Value = headers[c];
        for (int r = 0; r < res.Items.Count; r++)
        {
            var x = res.Items[r];
            ws.Cells[r + 2, 1].Value = x.SMHyundaiCode;
            ws.Cells[r + 2, 2].Value = x.DealerCode;
            ws.Cells[r + 2, 3].Value = x.SMName ?? "";
            ws.Cells[r + 2, 4].Value = x.IdentityCardNo ?? "";
            ws.Cells[r + 2, 5].Value = x.SMPhoneNo ?? "";
            ws.Cells[r + 2, 6].Value = x.ViolateTypeId;
            ws.Cells[r + 2, 7].Value = x.ViolateNumber;
            ws.Cells[r + 2, 8].Value = x.ViolateDateStart.ToString("yyyy-MM-dd");
            ws.Cells[r + 2, 9].Value = x.ViolateDateEnd?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r + 2, 10].Value = x.Remark ?? "";
        }
        return pkg.GetAsByteArray();
    }
}
