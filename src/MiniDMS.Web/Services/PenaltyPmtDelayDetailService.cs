using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

/// <summary>
/// DTO chi tiết từng xe tính phạt chậm thanh toán (port 1:1 Rpt_Car_Car_CalcDateTTC trong FrmRptPenaltyPmtDelay.cs).
/// </summary>
public class RptPenaltyPmtDelayDetailDto
{
    /// <summary>Mã xe nội bộ CarID.</summary>
    public string CarId { get; set; } = "";

    /// <summary>Mã đại lý.</summary>
    public string DealerCode { get; set; } = "";

    /// <summary>Số đơn hàng gốc.</summary>
    public string? SOCode { get; set; }

    /// <summary>Số khung VIN.</summary>
    public string? VIN { get; set; }

    /// <summary>Mã dòng xe.</summary>
    public string? ModelCode { get; set; }

    /// <summary>Mô tả phiên bản xe.</summary>
    public string? SpecDescription { get; set; }

    /// <summary>Ngày xác nhận đơn hàng cấp 2.</summary>
    public DateTime? OSO_ApprovedDate2 { get; set; }

    /// <summary>Ngày hết hạn thanh toán đặt cọc.</summary>
    public DateTime? OSOD_DepositDutyEndDate { get; set; }

    /// <summary>Ngày hết hạn phát hành bảo lãnh.</summary>
    public DateTime? OSOD_GrtEndDate { get; set; }

    /// <summary>Ngày hoàn thành thanh toán tối thiểu CKD 15% / CBU 30%.</summary>
    public DateTime? CMP1_PaymentEndDate_CBU30_CKD15 { get; set; }

    /// <summary>Ngày phát hành bảo lãnh ngân hàng.</summary>
    public DateTime? PMG_DateOpen { get; set; }

    /// <summary>Ngày bắt đầu hiệu lực bảo lãnh.</summary>
    public DateTime? PMGD_DateStart { get; set; }

    /// <summary>Ngày kết thúc hiệu lực bảo lãnh.</summary>
    public DateTime? PMGD_DateEnd { get; set; }

    /// <summary>Ngày thanh toán tối thiểu 60% giá trị xe.</summary>
    public DateTime? CMP1_60_PaymentEndDate { get; set; }

    /// <summary>Ngày hủy xe nếu có.</summary>
    public DateTime? CC_CarCancelDate { get; set; }

    /// <summary>Ngày hoàn tất thanh toán 100% giá trị xe.</summary>
    public DateTime? TotalCompletedDate { get; set; }

    /// <summary>Ngày duyệt lệnh xuất xe cấp 2.</summary>
    public DateTime? CDO_ApprovedDate2 { get; set; }

    /// <summary>Giá bán thực tế cuối cùng.</summary>
    public decimal CC_UnitPriceActual { get; set; }

    /// <summary>Số ngày chậm thanh toán đặt cọc.</summary>
    public int QtyDateDelayPmtCoc { get; set; }

    /// <summary>Số ngày chậm phát hành bảo lãnh.</summary>
    public int QtyDateDelayOpenGrm { get; set; }

    /// <summary>Số ngày chậm thanh toán bảo lãnh.</summary>
    public int QtyDateDelayPmtGrm { get; set; }

    /// <summary>Số ngày chậm hoàn thành thanh toán 100%.</summary>
    public int QtyDateDelay100Pmt { get; set; }

    /// <summary>Tổng số ngày phạt thanh toán chậm.</summary>
    public int TotalDatePenalty { get; set; }

    /// <summary>Số tiền phạt thanh toán chậm (VNĐ).</summary>
    public decimal AmountPenaltyTTC { get; set; }

    /// <summary>Tỷ lệ % chậm thanh toán cọc.</summary>
    public decimal TotalPercentDelayPmtCoc { get; set; }

    /// <summary>Cờ hủy xe sớm.</summary>
    public string? FlagEarlyCancel { get; set; }
}

/// <summary>
/// Giao diện dịch vụ tra cứu chi tiết từng xe cho Báo cáo tính phạt chậm thanh toán (FrmRptPenaltyPmtDelay.cs).
/// </summary>
public interface IPenaltyPmtDelayDetailService
{
    /// <summary>Truy vấn danh sách chi tiết từng xe tính phạt chậm thanh toán.</summary>
    Task<PagedResult<RptPenaltyPmtDelayDetailDto>> SearchDetailAsync(RptPenaltyPmtDelaySearchFilter filter);

    /// <summary>Xuất tệp CSV chi tiết từng xe tính phạt chậm thanh toán.</summary>
    Task<byte[]> ExportDetailCsvAsync(RptPenaltyPmtDelaySearchFilter filter);
}

