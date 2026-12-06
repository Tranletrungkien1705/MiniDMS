using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc truy vấn cho màn hình Pivot Dự kiến có Lệnh xuất xe (port 1:1 FrmPivotDuKienCoLXX.cs).
/// </summary>
public class PivotLxxExpectFilterDto
{
    /// <summary>Từ ngày dự kiến có Lệnh xuất xe.</summary>
    public DateTime? DateFrom { get; set; }

    /// <summary>Đến ngày dự kiến có Lệnh xuất xe.</summary>
    public DateTime? DateTo { get; set; }

    /// <summary>Mã đại lý cần lọc.</summary>
    public string? DealerCode { get; set; }

    /// <summary>Mã dòng xe (ModelCode) cần lọc.</summary>
    public string? ModelCode { get; set; }

    /// <summary>Số khung VIN cần tìm kiếm gần đúng.</summary>
    public string? VIN { get; set; }

    /// <summary>Cờ dùng ngày dự kiến theo thanh toán cọc (CDOExpectedDatePM) thay cho ngày mặc định (CDOExpectedDateDF).</summary>
    public bool UseDepositDate { get; set; }

    /// <summary>Cờ tra cứu dữ liệu kho lưu trữ (CheckWH).</summary>
    public bool FlagDataWH { get; set; }

    /// <summary>Chỉ số trang hiện tại (bắt đầu từ 0).</summary>
    public int PageIndex { get; set; } = 0;

    /// <summary>Số bản ghi tối đa trên mỗi trang.</summary>
    public int PageSize { get; set; } = 50;
}

/// <summary>
/// Thông tin tổng hợp KPI đầu trang cho Pivot Dự kiến có Lệnh xuất xe.
/// </summary>
public class PivotLxxExpectSummaryDto
{
    /// <summary>Tổng số xe đủ điều kiện dự kiến có LXX.</summary>
    public int TotalCars { get; set; }

    /// <summary>Tổng giá trị xe thực tế (VNĐ).</summary>
    public decimal TotalUnitPriceActual { get; set; }

    /// <summary>Tổng tiền đặt cọc đã thu (VNĐ).</summary>
    public decimal TotalDepositPaid { get; set; }

    /// <summary>Tổng giá trị bảo lãnh ngân hàng (VNĐ).</summary>
    public decimal TotalGuaranteeValue { get; set; }

    /// <summary>Tỷ lệ hoàn thành nghĩa vụ thanh toán trung bình (%).</summary>
    public decimal AvgDutyCompletedPercent { get; set; }
}

/// <summary>
/// Dòng tổng hợp Pivot theo Đại lý × Model × Spec × Màu × Ngày dự kiến LXX.
/// </summary>
public class PivotLxxExpectMatrixRowDto
{
    /// <summary>Mã đại lý.</summary>
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý.</summary>
    public string DealerName { get; set; } = "";

    /// <summary>Mã dòng xe.</summary>
    public string ModelCode { get; set; } = "";

    /// <summary>Mã đặc tả xe.</summary>
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả đặc tả xe.</summary>
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu xe.</summary>
    public string? ColorCode { get; set; }

    /// <summary>Tên màu ngoại thất tiếng Việt.</summary>
    public string? ColorNameVN { get; set; }

    /// <summary>Ngày dự kiến có Lệnh xuất xe (theo DF hoặc PM tùy cờ UseDepositDate).</summary>
    public DateTime? ExpectedDate { get; set; }

    /// <summary>Số lượng xe (MYTOTAL).</summary>
    public int TotalCars { get; set; }

    /// <summary>Tổng giá trị xe thực tế.</summary>
    public decimal TotalUnitPriceActual { get; set; }

    /// <summary>Tổng tiền đặt cọc.</summary>
    public decimal TotalDepositAmount { get; set; }

    /// <summary>Tổng giá trị bảo lãnh.</summary>
    public decimal TotalGuaranteeAmount { get; set; }

    /// <summary>Tỷ lệ hoàn thành nghĩa vụ trung bình (%).</summary>
    public decimal AvgDutyCompletedPercent { get; set; }
}

/// <summary>
/// Dòng chi tiết xe dự kiến có LXX kèm đầy đủ các tỷ lệ % theo FrmPivotDuKienCoLXX.cs.
/// </summary>
public class PivotLxxExpectRowDto
{
    /// <summary>Mã xe nội bộ CarID.</summary>
    public string? CarId { get; set; }

    /// <summary>Số khung VIN.</summary>
    public string? VIN { get; set; }

