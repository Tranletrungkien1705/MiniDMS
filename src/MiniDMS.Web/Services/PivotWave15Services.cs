using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

// 1. PivotKHSX (Rpt_MnfPlanSummary_ForMonth)
public class PivotKHSXFilter
{
    public string? DateFrom { get; set; }
    public string? ShopCCCode { get; set; }
    public string? ModelCode { get; set; }
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PivotKHSXCreateReq
{
    public string MNFPLNO { get; set; } = "";
    public string SHOPCCCODE { get; set; } = "";
    public string? LINECODE { get; set; }
    public string? ORDERNO { get; set; }
    public string SPECCODE { get; set; } = "";
    public string? LOTNO { get; set; }
    public string MODELCODE { get; set; } = "";
    public string COLORCODE { get; set; } = "";
    public string DATE { get; set; } = "";
    public int QTYPLAN { get; set; }
    public string? MCS_SPECDESCRIPTION { get; set; }
    public string? VIN_COLOR_VN_COMBINED { get; set; }
    public string? MONHTMNFIDX { get; set; }
    public string? REMARK { get; set; }
}

public interface IPivotKHSXService
{
    Task<PagedResult<PivotKHSXItem>> SearchAsync(PivotKHSXFilter filter, bool requireMonth = false);
    Task<PivotKHSXItem?> GetByIdAsync(int id);
    Task<PivotKHSXItem> CreateAsync(PivotKHSXCreateReq req, string user);
    Task DeleteAsync(int id);
    Task<byte[]> ExportAsync(PivotKHSXFilter filter);
}

public class PivotKHSXService(AppDbContext db) : IPivotKHSXService
{
    public async Task<PagedResult<PivotKHSXItem>> SearchAsync(PivotKHSXFilter f, bool requireMonth = false)
    {
        string? monthPrefix = null;
        if (!string.IsNullOrWhiteSpace(f.DateFrom))
        {
            if (DateTime.TryParse(f.DateFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                monthPrefix = dt.ToString("yyyy-MM");
            else if (f.DateFrom.Trim().Length >= 7)
                monthPrefix = f.DateFrom.Trim()[..7];
        }
        else if (requireMonth)
        {
            throw new CarDomainException("Rpt_CarAllocationByArea_ReportMonthIsNotNull", "Tháng báo cáo KHSX (DateFrom) không được để trống.");
        }

        var q = db.PivotKHSXItems.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(monthPrefix))
        {
            var pat = Wave15Util.PrefixPat(monthPrefix);
            q = q.Where(x => EF.Functions.Like(x.DATE, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.ShopCCCode))
        {
            var sc = f.ShopCCCode.Trim();
            q = q.Where(x => x.SHOPCCCODE == sc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(x => x.MODELCODE == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.MNFPLNO, pat, "\\")
                || EF.Functions.Like(x.SPECCODE, pat, "\\")
                || (x.LOTNO != null && EF.Functions.Like(x.LOTNO, pat, "\\")));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SHOPCCCODEIDX).ThenBy(x => x.LOTIDX).ThenBy(x => x.DATE).ThenBy(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PivotKHSXItem>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PivotKHSXItem?> GetByIdAsync(int id)
        => await db.PivotKHSXItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PivotKHSXItem> CreateAsync(PivotKHSXCreateReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.DATE))
            throw new CarDomainException("Rpt_CarAllocationByArea_ReportMonthIsNotNull", "Ngày KHSX không được trống.");
        if (string.IsNullOrWhiteSpace(req.MNFPLNO) || string.IsNullOrWhiteSpace(req.SPECCODE) || string.IsNullOrWhiteSpace(req.SHOPCCCODE))
            throw new CarDomainException("Rpt_CarAllocationByArea_ReportMonthIsNotNull", "Số KHSX, xưởng và Spec không được trống.");

        var words = (req.MONHTMNFIDX ?? "1.1").Split('.');
        int.TryParse(words.ElementAtOrDefault(0), out var shopIdx);
        int.TryParse(words.ElementAtOrDefault(1), out var lotIdx);

        var e = new PivotKHSXItem
        {
            MNFPLNO = req.MNFPLNO.Trim(),
            SHOPCCCODE = req.SHOPCCCODE.Trim(),
            LINECODE = req.LINECODE?.Trim(),
            ORDERNO = req.ORDERNO?.Trim(),
            SPECCODE = req.SPECCODE.Trim(),
            LOTNO = req.LOTNO?.Trim(),
            MODELCODE = req.MODELCODE.Trim(),
            COLORCODE = req.COLORCODE.Trim(),
            DATE = req.DATE.Trim(),
            QTYPLAN = req.QTYPLAN,
            MCS_SPECDESCRIPTION = req.MCS_SPECDESCRIPTION?.Trim(),
            VIN_COLOR_VN_COMBINED = req.VIN_COLOR_VN_COMBINED?.Trim(),
            MONHTMNFIDX = req.MONHTMNFIDX?.Trim() ?? "1.1",
            SHOPCCCODEIDX = shopIdx,
            LOTIDX = lotIdx,
            SHOPCCCODECP = req.SHOPCCCODE.Trim(),
            REMARK = req.REMARK?.Trim(),
            CREATEBY = user,
            CREATEDTIME = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"),
            MNFPLSTATUS = "A"
        };
        db.PivotKHSXItems.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(int id)
    {
        var e = await db.PivotKHSXItems.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("Rpt_CarAllocationByArea_ReportMonthIsNotNull", $"Không tìm thấy KHSX #{id}.", 404);
        db.PivotKHSXItems.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(PivotKHSXFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f, requireMonth: false);
        return Wave15Util.ExportExcel("Rpt_MnfPlanSummary_ForMonth",
            ["Số KHSX", "Xưởng", "Line", "Lot", "Model", "Spec", "Màu", "Ngày", "SL KH", "Trạng thái"],
            res.Items,
            x => [x.MNFPLNO, x.SHOPCCCODE, x.LINECODE, x.LOTNO, x.MODELCODE, x.SPECCODE, x.VIN_COLOR_VN_COMBINED ?? x.COLORCODE, x.DATE, x.QTYPLAN, x.MNFPLSTATUS]);
    }
}

// 2. PivotMnfPlanMnfSummary (Rpt_MnfPlan_MnfSummary)
public class PivotMnfSummaryFilter
{
    public string? DateFrom { get; set; }
    public string? DateTo { get; set; }
    public string? ShopCCCode { get; set; }
    public string? ModelCode { get; set; }
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PivotMnfSummaryCreateReq
{
    public string LOTNO { get; set; } = "";
    public string SHOPCCCODE { get; set; } = "";
    public string ORDERNO { get; set; } = "";
    public string SPECCODE { get; set; } = "";
    public string? SPECDESCRIPTION { get; set; }
    public string MODELCODE { get; set; } = "";
    public string? MODELNAME { get; set; }
    public string COLORCODE { get; set; } = "";
    public string? COLORNAMEVN { get; set; }
    public string EFFDATE { get; set; } = "";
    public int QTYMNF { get; set; }
    public int QTYPLAN { get; set; }
}

public interface IPivotMnfPlanMnfSummaryService
{
    Task<PagedResult<PivotMnfPlanMnfSummaryItem>> SearchAsync(PivotMnfSummaryFilter filter);
    Task<PivotMnfPlanMnfSummaryItem?> GetByIdAsync(int id);
    Task<PivotMnfPlanMnfSummaryItem> CreateAsync(PivotMnfSummaryCreateReq req);
    Task DeleteAsync(int id);
    Task<byte[]> ExportAsync(PivotMnfSummaryFilter filter);
}

public class PivotMnfPlanMnfSummaryService(AppDbContext db) : IPivotMnfPlanMnfSummaryService
{
    public async Task<PagedResult<PivotMnfPlanMnfSummaryItem>> SearchAsync(PivotMnfSummaryFilter f)
    {
        var q = db.PivotMnfPlanMnfSummaryItems.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.DateFrom))
        {
            var df = f.DateFrom.Trim();
            q = q.Where(x => string.Compare(x.EFFDATE, df) >= 0);
        }
        if (!string.IsNullOrWhiteSpace(f.DateTo))
        {
            var dt = f.DateTo.Trim();
            q = q.Where(x => string.Compare(x.EFFDATE, dt) <= 0);
        }
        if (!string.IsNullOrWhiteSpace(f.ShopCCCode))
        {
            var sc = f.ShopCCCode.Trim();
            q = q.Where(x => x.SHOPCCCODE == sc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(x => x.MODELCODE == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.LOTNO, pat, "\\")
                || EF.Functions.Like(x.ORDERNO, pat, "\\")
                || EF.Functions.Like(x.SPECCODE, pat, "\\"));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.EFFDATE).ThenBy(x => x.LOTNO).ThenBy(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PivotMnfPlanMnfSummaryItem>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<PivotMnfPlanMnfSummaryItem?> GetByIdAsync(int id)
        => await db.PivotMnfPlanMnfSummaryItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<PivotMnfPlanMnfSummaryItem> CreateAsync(PivotMnfSummaryCreateReq req)
    {
        if (string.IsNullOrWhiteSpace(req.LOTNO) || string.IsNullOrWhiteSpace(req.ORDERNO) || string.IsNullOrWhiteSpace(req.SPECCODE))
            throw new CarDomainException("Rpt_CarAllocationByArea_ReportMonthIsNotNull", "Lot, OrderNo và SpecCode không được trống.");

        var e = new PivotMnfPlanMnfSummaryItem
        {
            LOTNO = req.LOTNO.Trim(),
            SHOPCCCODE = req.SHOPCCCODE.Trim(),
            ORDERNO = req.ORDERNO.Trim(),
            SPECCODE = req.SPECCODE.Trim(),
            SPECDESCRIPTION = req.SPECDESCRIPTION?.Trim(),
            MODELCODE = req.MODELCODE.Trim(),
            MODELNAME = req.MODELNAME?.Trim(),
            COLORCODE = req.COLORCODE.Trim(),
            COLORNAMEVN = req.COLORNAMEVN?.Trim(),
            EFFDATE = string.IsNullOrWhiteSpace(req.EFFDATE) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : req.EFFDATE.Trim(),
            QTYMNF = req.QTYMNF,
            QTYPLAN = req.QTYPLAN,
            QTYRESULT = req.QTYMNF - req.QTYPLAN
        };
        db.PivotMnfPlanMnfSummaryItems.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(int id)
    {
        var e = await db.PivotMnfPlanMnfSummaryItems.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("Rpt_CarAllocationByArea_ReportMonthIsNotNull", $"Không tìm thấy dòng #{id}.", 404);
        db.PivotMnfPlanMnfSummaryItems.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(PivotMnfSummaryFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Rpt_MnfPlan_MnfSummary",
            ["Lot", "Xưởng", "Đơn hàng", "Model", "Spec", "Màu", "Ngày", "SL SX", "SL KH", "Chênh lệch"],
            res.Items,
            x => [x.LOTNO, x.SHOPCCCODE, x.ORDERNO, x.MODELCODE, x.SPECCODE, x.COLORNAMEVN ?? x.COLORCODE, x.EFFDATE, x.QTYMNF, x.QTYPLAN, x.QTYRESULT]);
    }
}

// 3. PivotPDI (tổng hợp trên bảng PdiVins đã có — không tạo trùng bảng)
public class PivotPDIFilter
{
    public string? VIN { get; set; }
    public string? OrderNoMMSDelivery { get; set; }
    public string? OrderNoMMS { get; set; }
    public string? OrdCategoryTypeMMS { get; set; }
    public string? OrdMonthMMSDelivery { get; set; }
    public string? OrdCategoryTypeMMSDelivery { get; set; }
    public string? PDIStorageStatus { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PivotPDISummaryRow
{
    public string ModelCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string OrdMonthMMSDelivery { get; set; } = "";
    public string PDIStorageStatus { get; set; } = "";
    public int TotalCount { get; set; }
}

public interface IPivotPDIService
{
    Task<PagedResult<PdiVin>> SearchAsync(PivotPDIFilter filter);
    Task<List<PivotPDISummaryRow>> SummaryAsync(PivotPDIFilter filter);
    Task<byte[]> ExportDetailAsync(PivotPDIFilter filter);
}

public class PivotPDIService(AppDbContext db) : IPivotPDIService
{
    private IQueryable<PdiVin> BuildQuery(PivotPDIFilter f)
    {
        var q = db.PdiVins.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = Wave15Util.LikePat(f.VIN);
            q = q.Where(x => EF.Functions.Like(x.VIN, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.OrderNoMMSDelivery))
        {
            var pat = Wave15Util.LikePat(f.OrderNoMMSDelivery);
            q = q.Where(x => x.OrderNoMMSDelivery != null && EF.Functions.Like(x.OrderNoMMSDelivery, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.OrderNoMMS))
        {
            var pat = Wave15Util.LikePat(f.OrderNoMMS);
            q = q.Where(x => x.OrderNoMMS != null && EF.Functions.Like(x.OrderNoMMS, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.OrdCategoryTypeMMS))
        {
            var v = f.OrdCategoryTypeMMS.Trim();
            q = q.Where(x => x.OrdCategoryTypeMMS == v);
        }
        if (!string.IsNullOrWhiteSpace(f.OrdMonthMMSDelivery))
        {
            var v = f.OrdMonthMMSDelivery.Trim();
            q = q.Where(x => x.OrdMonthMMSDelivery == v);
        }
        if (!string.IsNullOrWhiteSpace(f.OrdCategoryTypeMMSDelivery))
        {
            var v = f.OrdCategoryTypeMMSDelivery.Trim();
            q = q.Where(x => x.OrdCategoryTypeMMSDelivery == v);
        }
        if (!string.IsNullOrWhiteSpace(f.PDIStorageStatus))
        {
            var v = f.PDIStorageStatus.Trim();
            q = q.Where(x => x.PDIStorageStatus == v);
        }
        return q;
    }

    public async Task<PagedResult<PdiVin>> SearchAsync(PivotPDIFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<PdiVin>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<PivotPDISummaryRow>> SummaryAsync(PivotPDIFilter f)
    {
        var rows = await BuildQuery(f).AsNoTracking().ToListAsync();
        return rows.GroupBy(x => new { x.ModelCode, x.SpecCode, Month = x.OrdMonthMMSDelivery ?? "", x.PDIStorageStatus })
            .Select(g => new PivotPDISummaryRow
            {
                ModelCode = g.Key.ModelCode,
                SpecCode = g.Key.SpecCode,
                OrdMonthMMSDelivery = g.Key.Month,
                PDIStorageStatus = g.Key.PDIStorageStatus,
                TotalCount = g.Count()
            })
            .OrderBy(x => x.ModelCode).ThenBy(x => x.SpecCode).ThenBy(x => x.OrdMonthMMSDelivery)
            .ToList();
    }

    public async Task<byte[]> ExportDetailAsync(PivotPDIFilter f)
    {
        var items = await BuildQuery(f).OrderByDescending(x => x.Id).Take(5000).AsNoTracking().ToListAsync();
        return Wave15Util.ExportExcel("PDI_VIN",
            ["VIN", "Model", "Spec", "Màu", "ĐH SX", "ĐH Giao", "Tháng giao", "Trạng thái PDI"],
            items,
            x => [x.VIN, x.ModelCode, x.SpecCode, x.ColorCode, x.OrderNoMMS, x.OrderNoMMSDelivery, x.OrdMonthMMSDelivery, x.PDIStorageStatus]);
    }
}

// 4. ReportPivotRetailContract (Rpt_DlrContract)
public class ReportPivotRetailContractFilter
{
    public string? TypeReport { get; set; }
    public string? DateBegin { get; set; }
    public string? CreatedDateFrom { get; set; }
    public string? CountTuan { get; set; }
    public string? DealerCode { get; set; }
    public string? AreaCode { get; set; }
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class ReportPivotRetailContractCreateReq
{
    public string TypeReport { get; set; } = "1";
    public string DCDEALERCODE { get; set; } = "";
    public string? DEALERNAME { get; set; }
    public string SPECCODE { get; set; } = "";
    public string MODELCODE { get; set; } = "";
    public string? COLORCODE { get; set; }
    public string? SPECDESCRIPTION { get; set; }
    public string? DLRCONTRACTNO { get; set; }
    public int TONDAUCHUAGIAO { get; set; }
    public int PHATSINHTRONGKY { get; set; }
    public int GIAOXETRONGKY { get; set; }
    public int SOLUONGHUY { get; set; }
    public string? AREACODEDEALER { get; set; }
    public decimal UNITPRICE { get; set; }
    public string? CREATEDDATE { get; set; }
}

public interface IReportPivotRetailContractService
{
    Task<PagedResult<ReportPivotRetailContractItem>> SearchAsync(ReportPivotRetailContractFilter filter);
    Task<ReportPivotRetailContractItem?> GetByIdAsync(int id);
    Task<ReportPivotRetailContractItem> CreateAsync(ReportPivotRetailContractCreateReq req);
    Task DeleteAsync(int id);
    Task<byte[]> ExportAsync(ReportPivotRetailContractFilter filter);
}

public class ReportPivotRetailContractService(AppDbContext db) : IReportPivotRetailContractService
{
    private static string NormalizeTypeReport(string? raw)
    {
        var t = (raw ?? "").Trim().ToUpperInvariant();
        if (t == "0" || t == "TUAN") return "0";
        if (t == "1" || t == "THANG") return "1";
        return t;
    }

    public async Task<PagedResult<ReportPivotRetailContractItem>> SearchAsync(ReportPivotRetailContractFilter f)
    {
        var tr = string.IsNullOrWhiteSpace(f.TypeReport) ? "" : NormalizeTypeReport(f.TypeReport);
        string? createdFromIso = null;
        if (f.DateBegin is not null || f.CreatedDateFrom is not null || f.CountTuan is not null)
        {
            if (string.IsNullOrWhiteSpace(f.DateBegin)
                || !int.TryParse(f.DateBegin.Trim(), out var yearBegin) || yearBegin < 1900 || yearBegin > 2100
                || string.IsNullOrWhiteSpace(f.CreatedDateFrom)
                || !DateTime.TryParse(f.CreatedDateFrom.Trim(), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dtFrom))
            {
                throw new CarDomainException("ErridNDMSSales.Report_PivotRetailContract_DateFromlessDateBeginIsEmpty",
                    "DateBegin (năm 1900..2100) và CreatedDateFrom không được rỗng hoặc sai định dạng.");
            }
            if (yearBegin > dtFrom.Year)
            {
                throw new CarDomainException("ErridNDMSSales.Report_PivotRetailContract_DateFromlessDateBegin",
                    "Năm bắt đầu (DateBegin) phải nhỏ hơn hoặc bằng năm của CreatedDateFrom.");
            }
            if (tr == "0")
            {
                if (string.IsNullOrWhiteSpace(f.CountTuan) || !int.TryParse(f.CountTuan.Trim(), out var cntWeek) || cntWeek <= 0 || cntWeek > 15)
                    throw new CarDomainException("ErridNDMSSales.Report_PivotRetailContract_CountTuanInValid",
                        "CountTuan phải từ 1 đến 15 khi TypeReport = 0 (theo tuần).");
            }
            createdFromIso = dtFrom.ToString("yyyy-MM-dd");
        }
        else if (tr == "0")
        {
            throw new CarDomainException("ErridNDMSSales.Report_PivotRetailContract_DateFromlessDateBeginIsEmpty",
                "Khi TypeReport = 0 (theo tuần), cần nhập DateBegin, CreatedDateFrom và CountTuan.");
        }

        var q = db.ReportPivotRetailContractItems.AsNoTracking().AsQueryable();
        if (!string.IsNullOrEmpty(tr)) q = q.Where(x => x.TypeReport == tr);
        if (!string.IsNullOrEmpty(createdFromIso)) q = q.Where(x => x.CREATEDDATE != null && string.Compare(x.CREATEDDATE, createdFromIso) >= 0);
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DCDEALERCODE == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.AreaCode))
        {
            var ac = f.AreaCode.Trim();
            q = q.Where(x => x.AREACODEDEALER == ac);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DCDEALERCODE, pat, "\\")
                || EF.Functions.Like(x.SPECCODE, pat, "\\")
                || (x.DLRCONTRACTNO != null && EF.Functions.Like(x.DLRCONTRACTNO, pat, "\\")));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<ReportPivotRetailContractItem>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<ReportPivotRetailContractItem?> GetByIdAsync(int id)
        => await db.ReportPivotRetailContractItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ReportPivotRetailContractItem> CreateAsync(ReportPivotRetailContractCreateReq req)
    {
        if (string.IsNullOrWhiteSpace(req.DCDEALERCODE) || string.IsNullOrWhiteSpace(req.SPECCODE))
            throw new CarDomainException("ErridNDMSSales.Rpt_DlrContractGet_HQ", "Mã đại lý và SpecCode không được trống.");

        var tr = string.IsNullOrWhiteSpace(req.TypeReport) ? "1" : NormalizeTypeReport(req.TypeReport);
        if (tr != "0" && tr != "1")
            throw new CarDomainException("ErridNDMSSales.Rpt_DlrContractGet_HQ", "TypeReport phải là 0 (Tuần) hoặc 1 (Tháng).");

        var e = new ReportPivotRetailContractItem
        {
            TypeReport = tr,
            DCDEALERCODE = req.DCDEALERCODE.Trim(),
            DEALERNAME = req.DEALERNAME?.Trim(),
            SPECCODE = req.SPECCODE.Trim(),
            MODELCODE = req.MODELCODE.Trim(),
            COLORCODE = req.COLORCODE?.Trim(),
            SPECDESCRIPTION = req.SPECDESCRIPTION?.Trim(),
            DLRCONTRACTNO = req.DLRCONTRACTNO?.Trim(),
            TONDAUCHUAGIAO = req.TONDAUCHUAGIAO,
            PHATSINHTRONGKY = req.PHATSINHTRONGKY,
            GIAOXETRONGKY = req.GIAOXETRONGKY,
            SOLUONGHUY = req.SOLUONGHUY,
            TONCUOICHUAGIAO = req.TONDAUCHUAGIAO + req.PHATSINHTRONGKY - req.GIAOXETRONGKY - req.SOLUONGHUY,
            AREACODEDEALER = req.AREACODEDEALER?.Trim(),
            UNITPRICE = req.UNITPRICE,
            CREATEDDATE = string.IsNullOrWhiteSpace(req.CREATEDDATE) ? DateTime.UtcNow.ToString("yyyy-MM-dd") : req.CREATEDDATE.Trim()
        };
        db.ReportPivotRetailContractItems.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(int id)
    {
        var e = await db.ReportPivotRetailContractItems.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Rpt_DlrContractGet_HQ", $"Không tìm thấy bản ghi #{id}.", 404);
        db.ReportPivotRetailContractItems.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(ReportPivotRetailContractFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Rpt_DlrContract",
            ["Kỳ", "Đại lý", "Tên ĐL", "Model", "Spec", "Tồn đầu", "Phát sinh", "Giao xe", "Hủy", "Tồn cuối", "Đơn giá"],
            res.Items,
            x => [x.TypeReport, x.DCDEALERCODE, x.DEALERNAME, x.MODELCODE, x.SPECCODE, x.TONDAUCHUAGIAO, x.PHATSINHTRONGKY, x.GIAOXETRONGKY, x.SOLUONGHUY, x.TONCUOICHUAGIAO, x.UNITPRICE]);
    }
}

// 5. ReportPivotRevenueBySpec (Rpt_Revenue_HTCInvoice)
public class ReportPivotRevenueBySpecFilter
{
    public string? RptYear { get; set; }
    public string? DealerCode { get; set; }
    public string? ModelCode { get; set; }
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class ReportPivotRevenueBySpecCreateReq
{
    public string RptYear { get; set; } = "";
    public string DEALERCODE { get; set; } = "";
    public string? DEALERNAME { get; set; }
    public string MODELCODE { get; set; } = "";
    public string ACTUALSPEC { get; set; } = "";
    public string? SPECDESCRIPTION { get; set; }
    public string? ASSEMBLYSTATUS { get; set; }
    public int SOLUONG_01 { get; set; }
    public decimal TONGDOANHTHU_01 { get; set; }
    public int SOLUONG_02 { get; set; }
    public decimal TONGDOANHTHU_02 { get; set; }
    public int SOLUONG_03 { get; set; }
    public decimal TONGDOANHTHU_03 { get; set; }
    public int SOLUONG_04 { get; set; }
    public decimal TONGDOANHTHU_04 { get; set; }
    public int SOLUONG_05 { get; set; }
    public decimal TONGDOANHTHU_05 { get; set; }
    public int SOLUONG_06 { get; set; }
    public decimal TONGDOANHTHU_06 { get; set; }
    public int SOLUONG_07 { get; set; }
    public decimal TONGDOANHTHU_07 { get; set; }
    public int SOLUONG_08 { get; set; }
    public decimal TONGDOANHTHU_08 { get; set; }
    public int SOLUONG_09 { get; set; }
    public decimal TONGDOANHTHU_09 { get; set; }
    public int SOLUONG_10 { get; set; }
    public decimal TONGDOANHTHU_10 { get; set; }
    public int SOLUONG_11 { get; set; }
    public decimal TONGDOANHTHU_11 { get; set; }
    public int SOLUONG_12 { get; set; }
    public decimal TONGDOANHTHU_12 { get; set; }
}

public interface IReportPivotRevenueBySpecService
{
    Task<PagedResult<ReportPivotRevenueBySpecItem>> SearchAsync(ReportPivotRevenueBySpecFilter filter);
    Task<ReportPivotRevenueBySpecItem?> GetByIdAsync(int id);
    Task<ReportPivotRevenueBySpecItem> CreateAsync(ReportPivotRevenueBySpecCreateReq req);
    Task DeleteAsync(int id);
    Task<byte[]> ExportAsync(ReportPivotRevenueBySpecFilter filter);
}

public class ReportPivotRevenueBySpecService(AppDbContext db) : IReportPivotRevenueBySpecService
{
    public async Task<PagedResult<ReportPivotRevenueBySpecItem>> SearchAsync(ReportPivotRevenueBySpecFilter f)
    {
        var q = db.ReportPivotRevenueBySpecItems.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.RptYear))
        {
            var y = f.RptYear.Trim();
            q = q.Where(x => x.RptYear == y);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DEALERCODE == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var mc = f.ModelCode.Trim();
            q = q.Where(x => x.MODELCODE == mc);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.DEALERCODE, pat, "\\")
                || EF.Functions.Like(x.ACTUALSPEC, pat, "\\"));
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.RptYear).ThenBy(x => x.DEALERCODE).ThenBy(x => x.ACTUALSPEC)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<ReportPivotRevenueBySpecItem>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<ReportPivotRevenueBySpecItem?> GetByIdAsync(int id)
        => await db.ReportPivotRevenueBySpecItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ReportPivotRevenueBySpecItem> CreateAsync(ReportPivotRevenueBySpecCreateReq req)
    {
        var year = string.IsNullOrWhiteSpace(req.RptYear) ? DateTime.UtcNow.Year.ToString() : req.RptYear.Trim();
        if (!int.TryParse(year, out var yearNum) || yearNum < 1900 || yearNum > 2100)
            throw new CarDomainException("ErridNDMSSales.Rpt_Revenue_HTCInvoice_HQ", "Năm báo cáo (RptYear) phải nằm trong khoảng 1900..2100.");
        var dc = (req.DEALERCODE ?? "").Trim();
        var spec = (req.ACTUALSPEC ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc) || string.IsNullOrWhiteSpace(spec))
            throw new CarDomainException("ErridNDMSSales.Rpt_Revenue_HTCInvoice_HQ", "Mã đại lý và Spec không được trống.");

        if (await db.ReportPivotRevenueBySpecItems.AsNoTracking().AnyAsync(x => x.RptYear == year && x.DEALERCODE == dc && x.ACTUALSPEC == spec))
            throw new CarDomainException("ErridNDMSSales.Rpt_Revenue_HTCInvoice_HQ", $"Dữ liệu năm {year} ĐL '{dc}' Spec '{spec}' đã tồn tại.", 409);

        var e = new ReportPivotRevenueBySpecItem
        {
            RptYear = year,
            DEALERCODE = dc,
            DEALERNAME = req.DEALERNAME?.Trim(),
            MODELCODE = req.MODELCODE.Trim(),
            ACTUALSPEC = spec,
            SPECDESCRIPTION = req.SPECDESCRIPTION?.Trim(),
            ASSEMBLYSTATUS = req.ASSEMBLYSTATUS?.Trim(),
            SOLUONG_01 = req.SOLUONG_01, TONGDOANHTHU_01 = req.TONGDOANHTHU_01,
            SOLUONG_02 = req.SOLUONG_02, TONGDOANHTHU_02 = req.TONGDOANHTHU_02,
            SOLUONG_03 = req.SOLUONG_03, TONGDOANHTHU_03 = req.TONGDOANHTHU_03,
            SOLUONG_04 = req.SOLUONG_04, TONGDOANHTHU_04 = req.TONGDOANHTHU_04,
            SOLUONG_05 = req.SOLUONG_05, TONGDOANHTHU_05 = req.TONGDOANHTHU_05,
            SOLUONG_06 = req.SOLUONG_06, TONGDOANHTHU_06 = req.TONGDOANHTHU_06,
            SOLUONG_07 = req.SOLUONG_07, TONGDOANHTHU_07 = req.TONGDOANHTHU_07,
            SOLUONG_08 = req.SOLUONG_08, TONGDOANHTHU_08 = req.TONGDOANHTHU_08,
            SOLUONG_09 = req.SOLUONG_09, TONGDOANHTHU_09 = req.TONGDOANHTHU_09,
            SOLUONG_10 = req.SOLUONG_10, TONGDOANHTHU_10 = req.TONGDOANHTHU_10,
            SOLUONG_11 = req.SOLUONG_11, TONGDOANHTHU_11 = req.TONGDOANHTHU_11,
            SOLUONG_12 = req.SOLUONG_12, TONGDOANHTHU_12 = req.TONGDOANHTHU_12,
            SOLUONG = req.SOLUONG_01 + req.SOLUONG_02 + req.SOLUONG_03 + req.SOLUONG_04 + req.SOLUONG_05 + req.SOLUONG_06
                + req.SOLUONG_07 + req.SOLUONG_08 + req.SOLUONG_09 + req.SOLUONG_10 + req.SOLUONG_11 + req.SOLUONG_12,
            TONGDOANHTHU = req.TONGDOANHTHU_01 + req.TONGDOANHTHU_02 + req.TONGDOANHTHU_03 + req.TONGDOANHTHU_04 + req.TONGDOANHTHU_05 + req.TONGDOANHTHU_06
                + req.TONGDOANHTHU_07 + req.TONGDOANHTHU_08 + req.TONGDOANHTHU_09 + req.TONGDOANHTHU_10 + req.TONGDOANHTHU_11 + req.TONGDOANHTHU_12
        };
        db.ReportPivotRevenueBySpecItems.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(int id)
    {
        var e = await db.ReportPivotRevenueBySpecItems.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("ErridNDMSSales.Rpt_Revenue_HTCInvoice_HQ", $"Không tìm thấy bản ghi #{id}.", 404);
        db.ReportPivotRevenueBySpecItems.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(ReportPivotRevenueBySpecFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Rpt_Revenue_HTCInvoice",
            ["Năm", "Đại lý", "Tên ĐL", "Model", "Spec", "Loại xe", "Tổng SL", "Tổng doanh thu"],
            res.Items,
            x => [x.RptYear, x.DEALERCODE, x.DEALERNAME, x.MODELCODE, x.ACTUALSPEC, x.ASSEMBLYSTATUS, x.SOLUONG, x.TONGDOANHTHU]);
    }
}
