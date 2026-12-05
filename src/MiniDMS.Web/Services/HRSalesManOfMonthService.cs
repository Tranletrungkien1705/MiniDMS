using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm HR_SalesManOfMonth — port 1:1 HRSalesManOfMonthController.SearchHQ.</summary>
public class HRSalesManOfMonthSearchFilter
{
    public string? KeyWord { get; set; } // LIKE DealerCode / HRMonth / SMCode / SMName
    public string? DealerCode { get; set; } // ==
    public string? HRMonth { get; set; } // == (chuẩn hóa YYYY-MM-01)
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class HRSalesManOfMonthDtlInput
{
    public string SMCode { get; set; } = "";
    public string? SMHyundaiCode { get; set; }
    public string SMName { get; set; } = "";
    public string? SMGender { get; set; }
    public string? SMPhoneNo { get; set; }
    public string? SMEmail { get; set; }
    public string? DepartmentCode { get; set; }
    public string? DepartmentName { get; set; }
    public string? SMPosition { get; set; }
    public string? SMType { get; set; }
    public string? SMTypeName { get; set; }
    public string? CertificateCode { get; set; }
    public string? SMFlagActive { get; set; } = "1";
    public int DaysOfService { get; set; }
    public string? DealerSaleCode { get; set; }
    public string? DealerSaleName { get; set; }
    public string? Remark { get; set; }
}

public class HRSalesManOfMonthCreateReq
{
    public string DealerCode { get; set; } = "";
    public string HRMonth { get; set; } = "";
    public List<HRSalesManOfMonthDtlInput> Details { get; set; } = [];
}

public class HRSalesManOfMonthUpdateReq
{
    public List<HRSalesManOfMonthDtlInput>? Details { get; set; }
}

public interface IHRSalesManOfMonthService
{
    Task<PagedResult<HRSalesManOfMonth>> SearchHQAsync(HRSalesManOfMonthSearchFilter filter);
    Task<HRSalesManOfMonth?> GetByIdAsync(int id);
    Task<HRSalesManOfMonth?> GetByKeyAsync(string dealerCode, string hrMonth);
    Task<HRSalesManOfMonth> CreateHQAsync(HRSalesManOfMonthCreateReq req, string user);
    Task<HRSalesManOfMonth> UpdateHQAsync(string dealerCode, string hrMonth, HRSalesManOfMonthUpdateReq req, string user);
    Task DeleteHQAsync(string dealerCode, string hrMonth, string user);
    Task<byte[]> ExportHQAsync(HRSalesManOfMonthSearchFilter filter);
}

public class HRSalesManOfMonthService(AppDbContext db) : IHRSalesManOfMonthService
{
    static HRSalesManOfMonthService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    internal static string NormalizeMonth(string? raw, string errEmpty, string errInvalid)
    {
        var s = (raw ?? "").Trim();
        if (string.IsNullOrWhiteSpace(s))
            throw new CarDomainException(errEmpty, "Tháng nhân sự (HRMonth) không được rỗng.");
        if (s.Length == 7 && DateTime.TryParseExact(s + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ym))
            return new DateTime(ym.Year, ym.Month, 1).ToString("yyyy-MM-dd");
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return new DateTime(dt.Year, dt.Month, 1).ToString("yyyy-MM-dd");
        throw new CarDomainException(errInvalid, $"Tháng nhân sự '{s}' không hợp lệ (định dạng YYYY-MM hoặc YYYY-MM-DD).");
    }