    /// <summary>Số đơn hàng gốc.</summary>
    public string? SOCode { get; set; }

    /// <summary>Mã đại lý.</summary>
    public string? DealerCode { get; set; }

    /// <summary>Tên đại lý.</summary>
    public string? DealerName { get; set; }

    /// <summary>Mã dòng xe.</summary>
    public string? ModelCode { get; set; }

    /// <summary>Mã phiên bản xe.</summary>
    public string? SpecCode { get; set; }

    /// <summary>Mô tả phiên bản xe.</summary>
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu xe.</summary>
    public string? ColorCode { get; set; }

    /// <summary>Tên màu tiếng Việt.</summary>
    public string? ColorNameVN { get; set; }

    /// <summary>Ngày dự kiến LXX mặc định (CDOExpectedDateDF).</summary>
    public DateTime? CDOExpectedDateDF { get; set; }

    /// <summary>Ngày dự kiến LXX theo thanh toán cọc (CDOExpectedDatePM).</summary>
    public DateTime? CDOExpectedDatePM { get; set; }

    /// <summary>Ngày dự kiến LXX đang hiển thị theo tùy chọn chkTTCoc.</summary>
    public DateTime? LXXExpectedDate { get; set; }

    /// <summary>Giá bán thực tế (VNĐ).</summary>
    public decimal UnitPriceActual { get; set; }

    /// <summary>Tổng tiền thanh toán cọc đã nhận.</summary>
    public decimal PMPDAmountTotalDeposit { get; set; }

    /// <summary>Giá trị bảo lãnh ngân hàng.</summary>
    public decimal PMGDGuaranteeValue { get; set; }

    /// <summary>Tổng tiền đã thanh toán theo bảo lãnh.</summary>
    public decimal PMPDAmountTotalGuarantee { get; set; }

    /// <summary>Tỷ lệ % thanh toán đặt cọc (PAYMENT_DEPOSIT_PERCENT).</summary>
    public decimal PaymentDepositPercent { get; set; }

    /// <summary>Tỷ lệ % bảo lãnh ngân hàng (GRT_PERCENT).</summary>
    public decimal GrtPercent { get; set; }

    /// <summary>Tỷ lệ % hoàn thành nghĩa vụ (DUTYCOMPLETED_PERCENT).</summary>
    public decimal DutyCompletedPercent { get; set; }

    /// <summary>Tỷ lệ % hoàn thành nghĩa vụ sau điều chỉnh (DUTYCOMPLETED_PERCENT_AF).</summary>
    public decimal DutyCompletedPercentAF { get; set; }

    /// <summary>Số tiền bảo lãnh còn lại chưa thanh toán (GRT_PAYMENT_LEFT).</summary>
    public decimal GrtPaymentLeft { get; set; }

    /// <summary>Trạng thái thanh toán.</summary>
    public string? PaymentStatus { get; set; }
}

/// <summary>
/// Kết quả tổng hợp Pivot + Chi tiết cho màn hình FrmPivotDuKienCoLXX.
/// </summary>
public class PivotLxxExpectResultDto
{
    /// <summary>Các chỉ số KPI tổng quan.</summary>
    public PivotLxxExpectSummaryDto Summary { get; set; } = new();

    /// <summary>Danh sách dòng tổng hợp Pivot theo Đại lý × Model × Ngày dự kiến.</summary>
    public List<PivotLxxExpectMatrixRowDto> MatrixRows { get; set; } = [];

    /// <summary>Danh sách chi tiết phân trang từng xe.</summary>
    public PagedResult<PivotLxxExpectRowDto> Details { get; set; } = new([], 0, 0, 50);
}

/// <summary>
/// Giao diện dịch vụ nghiệp vụ cho màn hình Pivot Dự kiến có Lệnh xuất xe (FrmPivotDuKienCoLXX.cs).
/// </summary>
public interface IPivotLxxExpectService
{
    /// <summary>Truy vấn bảng tổng hợp Pivot và chi tiết xe dự kiến có Lệnh xuất xe.</summary>
    Task<PivotLxxExpectResultDto> GetPivotAsync(PivotLxxExpectFilterDto filter);

    /// <summary>Xuất CSV bảng tổng hợp Pivot dự kiến có Lệnh xuất xe.</summary>
    Task<byte[]> ExportPivotCsvAsync(PivotLxxExpectFilterDto filter);

    /// <summary>Xuất CSV danh sách chi tiết từng xe dự kiến có Lệnh xuất xe.</summary>
    Task<byte[]> ExportDetailCsvAsync(PivotLxxExpectFilterDto filter);
}

