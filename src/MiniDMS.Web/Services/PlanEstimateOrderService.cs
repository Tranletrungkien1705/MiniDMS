using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Plan_EstimateOrder — port 1:1 PlanEstimateOrderController.Search.</summary>
public class PlanEstimateOrderSearchFilter
{
    public string? PLEOrdNo { get; set; }
    public string? DealerCode { get; set; }
    public string? MonthEstimate { get; set; }
    public string? BusinessPlanCode { get; set; }
    public string? PLEOrdStatus { get; set; }
    public string? ModelCode { get; set; }
    public DateTime? CreatedTimeFrom { get; set; }
    public DateTime? CreatedTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PlanEstimateOrderDetailInputItem
{
    public string ModelCode { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string? MCS_SpecDescription { get; set; }
    public int QtySellCustomer { get; set; }
    public int QtySellDealer { get; set; }
    public int QtyInStock { get; set; }
    public int QtyOnWay { get; set; }
    public int QtyBuyDealer { get; set; }
    public int QtyUnKnown { get; set; }
    public int QtyBOChuaXuatKho { get; set; }
    public int QtyBODangMapVIN { get; set; }
    public int QtyBOKhongVINQuaKhu { get; set; }
    public int QtyBOKhongVINHienTai { get; set; }
    public int QtyBOKhongVINTuongLai { get; set; }
    public int QtyOrdCarID { get; set; }
    public int QtyOrdNotCarID { get; set; }
    public int QtyEOrdN1 { get; set; }
    public int QtyESellCusN0 { get; set; }
    public int QtyESellCusN1 { get; set; }
    public int QtyESellCusN2 { get; set; }
    public int QtyESellCusN3 { get; set; }
}

public class PlanEstimateOrderCreateReq
{
    public string? PLEOrdNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string MonthEstimate { get; set; } = DateTime.Today.ToString("yyyy-MM");
    public string? BusinessPlanCode { get; set; }
    public string? Remark { get; set; }
    public List<PlanEstimateOrderDetailInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Plan_EstimateOrder (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class PlanEstimateOrderUpdateReq
{
    public string? MonthEstimate { get; set; }
    public string? BusinessPlanCode { get; set; }
    public string? Remark { get; set; }
    public List<PlanEstimateOrderDetailInputItem>? Details { get; set; }
}

public interface IPlanEstimateOrderService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PlanEstimateOrder>> SearchAsync(PlanEstimateOrderSearchFilter filter);
    Task<PlanEstimateOrder?> GetByIdAsync(int id);
    Task<PlanEstimateOrder?> GetByPLEOrdNoAsync(string pleOrdNo);
    Task<List<PlanEstimateOrderDtl>> CalcDLAsync(string dealerCode, string monthEstimate);
    Task<PlanEstimateOrder> CreateDLAsync(PlanEstimateOrderCreateReq req, string user);
    Task<PlanEstimateOrder> UpdateDLAsync(string pleOrdNo, PlanEstimateOrderUpdateReq req, string user);
    Task DeleteDLAsync(string pleOrdNo, string user);
    Task<PlanEstimateOrder> Approve1HQAsync(string pleOrdNo, string? remark, string user);
    Task<PlanEstimateOrder> Approve2HQAsync(string pleOrdNo, string? remark, string user);
    Task<PlanEstimateOrder> CancelHQAsync(string pleOrdNo, string? remark, string user);
    Task<byte[]> ExportExcelAsync(PlanEstimateOrderSearchFilter filter);
}

public class PlanEstimateOrderService(AppDbContext db) : IPlanEstimateOrderService
{
    static PlanEstimateOrderService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}PLE";
        var existing = await db.PlanEstimateOrders.AsNoTracking()
            .Where(x => EF.Functions.Like(x.PLEOrdNo, $"{prefix}%"))
            .Select(x => x.PLEOrdNo).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<PlanEstimateOrder>> SearchAsync(PlanEstimateOrderSearchFilter f)
    {
        var q = db.PlanEstimateOrders.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.PLEOrdNo))
            q = q.Where(x => EF.Functions.Like(x.PLEOrdNo, $"%{f.PLEOrdNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.MonthEstimate))
        {
            var me = f.MonthEstimate.Trim();
            q = q.Where(x => x.MonthEstimate == me);
        }
        if (!string.IsNullOrWhiteSpace(f.BusinessPlanCode))
            q = q.Where(x => x.BusinessPlanCode != null && EF.Functions.Like(x.BusinessPlanCode, $"%{f.BusinessPlanCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.PLEOrdStatus))
        {
            var statuses = f.PLEOrdStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.PLEOrdStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.ModelCode, $"%{f.ModelCode.Trim()}%")));
        if (f.CreatedTimeFrom.HasValue)
            q = q.Where(x => x.CreatedDTime >= f.CreatedTimeFrom.Value.Date);
        if (f.CreatedTimeTo.HasValue)
            q = q.Where(x => x.CreatedDTime < f.CreatedTimeTo.Value.Date.AddDays(1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<PlanEstimateOrder>(items, total, idx, size);
    }

    public Task<PlanEstimateOrder?> GetByIdAsync(int id)
        => db.PlanEstimateOrders.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<PlanEstimateOrder?> GetByPLEOrdNoAsync(string pleOrdNo)
    {
        var key = (pleOrdNo ?? "").Trim();
        return db.PlanEstimateOrders.Include(x => x.Details)
            .FirstOrDefaultAsync(x => EF.Functions.Like(x.PLEOrdNo, key));
    }

    public async Task<List<PlanEstimateOrderDtl>> CalcDLAsync(string dealerCode, string monthEstimate)
    {
        var dl = (dealerCode ?? "").Trim().ToUpperInvariant();
        var cars = await db.CarCars.AsNoTracking()
            .Where(x => EF.Functions.Like(x.DealerCode, dl) && x.FlagActive == "1")
            .ToListAsync();

        var groups = cars.GroupBy(c => new { c.ModelCode, c.SpecCode, c.SpecDescription }).ToList();
        if (groups.Count == 0)
        {
            return
            [
                new PlanEstimateOrderDtl
                {
                    ModelCode = "BN7I-CKD",
                    SpecCode = "BN7I-STD-01",
                    MCS_SpecDescription = "Accent 1.5 AT Tiêu chuẩn",
                    QtyInStock = 2,
                    QtyEOrdN1 = 5,
                    QtyESellCusN0 = 4,
                    QtyESellCusN1 = 5,
                    QtyESellCusN2 = 6,
                    QtyESellCusN3 = 6
                }
            ];
        }

        return groups.Select(g => new PlanEstimateOrderDtl
        {
            ModelCode = g.Key.ModelCode ?? "BN7I-CKD",
            SpecCode = g.Key.SpecCode ?? "BN7I-STD-01",
            MCS_SpecDescription = g.Key.SpecDescription,
            QtyInStock = g.Count(x => x.DeliveryStatus == "F"),
            QtyOnWay = g.Count(x => x.DeliveryStatus != "F" && x.FlagMapVIN == "1"),
            QtyBOChuaXuatKho = g.Count(x => x.DeliveryStatus == "P" && x.FlagMapVIN == "1"),
            QtyBODangMapVIN = g.Count(x => x.FlagMapVIN != "1"),
            QtyOrdCarID = g.Count(),
            QtyEOrdN1 = Math.Max(1, g.Count()),
            QtyESellCusN0 = Math.Max(1, g.Count())
        }).ToList();
    }

    private static string NormalizeMonth(string? month)
    {
        var m = (month ?? "").Trim();
        if (m.Length >= 7 && DateTime.TryParseExact(m[..7] + "-01", "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var dt))
            return dt.ToString("yyyy-MM");
        throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_InvalidMonthEstimate", $"Tháng dự kiến '{month}' không hợp lệ (định dạng yyyy-MM).");
    }

    public async Task<PlanEstimateOrder> CreateDLAsync(PlanEstimateOrderCreateReq req, string user)
    {
        var pleOrdNo = string.IsNullOrWhiteSpace(req.PLEOrdNo) ? await GetSeqAsync() : req.PLEOrdNo.Trim().ToUpperInvariant();
        if (pleOrdNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_InvalidPLEOrdNo", $"Mã kế hoạch '{pleOrdNo}' phải >= 5 ký tự.");
        if (string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX", "Mã đại lý (DealerCode) không được trống.");

        var monthEst = NormalizeMonth(req.MonthEstimate);
        var curMonth = DateTime.Today.ToString("yyyy-MM");
        if (string.CompareOrdinal(monthEst, curMonth) < 0)
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_MonthEstimateBeforeSysDate", $"Tháng dự kiến '{monthEst}' không được nhỏ hơn tháng hiện tại '{curMonth}'.");

        var dealerCode = req.DealerCode.Trim().ToUpperInvariant();
        if (await db.PlanEstimateOrders.AnyAsync(x => x.DealerCode == dealerCode && x.MonthEstimate == monthEst
            && x.PLEOrdStatus != "R" && x.PLEOrdStatus != PlanEstimateOrderConst.Status.Cancel))
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_CheckOneMonthOnePlanActive", $"Đại lý '{dealerCode}' đã có kế hoạch hiệu lực trong tháng '{monthEst}'.", 409);

        if (await db.PlanEstimateOrders.AnyAsync(x => EF.Functions.Like(x.PLEOrdNo, pleOrdNo)))
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_PLEsOrdNoExist", $"Kế hoạch '{pleOrdNo}' đã tồn tại.", 409);

        var details = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
        if (details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_Input_Plan_EstimateOrderDtlTblNotFound", "Danh sách chi tiết Model/Spec không được trống.");

        var dup = details.GroupBy(d => $"{d.ModelCode.Trim().ToUpperInvariant()}|{d.SpecCode.Trim().ToUpperInvariant()}").FirstOrDefault(g => g.Count() > 1);
        if (dup != null)
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_Input_Plan_EstimateOrderDtlInvalid", $"Trùng cặp Model|Spec '{dup.Key}' trong chi tiết.");

        var now = DateTime.UtcNow;
        var entity = new PlanEstimateOrder
        {
            PLEOrdNo = pleOrdNo,
            DealerCode = req.DealerCode.Trim().ToUpperInvariant(),
            MonthEstimate = monthEst,
            BusinessPlanCode = req.BusinessPlanCode?.Trim(),
            CreatedDTime = now,
            CreatedBy = user,
            PLEOrdStatus = PlanEstimateOrderConst.Status.Pending,
            Remark = req.Remark?.Trim(),
            LUDateTime = now,
            LUBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = details.Select(d => MapDetail(pleOrdNo, d, PlanEstimateOrderConst.Status.Pending, now, user)).ToList()
        };

        db.PlanEstimateOrders.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PlanEstimateOrder> UpdateDLAsync(string pleOrdNo, PlanEstimateOrderUpdateReq req, string user)
    {
        var entity = await GetByPLEOrdNoAsync(pleOrdNo)
            ?? throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_PLEsOrdNoNotFound", $"Không tìm thấy kế hoạch '{pleOrdNo}'.", 404);

        if (entity.PLEOrdStatus != PlanEstimateOrderConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_InvalidPLEstimateOrderStatus", $"Chỉ được sửa kế hoạch ở trạng thái Chờ duyệt (P), hiện tại: '{entity.PLEOrdStatus}'.");

        if (req.MonthEstimate != null)
        {
            var monthEst = NormalizeMonth(req.MonthEstimate);
            var curMonth = DateTime.Today.ToString("yyyy-MM");
            if (string.CompareOrdinal(monthEst, curMonth) < 0)
                throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_MonthEstimateBeforeSysDate", $"Tháng dự kiến '{monthEst}' không được ở quá khứ.");
            if (monthEst != entity.MonthEstimate && await db.PlanEstimateOrders.AnyAsync(x => x.Id != entity.Id && x.DealerCode == entity.DealerCode && x.MonthEstimate == monthEst
                && x.PLEOrdStatus != "R" && x.PLEOrdStatus != PlanEstimateOrderConst.Status.Cancel))
                throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_CheckOneMonthOnePlanActive", $"Đại lý '{entity.DealerCode}' đã có kế hoạch hiệu lực trong tháng '{monthEst}'.", 409);
            entity.MonthEstimate = monthEst;
        }
        if (req.BusinessPlanCode != null) entity.BusinessPlanCode = req.BusinessPlanCode.Trim();
        if (req.Remark != null) entity.Remark = req.Remark.Trim();

        var now = DateTime.UtcNow;
        if (req.Details != null)
        {
            var validDetails = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.ModelCode) && !string.IsNullOrWhiteSpace(d.SpecCode)).ToList();
            if (validDetails.Count == 0)
                throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_Input_Plan_EstimateOrderDtlTblNotFound", "Danh sách chi tiết Model/Spec không được trống.");
            var dupUpd = validDetails.GroupBy(d => $"{d.ModelCode.Trim().ToUpperInvariant()}|{d.SpecCode.Trim().ToUpperInvariant()}").FirstOrDefault(g => g.Count() > 1);
            if (dupUpd != null)
                throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_Input_Plan_EstimateOrderDtlInvalid", $"Trùng cặp Model|Spec '{dupUpd.Key}' trong chi tiết.");
            db.PlanEstimateOrderDetails.RemoveRange(entity.Details);
            entity.Details.Clear();
            foreach (var d in validDetails)
                entity.Details.Add(MapDetail(entity.PLEOrdNo, d, entity.PLEOrdStatus, now, user));
        }

        entity.LUDateTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteDLAsync(string pleOrdNo, string user)
    {
        var entity = await GetByPLEOrdNoAsync(pleOrdNo)
            ?? throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_PLEsOrdNoNotFound", $"Không tìm thấy kế hoạch '{pleOrdNo}'.", 404);
        if (entity.PLEOrdStatus != PlanEstimateOrderConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_SaveX_InvalidPLEstimateOrderStatus", $"Chỉ được xóa kế hoạch ở trạng thái Chờ duyệt (P), hiện tại: '{entity.PLEOrdStatus}'.");

        db.PlanEstimateOrders.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<PlanEstimateOrder> Approve1HQAsync(string pleOrdNo, string? remark, string user)
    {
        var entity = await GetByPLEOrdNoAsync(pleOrdNo)
            ?? throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_PLEsOrdNoNotFound", $"Không tìm thấy kế hoạch '{pleOrdNo}'.", 404);
        if (entity.PLEOrdStatus != PlanEstimateOrderConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_StatusNotMatched", $"Kế hoạch '{entity.PLEOrdNo}' phải ở trạng thái P để duyệt cấp 1.");

        var now = DateTime.UtcNow;
        entity.PLEOrdStatus = PlanEstimateOrderConst.Status.Approved1;
        entity.Appr1DTime = now;
        entity.Appr1By = user;
        if (remark != null) entity.Remark = remark.Trim();
        entity.LUDateTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.PLEOrdDtlStatus = PlanEstimateOrderConst.Status.Approved1;
            d.LUDateTime = now;
            d.LUBy = user;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PlanEstimateOrder> Approve2HQAsync(string pleOrdNo, string? remark, string user)
    {
        var entity = await GetByPLEOrdNoAsync(pleOrdNo)
            ?? throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_PLEsOrdNoNotFound", $"Không tìm thấy kế hoạch '{pleOrdNo}'.", 404);
        if (entity.PLEOrdStatus != PlanEstimateOrderConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_StatusNotMatched", $"Kế hoạch '{entity.PLEOrdNo}' phải ở trạng thái A1 để duyệt cấp 2.");

        var now = DateTime.UtcNow;
        entity.PLEOrdStatus = PlanEstimateOrderConst.Status.Approved2;
        entity.Appr2DTime = now;
        entity.Appr2By = user;
        if (remark != null) entity.Remark = remark.Trim();
        entity.LUDateTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.PLEOrdDtlStatus = PlanEstimateOrderConst.Status.Approved2;
            d.LUDateTime = now;
            d.LUBy = user;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PlanEstimateOrder> CancelHQAsync(string pleOrdNo, string? remark, string user)
    {
        var entity = await GetByPLEOrdNoAsync(pleOrdNo)
            ?? throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_PLEsOrdNoNotFound", $"Không tìm thấy kế hoạch '{pleOrdNo}'.", 404);
        if (entity.PLEOrdStatus is not (PlanEstimateOrderConst.Status.Approved1 or PlanEstimateOrderConst.Status.Approved2))
            throw new CarDomainException("ErridNDMSSales.Plan_EstimateOrder_CheckDB_StatusNotMatched", $"Chỉ hủy duyệt được kế hoạch ở trạng thái A1 hoặc A2, hiện tại: '{entity.PLEOrdStatus}'.");

        var now = DateTime.UtcNow;
        entity.PLEOrdStatus = PlanEstimateOrderConst.Status.Pending;
        entity.Appr1DTime = null;
        entity.Appr1By = null;
        entity.Appr2DTime = null;
        entity.Appr2By = null;
        entity.CancelDTime = now;
        entity.CancelBy = user;
        if (remark != null) entity.Remark = remark.Trim();
        entity.LUDateTime = now;
        entity.LUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.PLEOrdDtlStatus = PlanEstimateOrderConst.Status.Pending;
            d.LUDateTime = now;
            d.LUBy = user;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<byte[]> ExportExcelAsync(PlanEstimateOrderSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Plan_EstimateOrder");
        var headers = new[] { "PLEOrdNo", "DealerCode", "MonthEstimate", "BusinessPlanCode", "PLEOrdStatus", "ModelCode", "SpecCode", "QtyInStock", "QtyEOrdN1", "QtyESellCusN0", "QtyESellCusN1", "Remark" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }
        int row = 2;
        foreach (var m in data.Items)
        {
            if (m.Details.Count == 0)
            {
                ws.Cells[row, 1].Value = m.PLEOrdNo;
                ws.Cells[row, 2].Value = m.DealerCode;
                ws.Cells[row, 3].Value = m.MonthEstimate;
                ws.Cells[row, 4].Value = m.BusinessPlanCode;
                ws.Cells[row, 5].Value = PlanEstimateOrderConst.Status.Get(m.PLEOrdStatus);
                ws.Cells[row, 12].Value = m.Remark;
                row++;
            }
            else
            {
                foreach (var d in m.Details)
                {
                    ws.Cells[row, 1].Value = m.PLEOrdNo;
                    ws.Cells[row, 2].Value = m.DealerCode;
                    ws.Cells[row, 3].Value = m.MonthEstimate;
                    ws.Cells[row, 4].Value = m.BusinessPlanCode;
                    ws.Cells[row, 5].Value = PlanEstimateOrderConst.Status.Get(m.PLEOrdStatus);
                    ws.Cells[row, 6].Value = d.ModelCode;
                    ws.Cells[row, 7].Value = d.SpecCode;
                    ws.Cells[row, 8].Value = d.QtyInStock;
                    ws.Cells[row, 9].Value = d.QtyEOrdN1;
                    ws.Cells[row, 10].Value = d.QtyESellCusN0;
                    ws.Cells[row, 11].Value = d.QtyESellCusN1;
                    ws.Cells[row, 12].Value = m.Remark;
                    row++;
                }
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private static PlanEstimateOrderDtl MapDetail(string pleOrdNo, PlanEstimateOrderDetailInputItem d, string status, DateTime now, string user) => new()
    {
        PLEOrdNo = pleOrdNo,
        ModelCode = d.ModelCode.Trim().ToUpperInvariant(),
        SpecCode = d.SpecCode.Trim().ToUpperInvariant(),
        MCS_SpecDescription = d.MCS_SpecDescription?.Trim(),
        QtySellCustomer = d.QtySellCustomer,
        QtySellDealer = d.QtySellDealer,
        QtyInStock = d.QtyInStock,
        QtyOnWay = d.QtyOnWay,
        QtyBuyDealer = d.QtyBuyDealer,
        QtyUnKnown = d.QtyUnKnown,
        QtyBOChuaXuatKho = d.QtyBOChuaXuatKho,
        QtyBODangMapVIN = d.QtyBODangMapVIN,
        QtyBOKhongVINQuaKhu = d.QtyBOKhongVINQuaKhu,
        QtyBOKhongVINHienTai = d.QtyBOKhongVINHienTai,
        QtyBOKhongVINTuongLai = d.QtyBOKhongVINTuongLai,
        QtyOrdCarID = d.QtyOrdCarID,
        QtyOrdNotCarID = d.QtyOrdNotCarID,
        QtyEOrdN1 = d.QtyEOrdN1,
        QtyESellCusN0 = d.QtyESellCusN0,
        QtyESellCusN1 = d.QtyESellCusN1,
        QtyESellCusN2 = d.QtyESellCusN2,
        QtyESellCusN3 = d.QtyESellCusN3,
        PLEOrdDtlStatus = status,
        LUDateTime = now,
        LUBy = user,
        LogLUDateTime = now,
        LogLUBy = user
    };
}