    public async Task<PagedResult<HRSalesManOfMonth>> SearchHQAsync(HRSalesManOfMonthSearchFilter f)
    {
        var q = db.HRSalesManOfMonths.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.HRMonth))
        {
            var m = NormalizeMonth(f.HRMonth,
                "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthNullOrEmpty",
                "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthInvalid");
            q = q.Where(x => x.HRMonth == m);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DealerCode, pat, "\\")
                || EF.Functions.Like(x.HRMonth, pat, "\\")
                || x.Details.Any(d => EF.Functions.Like(d.SMCode, pat, "\\") || EF.Functions.Like(d.SMName, pat, "\\")));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.HRMonth).ThenBy(x => x.DealerCode)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .ToListAsync();
        return new PagedResult<HRSalesManOfMonth>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<HRSalesManOfMonth?> GetByIdAsync(int id)
        => await db.HRSalesManOfMonths.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public async Task<HRSalesManOfMonth?> GetByKeyAsync(string dealerCode, string hrMonth)
    {
        var dc = dealerCode.Trim();
        var m = NormalizeMonth(hrMonth,
            "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthNullOrEmpty",
            "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthInvalid");
        return await db.HRSalesManOfMonths.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.DealerCode == dc && x.HRMonth == m);
    }

    public async Task<HRSalesManOfMonth> CreateHQAsync(HRSalesManOfMonthCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErrHTC.HR_SalesManOfMonth_Get_HQ", "Mã đại lý (DealerCode) không được rỗng.");

        var hrMonth = NormalizeMonth(req.HRMonth,
            "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthNullOrEmpty",
            "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthInvalid");

        if (await db.HRSalesManOfMonths.AsNoTracking().AnyAsync(x => x.DealerCode == dealerCode && x.HRMonth == hrMonth))
            throw new CarDomainException("ErrHTC.HR_SalesManOfMonth_Get_HQ", $"Đã tồn tại bảng chốt NVBH tháng '{hrMonth}' của đại lý '{dealerCode}'.", 409);

        var inputs = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.SMCode)).ToList();
        if (inputs.Count == 0)
        {
            var fromMst = await db.MstSalesMen.AsNoTracking()
                .Where(s => s.DealerCode == dealerCode)
                .ToListAsync();
            inputs = fromMst.Select(s => new HRSalesManOfMonthDtlInput
            {
                SMCode = s.SMCode,
                SMHyundaiCode = s.SMHyundaiCode,
                SMName = s.SMName,
                SMGender = s.SMGender,
                SMPhoneNo = s.SMPhoneNo,
                SMEmail = s.SMEmail,
                DepartmentCode = s.DepartmentCode,
                SMPosition = s.SMPosition,
                SMType = s.SMType,
                SMFlagActive = s.FlagActive
            }).ToList();
        }
        if (inputs.Count == 0)
            throw new CarDomainException("ErrHTC.HR_SalesManOfMonth_Get_HQ", "Danh sách chi tiết nhân viên bán hàng không được rỗng.");

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var details = inputs.Select(d =>
            {
                var active = string.IsNullOrWhiteSpace(d.SMFlagActive) ? "1" : d.SMFlagActive.Trim();
                var yrs = d.DaysOfService > 0 ? $"{d.DaysOfService / 365} năm {(d.DaysOfService % 365) / 30} tháng" : "0 năm 0 tháng";
                return new HRSalesManOfMonthDtl
                {
                    DealerCode = dealerCode,
                    HRMonth = hrMonth,
                    SMCode = d.SMCode.Trim(),
                    SMHyundaiCode = d.SMHyundaiCode?.Trim(),
                    SMName = string.IsNullOrWhiteSpace(d.SMName) ? d.SMCode.Trim() : d.SMName.Trim(),
                    SMGender = d.SMGender?.Trim(),
                    SMPhoneNo = d.SMPhoneNo?.Trim(),
                    SMEmail = d.SMEmail?.Trim(),
                    DepartmentCode = d.DepartmentCode?.Trim(),
                    DepartmentName = d.DepartmentName?.Trim(),
                    SMPosition = d.SMPosition?.Trim(),
                    SMPositionCode = d.SMPosition?.Trim(),
                    SMType = d.SMType?.Trim(),
                    SMTypeName = d.SMTypeName?.Trim(),
                    CertificateCode = d.CertificateCode?.Trim(),
                    SMFlagActive = active,
                    SMStatus = active == "1" ? "ACTIVE" : "INACTIVE",
                    SMStatusName = active == "1" ? "Đang làm việc" : "Đã nghỉ",
                    DaysOfService = d.DaysOfService,
                    YearsOfService = yrs,
                    DealerSaleCode = d.DealerSaleCode?.Trim(),
                    DealerSaleName = d.DealerSaleName?.Trim(),
                    Remark = d.Remark?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user
                };
            }).ToList();

            var header = new HRSalesManOfMonth
            {
                DealerCode = dealerCode,
                HRMonth = hrMonth,
                QtySMWorking = details.Count(d => d.SMFlagActive == "1"),
                QtySMNoWorking = details.Count(d => d.SMFlagActive != "1"),
                CreatedDateTime = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.HRSalesManOfMonths.Add(header);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return header;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<HRSalesManOfMonth> UpdateHQAsync(string dealerCode, string hrMonth, HRSalesManOfMonthUpdateReq req, string user)
    {
        var dc = (dealerCode ?? "").Trim();
        var m = NormalizeMonth(hrMonth,
            "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthNullOrEmpty",
            "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthInvalid");

        var header = await db.HRSalesManOfMonths.Include(x => x.Details).FirstOrDefaultAsync(x => x.DealerCode == dc && x.HRMonth == m);
        if (header == null)
            throw new CarDomainException("ErrHTC.HR_SalesManOfMonth_Get_HQ", $"Không tìm thấy chốt NVBH '{dc}' tháng '{m}'.", 404);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.Details != null && req.Details.Count > 0)
            {
                db.HRSalesManOfMonthDtls.RemoveRange(header.Details);
                var newDetails = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.SMCode)).Select(d =>
                {
                    var active = string.IsNullOrWhiteSpace(d.SMFlagActive) ? "1" : d.SMFlagActive.Trim();
                    return new HRSalesManOfMonthDtl
                    {
                        HRSalesManOfMonthId = header.Id,
                        DealerCode = dc,
                        HRMonth = m,
                        SMCode = d.SMCode.Trim(),
                        SMHyundaiCode = d.SMHyundaiCode?.Trim(),
                        SMName = string.IsNullOrWhiteSpace(d.SMName) ? d.SMCode.Trim() : d.SMName.Trim(),
                        SMGender = d.SMGender?.Trim(),
                        SMPhoneNo = d.SMPhoneNo?.Trim(),
                        SMEmail = d.SMEmail?.Trim(),
                        DepartmentCode = d.DepartmentCode?.Trim(),
                        SMPosition = d.SMPosition?.Trim(),
                        SMType = d.SMType?.Trim(),
                        SMFlagActive = active,
                        SMStatus = active == "1" ? "ACTIVE" : "INACTIVE",
                        SMStatusName = active == "1" ? "Đang làm việc" : "Đã nghỉ",
                        DaysOfService = d.DaysOfService,
                        YearsOfService = $"{d.DaysOfService / 365} năm {(d.DaysOfService % 365) / 30} tháng",
                        Remark = d.Remark?.Trim(),
                        LogLUDateTime = now,
                        LogLUBy = user
                    };
                }).ToList();
                header.Details = newDetails;
                header.QtySMWorking = newDetails.Count(d => d.SMFlagActive == "1");
                header.QtySMNoWorking = newDetails.Count(d => d.SMFlagActive != "1");
            }
            header.LogLUDateTime = now;
            header.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return header;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteHQAsync(string dealerCode, string hrMonth, string user)
    {
        var dc = (dealerCode ?? "").Trim();
        var m = NormalizeMonth(hrMonth,
            "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthNullOrEmpty",
            "ErridNDMSSales.HRSalesManOfMonthSearchHQ_HRMonthInvalid");
        var header = await db.HRSalesManOfMonths.Include(x => x.Details).FirstOrDefaultAsync(x => x.DealerCode == dc && x.HRMonth == m);
        if (header == null)
            throw new CarDomainException("ErrHTC.HR_SalesManOfMonth_Get_HQ", $"Không tìm thấy chốt NVBH '{dc}' tháng '{m}'.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.HRSalesManOfMonths.Remove(header);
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

    public async Task<byte[]> ExportHQAsync(HRSalesManOfMonthSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchHQAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("HR_SalesManOfMonthDtl");
        string[] headers = ["STT", "DealerCode", "HRMonth", "SMCode", "SMHyundaiCode", "SMName", "SMGender", "SMPhoneNo", "SMEmail", "SMPosition", "SMFlagActive"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var h in data.Items)
        {
            foreach (var d in h.Details)
            {
                ws.Cells[r, 1].Value = r - 1;
                ws.Cells[r, 2].Value = d.DealerCode;
                ws.Cells[r, 3].Value = d.HRMonth;
                ws.Cells[r, 4].Value = d.SMCode;
                ws.Cells[r, 5].Value = d.SMHyundaiCode;
                ws.Cells[r, 6].Value = d.SMName;
                ws.Cells[r, 7].Value = d.SMGender;
                ws.Cells[r, 8].Value = d.SMPhoneNo;
                ws.Cells[r, 9].Value = d.SMEmail;
                ws.Cells[r, 10].Value = d.SMPosition;
                ws.Cells[r, 11].Value = d.SMFlagActive;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