/// <summary>
/// Dịch vụ tính toán chi tiết từng xe phạt chậm thanh toán (port 1:1 FrmRptPenaltyPmtDelay.cs).
/// </summary>
public class PenaltyPmtDelayDetailService(AppDbContext db) : IPenaltyPmtDelayDetailService
{
    private async Task<List<RptPenaltyPmtDelayDetailDto>> QueryDetailsAsync(RptPenaltyPmtDelaySearchFilter f)
    {
        TurboBWave3ReportHelper.ValidateDateRange(f.ApprovedDate2From, f.ApprovedDate2To,
            TurboBWave3Errors.Rpt_PenaltyPmtDelay_Get, "ngày xác nhận đơn hàng");

        var soQ = db.OrdSalesOrderRoots.AsNoTracking()
            .Where(s => s.SORStatus != OrdSalesOrderRootConst.Status.Cancel && s.SORStatus != OrdSalesOrderRootConst.Status.Pending);

        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var pat = TurboBWave3ReportHelper.LikePat(f.SOCode);
            soQ = soQ.Where(s => EF.Functions.Like(s.SORCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCodeInput))
        {
            var dc = f.DealerCodeInput.Trim();
            soQ = soQ.Where(s => s.DealerCode == dc);
        }
        if (f.ApprovedDate2From.HasValue)
        {
            var df = f.ApprovedDate2From.Value.Date;
            soQ = soQ.Where(s => (s.ApprDTime ?? s.LUDTime) >= df);
        }
        if (f.ApprovedDate2To.HasValue)
        {
            var dt = f.ApprovedDate2To.Value.Date.AddDays(1).AddTicks(-1);
            soQ = soQ.Where(s => (s.ApprDTime ?? s.LUDTime) <= dt);
        }

        var orders = await soQ.ToDictionaryAsync(s => s.SORCode, s => s);
        if (orders.Count == 0) return [];

        var soKeys = orders.Keys.ToHashSet();
        var carsQ = db.CarCars.AsNoTracking()
            .Where(c => c.SOCode != null && soKeys.Contains(c.SOCode) && (c.PaymentStatus == "F" || c.CarCancelDate != null));

        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
        {
            var fh = f.FlagisHTC.Trim().ToUpperInvariant() switch
            {
                "HTC" => "1",
                "HTV" => "2",
                _ => f.FlagisHTC.Trim()
            };
            carsQ = carsQ.Where(c => c.FlagisHTC == fh);
        }
        if (!string.IsNullOrWhiteSpace(f.TTCStatus))
        {
            var ttc = f.TTCStatus.Trim();
            carsQ = carsQ.Where(c => c.FlagPmtDelayDone == ttc);
        }

        var cars = await carsQ.OrderBy(c => c.SOCode).ThenBy(c => c.CarId).AsNoTracking().ToListAsync();
        var carIds = cars.Select(c => c.CarId).ToHashSet();

        var pmts = await db.PmtPaymentDetails.AsNoTracking()
            .Include(p => p.Payment)
            .Where(p => p.Payment != null && p.Payment.PaymentStatus == CarCarConst.Stage.Finished && carIds.Contains(p.CarId))
            .ToListAsync();
        var pmtByCar = pmts.GroupBy(p => p.CarId)
            .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Payment!.PaymentEndDate ?? x.Payment!.CreatedDate).ToList());

        var grts = await db.PmtGuaranteeDetails.AsNoTracking()
            .Include(g => g.Guarantee)
            .Where(g => g.Guarantee != null && (g.GuaranteeDetailStatus == "A" || g.GuaranteeDetailStatus == "F") && carIds.Contains(g.CarId))
            .ToListAsync();
        var grtByCar = grts.GroupBy(g => g.CarId).ToDictionary(g => g.Key, g => g.First());

        var cdos = await db.CarDeliveryOrderDetails.AsNoTracking()
            .Include(d => d.DeliveryOrder)
            .Where(d => d.DeliveryOrder != null && d.ConfirmStatus != "R" && d.ConfirmStatus != "C" && carIds.Contains(d.CarId))
            .ToListAsync();
        var cdoByCar = cdos.GroupBy(d => d.CarId).ToDictionary(g => g.Key, g => g.First());

        const decimal penaltyPercent = 18m;
        var list = new List<RptPenaltyPmtDelayDetailDto>();

        foreach (var c in cars)
        {
            orders.TryGetValue(c.SOCode ?? "", out var so);
            var cPmts = pmtByCar.GetValueOrDefault(c.CarId, []);
            grtByCar.TryGetValue(c.CarId, out var gd);
            cdoByCar.TryGetValue(c.CarId, out var cdo);

            var totalUnit = c.UnitPriceActual;
            var minRatio = string.Equals(c.AssemblyStatus, "CKD", StringComparison.OrdinalIgnoreCase) ? 0.15m : 0.30m;

            DateTime? minPmtDate = null, pmt60Date = null, pmt100Date = null;
            decimal acc = 0m, accDep = 0m;
            foreach (var p in cPmts)
            {
                acc += p.Amount;
                if (string.IsNullOrEmpty(p.GuaranteeNo))
                {
                    accDep += p.Amount;
                    if (minPmtDate == null && totalUnit > 0 && accDep >= minRatio * totalUnit) minPmtDate = p.Payment?.PaymentEndDate;
                }
                if (pmt60Date == null && totalUnit > 0 && acc >= 0.60m * totalUnit) pmt60Date = p.Payment?.PaymentEndDate;
                if (pmt100Date == null && totalUnit > 0 && acc >= totalUnit) pmt100Date = p.Payment?.PaymentEndDate;
            }

            int delayCoc = 0, delayOpen = 0, delayGrm = 0, delay100 = 0;
            var dateOpen = gd?.Guarantee?.DateOpen;
            if (dateOpen.HasValue)
            {
                if (c.DepositDutyEndDate.HasValue && (minPmtDate ?? c.CarCancelDate).HasValue)
                    delayCoc = Math.Max(0, ((minPmtDate ?? c.CarCancelDate)!.Value.Date - c.DepositDutyEndDate.Value.Date).Days);
                if (c.GrtEndDate.HasValue)
                    delayOpen = Math.Max(0, (dateOpen.Value.Date - c.GrtEndDate.Value.Date).Days);
                if (gd?.DateEnd != null && (pmt100Date ?? c.CarCancelDate).HasValue)
                    delayGrm = Math.Max(0, ((pmt100Date ?? c.CarCancelDate)!.Value.Date - gd.DateEnd.Value.Date).Days);
            }
            else if (c.GrtEndDate.HasValue && (pmt100Date ?? c.CarCancelDate).HasValue)
            {
                delay100 = Math.Max(0, ((pmt100Date ?? c.CarCancelDate)!.Value.Date - c.GrtEndDate.Value.Date).Days);
            }

            var totalDelay = delayCoc + delayOpen + delayGrm + delay100;
            var penaltyAmt = Math.Round(totalDelay * ((penaltyPercent / 100m) / 360m) * totalUnit, 2);
            var paidPct = totalUnit > 0 ? Math.Round(accDep * 100m / totalUnit, 2) : 0m;
            var reqPct = minRatio * 100m;

            list.Add(new RptPenaltyPmtDelayDetailDto
            {
                CarId = c.CarId,
                DealerCode = c.DealerCode,
                SOCode = c.SOCode,
                VIN = c.VIN,
                ModelCode = c.ModelCode,
                SpecDescription = c.SpecDescription,
                OSO_ApprovedDate2 = so?.ApprDTime,
                OSOD_DepositDutyEndDate = c.DepositDutyEndDate,
                OSOD_GrtEndDate = c.GrtEndDate,
                CMP1_PaymentEndDate_CBU30_CKD15 = minPmtDate,
                PMG_DateOpen = dateOpen,
                PMGD_DateStart = gd?.DateStart,
                PMGD_DateEnd = gd?.DateEnd,
                CMP1_60_PaymentEndDate = pmt60Date,
                CC_CarCancelDate = c.CarCancelDate,
                TotalCompletedDate = pmt100Date ?? c.TotalCompletedDate,
                CDO_ApprovedDate2 = cdo?.DeliveryOrder?.ApprovedDate2,
                CC_UnitPriceActual = c.UnitPriceActual,
                QtyDateDelayPmtCoc = delayCoc,
                QtyDateDelayOpenGrm = delayOpen,
                QtyDateDelayPmtGrm = delayGrm,
                QtyDateDelay100Pmt = delay100,
                TotalDatePenalty = totalDelay,
                AmountPenaltyTTC = penaltyAmt,
                TotalPercentDelayPmtCoc = Math.Max(0m, reqPct - paidPct),
                FlagEarlyCancel = c.FlagEarlyCancel
            });
        }

        return list;
    }

    /// <inheritdoc />
    public async Task<PagedResult<RptPenaltyPmtDelayDetailDto>> SearchDetailAsync(RptPenaltyPmtDelaySearchFilter filter)
        => TurboBWave3ReportHelper.PageList(await QueryDetailsAsync(filter), filter.PageIndex, filter.PageSize);

    /// <inheritdoc />
    public async Task<byte[]> ExportDetailCsvAsync(RptPenaltyPmtDelaySearchFilter filter)
        => TurboBWave3ReportHelper.BuildCsv(await QueryDetailsAsync(filter),
            ("CarId", r => r.CarId),
            ("DealerCode", r => r.DealerCode),
            ("SOCode", r => r.SOCode),
            ("VIN", r => r.VIN),
            ("ModelCode", r => r.ModelCode),
            ("SpecDescription", r => r.SpecDescription),
            ("CC_UnitPriceActual", r => r.CC_UnitPriceActual),
            ("QtyDateDelayPmtCoc", r => r.QtyDateDelayPmtCoc),
            ("QtyDateDelayOpenGrm", r => r.QtyDateDelayOpenGrm),
            ("QtyDateDelayPmtGrm", r => r.QtyDateDelayPmtGrm),
            ("QtyDateDelay100Pmt", r => r.QtyDateDelay100Pmt),
            ("TotalDatePenalty", r => r.TotalDatePenalty),
            ("AmountPenaltyTTC", r => r.AmountPenaltyTTC),
            ("TotalPercentDelayPmtCoc", r => r.TotalPercentDelayPmtCoc));
}