/// <summary>
/// Dịch vụ xử lý Pivot Dự kiến có Lệnh xuất xe — tuân thủ SRP, tái sử dụng IRptCarDeliveryOrderExpectService.
/// </summary>
public class PivotLxxExpectService(
    AppDbContext db,
    IRptCarDeliveryOrderExpectService expectSvc) : IPivotLxxExpectService
{
    private async Task<List<PivotLxxExpectRowDto>> BuildRowsAsync(PivotLxxExpectFilterDto f)
    {
        var baseFilter = new RptCarDeliveryOrderExpectSearchFilter
        {
            DateFrom = f.DateFrom,
            DateTo = f.DateTo,
            DealerCode = f.DealerCode,
            ModelCode = f.ModelCode,
            VIN = f.VIN,
            FlagDataWH = f.FlagDataWH ? "1" : "0",
            PageIndex = 0,
            PageSize = 500
        };
        var baseRes = await expectSvc.SearchAsync(baseFilter);
        var items = baseRes.Items;

        var dealerMap = await db.MstDealers.AsNoTracking()
            .ToDictionaryAsync(d => d.DealerCode, d => d.DealerName, StringComparer.OrdinalIgnoreCase);
        var colorMap = await db.MstCarColors.AsNoTracking()
            .GroupBy(c => new { c.ModelCode, c.ColorCode })
            .ToDictionaryAsync(
                g => $"{g.Key.ModelCode}|{g.Key.ColorCode}",
                g => g.First().ColorExtNameVN ?? g.First().Color_Int_Ext_VN ?? g.Key.ColorCode,
                StringComparer.OrdinalIgnoreCase);

        return items.Select(x =>
        {
            var dealerCode = x.DEALERCODE ?? x.MDDEALERCODE ?? "";
            var dealerName = dealerMap.TryGetValue(dealerCode, out var dn) ? dn : (x.MDDEALERNAME ?? dealerCode);
            var colorKey = $"{x.MODELCODE}|{x.COLORCODE}";
            var colorVn = colorMap.TryGetValue(colorKey, out var cn) ? cn : x.COLORCODE;
            var expDate = f.UseDepositDate ? (x.CDOEXPECTEDDATEPM ?? x.CDOEXPECTEDDATEDF) : (x.CDOEXPECTEDDATEDF ?? x.CDOEXPECTEDDATEPM);

            return new PivotLxxExpectRowDto
            {
                CarId = x.CARID,
                VIN = x.CVVIN ?? x.VIN,
                SOCode = x.OSOSOCODE ?? x.SOCODE,
                DealerCode = dealerCode,
                DealerName = dealerName,
                ModelCode = x.MODELCODE,
                SpecCode = x.MCSSPECCODE ?? x.SPECCODE,
                SpecDescription = x.MCSSPECDESCRIPTION,
                ColorCode = x.COLORCODE,
                ColorNameVN = colorVn,
                CDOExpectedDateDF = x.CDOEXPECTEDDATEDF,
                CDOExpectedDatePM = x.CDOEXPECTEDDATEPM,
                LXXExpectedDate = expDate,
                UnitPriceActual = x.UNITPRICEACTUAL,
                PMPDAmountTotalDeposit = x.PMPDAMOUNTTOTAL,
                PMGDGuaranteeValue = x.PMGDGUARANTEEVALUE,
                PMPDAmountTotalGuarantee = x.PMPDAMOUNTTOTAL_GUARANTEE,
                PaymentDepositPercent = x.PAYMENT_DEPOSIT_PERCENT,
                GrtPercent = x.GRT_PERCENT,
                DutyCompletedPercent = x.DUTYCOMPLETED_PERCENT,
                DutyCompletedPercentAF = x.DUTYCOMPLETED_PERCENT_AF,
                GrtPaymentLeft = x.GRT_PAYMENT_LEFT,
                PaymentStatus = x.PAYMENTSTATUS
            };
        }).ToList();
    }

    private static List<PivotLxxExpectMatrixRowDto> BuildMatrix(List<PivotLxxExpectRowDto> rows)
        => rows.GroupBy(r => new
        {
            DealerCode = r.DealerCode ?? "",
            DealerName = r.DealerName ?? "",
            ModelCode = r.ModelCode ?? "",
            SpecCode = r.SpecCode ?? "",
            r.SpecDescription,
            r.ColorCode,
            r.ColorNameVN,
            ExpectedDate = r.LXXExpectedDate?.Date
        })
        .Select(g => new PivotLxxExpectMatrixRowDto
        {
            DealerCode = g.Key.DealerCode,
            DealerName = g.Key.DealerName,
            ModelCode = g.Key.ModelCode,
            SpecCode = g.Key.SpecCode,
            SpecDescription = g.Key.SpecDescription,
            ColorCode = g.Key.ColorCode,
            ColorNameVN = g.Key.ColorNameVN,
            ExpectedDate = g.Key.ExpectedDate,
            TotalCars = g.Count(),
            TotalUnitPriceActual = g.Sum(x => x.UnitPriceActual),
            TotalDepositAmount = g.Sum(x => x.PMPDAmountTotalDeposit),
            TotalGuaranteeAmount = g.Sum(x => x.PMGDGuaranteeValue),
            AvgDutyCompletedPercent = Math.Round(g.Average(x => x.DutyCompletedPercent), 2)
        })
        .OrderBy(x => x.ExpectedDate ?? DateTime.MaxValue)
        .ThenBy(x => x.DealerCode)
        .ThenBy(x => x.ModelCode)
        .ToList();

    /// <inheritdoc />
    public async Task<PivotLxxExpectResultDto> GetPivotAsync(PivotLxxExpectFilterDto filter)
    {
        var rows = await BuildRowsAsync(filter);
        var matrix = BuildMatrix(rows);
        var paged = TurboBWave1ReportHelper.PageList(rows, filter.PageIndex, filter.PageSize);

        return new PivotLxxExpectResultDto
        {
            Summary = new PivotLxxExpectSummaryDto
            {
                TotalCars = rows.Count,
                TotalUnitPriceActual = rows.Sum(x => x.UnitPriceActual),
                TotalDepositPaid = rows.Sum(x => x.PMPDAmountTotalDeposit),
                TotalGuaranteeValue = rows.Sum(x => x.PMGDGuaranteeValue),
                AvgDutyCompletedPercent = rows.Count > 0 ? Math.Round(rows.Average(x => x.DutyCompletedPercent), 2) : 0m
            },
            MatrixRows = matrix,
            Details = paged
        };
    }

    /// <inheritdoc />
    public async Task<byte[]> ExportPivotCsvAsync(PivotLxxExpectFilterDto filter)
    {
        var rows = await BuildRowsAsync(filter);
        var matrix = BuildMatrix(rows);
        return TurboBWave1ReportHelper.BuildCsv(matrix,
            ("DealerCode", r => r.DealerCode),
            ("DealerName", r => r.DealerName),
            ("ModelCode", r => r.ModelCode),
            ("SpecCode", r => r.SpecCode),
            ("SpecDescription", r => r.SpecDescription),
            ("ColorCode", r => r.ColorCode),
            ("ColorNameVN", r => r.ColorNameVN),
            ("ExpectedDate", r => r.ExpectedDate?.ToString("yyyy-MM-dd")),
            ("TotalCars", r => r.TotalCars),
            ("TotalUnitPriceActual", r => r.TotalUnitPriceActual),
            ("TotalDepositAmount", r => r.TotalDepositAmount),
            ("TotalGuaranteeAmount", r => r.TotalGuaranteeAmount),
            ("AvgDutyCompletedPercent", r => r.AvgDutyCompletedPercent));
    }

    /// <inheritdoc />
    public async Task<byte[]> ExportDetailCsvAsync(PivotLxxExpectFilterDto filter)
    {
        var rows = await BuildRowsAsync(filter);
        return TurboBWave1ReportHelper.BuildCsv(rows,
            ("CarId", r => r.CarId),
            ("VIN", r => r.VIN),
            ("SOCode", r => r.SOCode),
            ("DealerCode", r => r.DealerCode),
            ("DealerName", r => r.DealerName),
            ("ModelCode", r => r.ModelCode),
            ("SpecCode", r => r.SpecCode),
            ("SpecDescription", r => r.SpecDescription),
            ("ColorCode", r => r.ColorCode),
            ("ColorNameVN", r => r.ColorNameVN),
            ("LXXExpectedDate", r => r.LXXExpectedDate?.ToString("yyyy-MM-dd")),
            ("UnitPriceActual", r => r.UnitPriceActual),
            ("PaymentDepositPercent", r => r.PaymentDepositPercent),
            ("GrtPercent", r => r.GrtPercent),
            ("DutyCompletedPercent", r => r.DutyCompletedPercent),
            ("DutyCompletedPercentAF", r => r.DutyCompletedPercentAF),
            ("GrtPaymentLeft", r => r.GrtPaymentLeft));
    }
}
