using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace MiniDMS.Controllers;

/// <summary>
/// API xuất dữ liệu bảng và báo cáo tổng hợp DMS ra PDF (QuestPDF) và Excel (.xlsx via EPPlus).
/// </summary>
[ApiController]
[Route("api/v1/export")]
[Authorize]
public partial class ApiExportPdfController(AppDbContext db) : ControllerBase
{
    private const int MaxColumns = 50;
    private const int MaxRows = 5000;
    private static readonly string PdfFont = OperatingSystem.IsLinux() ? "DejaVu Sans" : "Arial";

    private static readonly Color NavyColor = Color.FromHex("#002C5F");
    private static readonly Color AccentColor = Color.FromHex("#E8620A");
    private static readonly Color SlateDark = Color.FromHex("#0F172A");
    private static readonly Color SlateMuted = Color.FromHex("#64748B");
    private static readonly Color BorderLight = Color.FromHex("#CBD5E1");
    private static readonly Color ZebraLight = Color.FromHex("#F8FAFC");
    private static readonly Color CardBg = Color.FromHex("#F1F5F9");

    static ApiExportPdfController()
    {
        QuestPDF.Settings.License = LicenseType.Community;
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    }

    public sealed record TablePdfExportRequest(
        string? Title,
        string? Subtitle,
        List<string>? Columns,
        List<List<string?>>? Rows);

    public sealed record TableXlsxExportRequest(
        string? Title,
        string? SheetName,
        List<string>? Columns,
        List<List<string?>>? Rows);

    /// <summary>
    /// POST /api/v1/export/table.pdf — Xuất bảng bất kỳ ra PDF A4 chuẩn tiếng Việt (tự động Landscape khi > 6 cột).
    /// </summary>
    [HttpPost("table.pdf")]
    public IActionResult ExportTablePdf([FromBody] TablePdfExportRequest? req)
    {
        if (req?.Columns == null || req.Columns.Count == 0)
            return BadRequest(new { error = "Cần ít nhất 1 cột dữ liệu để xuất PDF." });

        var columns = req.Columns
            .Take(MaxColumns)
            .Select((c, idx) => string.IsNullOrWhiteSpace(c) ? $"Cột {idx + 1}" : c.Trim())
            .ToList();

        var rows = NormalizeRows(req.Rows, columns.Count);
        var title = string.IsNullOrWhiteSpace(req.Title) ? "Báo cáo dữ liệu MiniDMS" : req.Title.Trim();
        var subtitle = string.IsNullOrWhiteSpace(req.Subtitle)
            ? $"Số cột: {columns.Count} · Số dòng: {rows.Count:N0}"
            : req.Subtitle.Trim();
        var exportedAt = DateTime.Now;
        var landscape = columns.Count > 6;
        var fontSize = columns.Count switch
        {
            > 16 => 6.5f,
            > 10 => 7.5f,
            _ => 8.5f
        };

        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(landscape ? PageSizes.A4.Landscape() : PageSizes.A4);
                page.Margin(1.2f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(fontSize).FontColor(SlateDark));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().Text("MINIDMS · HỆ THỐNG QUẢN LÝ PHÂN PHỐI Ô TÔ")
                                .FontSize(8).Bold().FontColor(AccentColor);
                            left.Item().PaddingTop(2).Text(title)
                                .FontSize(14).Bold().FontColor(NavyColor);
                            left.Item().PaddingTop(1).Text(subtitle)
                                .FontSize(8.5f).FontColor(SlateMuted);
                        });
                        row.ConstantItem(150).AlignRight().Column(right =>
                        {
                            right.Item().AlignRight().Text($"Ngày xuất: {exportedAt:dd/MM/yyyy HH:mm}")
                                .FontSize(8).FontColor(SlateMuted);
                            right.Item().AlignRight().Text($"Khổ giấy: A4 {(landscape ? "Ngang" : "Dọc")}")
                                .FontSize(8).FontColor(SlateMuted);
                        });
                    });
                    col.Item().PaddingTop(6).LineHorizontal(1.5f).LineColor(NavyColor);
                });

                page.Content().PaddingVertical(8).Column(content =>
                {
                    content.Item().Table(table =>
                    {
                        table.ColumnsDefinition(def =>
                        {
                            for (int i = 0; i < columns.Count; i++)
                                def.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            foreach (var colName in columns)
                            {
                                header.Cell()
                                    .Background(NavyColor)
                                    .Border(0.5f).BorderColor(NavyColor)
                                    .PaddingVertical(5).PaddingHorizontal(4)
                                    .Text(colName)
                                    .FontSize(fontSize).Bold().FontColor(Colors.White);
                            }
                        });

                        if (rows.Count == 0)
                        {
                            table.Cell().ColumnSpan((uint)columns.Count)
                                .Border(0.5f).BorderColor(BorderLight)
                                .Padding(12).AlignCenter()
                                .Text("Không có dữ liệu để hiển thị.")
                                .Italic().FontColor(SlateMuted);
                        }
                        else
                        {
                            for (int r = 0; r < rows.Count; r++)
                            {
                                var bg = r % 2 == 1 ? ZebraLight : Colors.White;
                                var rowCells = rows[r];
                                for (int c = 0; c < columns.Count; c++)
                                {
                                    table.Cell()
                                        .Background(bg)
                                        .Border(0.5f).BorderColor(BorderLight)
                                        .PaddingVertical(4).PaddingHorizontal(4)
                                        .Text(rowCells[c]);
                                }
                            }
                        }
                    });

                    content.Item().PaddingTop(16).ShowEntire().Element(c => ComposeSignatureFooter(c, exportedAt));
                });

                page.Footer().Element(ComposePageFooter);
            });
        }).GeneratePdf();

        var fileName = $"{SanitizeFileName(title)}_{exportedAt:yyyyMMdd_HHmm}.pdf";
        return File(bytes, "application/pdf", fileName);
    }

    /// <summary>
    /// POST /api/v1/export/table.xlsx — Xuất bảng bất kỳ ra Excel (.xlsx) bằng EPPlus.
    /// </summary>
    [HttpPost("table.xlsx")]
    public IActionResult ExportTableXlsx([FromBody] TableXlsxExportRequest? req)
    {
        if (req?.Columns == null || req.Columns.Count == 0)
            return BadRequest(new { error = "Cần ít nhất 1 cột dữ liệu để xuất Excel." });

        var columns = req.Columns
            .Take(MaxColumns)
            .Select((c, idx) => string.IsNullOrWhiteSpace(c) ? $"Cột {idx + 1}" : c.Trim())
            .ToList();

        var rows = NormalizeRows(req.Rows, columns.Count);
        var title = string.IsNullOrWhiteSpace(req.Title) ? "Báo cáo dữ liệu MiniDMS" : req.Title.Trim();
        var sheetName = SanitizeSheetName(req.SheetName ?? title, "DuLieu");
        var exportedAt = DateTime.Now;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add(sheetName);
        WriteStyledTableSheet(ws, title, $"Ngày xuất: {exportedAt:dd/MM/yyyy HH:mm} · Tổng số dòng: {rows.Count:N0}", columns, rows);

        var bytes = pkg.GetAsByteArray();
        var fileName = $"{SanitizeFileName(title)}_{exportedAt:yyyyMMdd_HHmm}.xlsx";
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
    }

    /// <summary>
    /// GET /api/v1/export/dms-summary.pdf — Báo cáo Tổng hợp Bán hàng &amp; Phân phối Đại lý DMS (A4 tiếng Việt).
    /// </summary>
    [HttpGet("dms-summary.pdf")]
    public async Task<IActionResult> ExportDmsSummaryPdf(CancellationToken ct)
    {
        var summary = await LoadDmsSummaryAsync(ct);
        var exportedAt = DateTime.Now;

        var bytes = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(1.2f, Unit.Centimetre);
                page.PageColor(Colors.White);
                page.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(8.5f).FontColor(SlateDark));

                page.Header().Column(col =>
                {
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().Column(left =>
                        {
                            left.Item().Text("MINIDMS · HỆ THỐNG QUẢN LÝ PHÂN PHỐI Ô TÔ")
                                .FontSize(8).Bold().FontColor(AccentColor);
                            left.Item().PaddingTop(2).Text("BÁO CÁO TỔNG HỢP BÁN HÀNG & PHÂN PHỐI ĐẠI LÝ DMS")
                                .FontSize(13.5f).Bold().FontColor(NavyColor);
                            left.Item().PaddingTop(1).Text("Tổng hợp KPI mạng lưới đại lý, tồn kho VIN, xe phân phối, giao dịch bán lẻ và thanh toán")
                                .FontSize(8.5f).FontColor(SlateMuted);
                        });
                        row.ConstantItem(130).AlignRight().Column(right =>
                        {
                            right.Item().AlignRight().Text($"Ngày lập: {exportedAt:dd/MM/yyyy HH:mm}")
                                .FontSize(8).FontColor(SlateMuted);
                            right.Item().AlignRight().Text("Đơn vị tiền: VNĐ")
                                .FontSize(8).FontColor(SlateMuted);
                        });
                    });
                    col.Item().PaddingTop(6).LineHorizontal(1.5f).LineColor(NavyColor);
                });

                page.Content().PaddingVertical(10).Column(col =>
                {
                    col.Spacing(10);

                    // KPI Grid
                    col.Item().Text("1. CHỈ SỐ VẬN HÀNH CHỦ CHỐT (KPI)").FontSize(10).Bold().FontColor(NavyColor);
                    col.Item().Row(r =>
                    {
                        r.Spacing(6);
                        KpiCard(r.RelativeItem(), "Đại lý hoạt động", $"{summary.ActiveDealerCount:N0} / {summary.TotalDealers:N0}", "Hệ thống đại lý 3S/2S");
                        KpiCard(r.RelativeItem(), "Số VIN quản lý", $"{summary.TotalVins:N0}", $"Xe phân phối: {summary.TotalCars:N0} (MapVIN: {summary.MappedCars:N0})");
                        KpiCard(r.RelativeItem(), "Giao dịch & HĐ", $"{summary.TotalDeals:N0} Deal", $"HĐ ĐL: {summary.TotalDealerContracts:N0} · HĐ BL: {summary.TotalRetailContracts:N0}");
                        KpiCard(r.RelativeItem(), "Tổng thanh toán", $"{summary.TotalPaymentValue:N0} ₫", $"{summary.TotalPayments:N0} phiếu thanh toán");
                    });

                    // Top Dealers
                    col.Item().Text("2. DANH SÁCH ĐẠI LÝ PHÂN PHỐI TIÊU BIỂU").FontSize(10).Bold().FontColor(NavyColor);
                    ComposeSimpleTable(col.Item(),
                        ["Mã ĐL", "Tên đại lý", "Loại", "Khu vực", "Tỉnh/TP", "Trạng thái"],
                        summary.Dealers.Take(10).Select(d => (IReadOnlyList<string>)[
                            d.DealerCode,
                            d.DealerName,
                            d.DealerType ?? "-",
                            d.AreaName ?? d.AreaCode ?? "-",
                            d.ProvinceCode ?? "-",
                            d.FlagActive == "1" ? "Hoạt động" : "Ngừng"
                        ]).ToList(),
                        [1.1f, 2.6f, 0.7f, 1.3f, 0.9f, 1.0f]);

                    // Top Cars
                    col.Item().Text("3. PHÂN PHỐI XE & GHÉP VIN (CAR_CAR) GẦN NHẤT").FontSize(10).Bold().FontColor(NavyColor);
                    ComposeSimpleTable(col.Item(),
                        ["Mã xe", "Đại lý", "Model / Spec", "Số VIN", "Giá thực tế (₫)", "TT / Giao xe"],
                        summary.Cars.Take(12).Select(c => (IReadOnlyList<string>)[
                            c.CarId,
                            c.DealerCode,
                            $"{c.ModelCode} / {c.SpecCode}",
                            string.IsNullOrWhiteSpace(c.VIN) ? "Chưa MapVIN" : c.VIN,
                            c.UnitPriceActual.ToString("N0"),
                            $"{c.PaymentStatus} / {c.DeliveryStatus}"
                        ]).ToList(),
                        [1.3f, 0.9f, 1.8f, 1.8f, 1.2f, 1.0f]);

                    // Top Deals
                    col.Item().Text("4. GIAO DỊCH BÁN LẺ (DLS_DEAL) GẦN NHẤT").FontSize(10).Bold().FontColor(NavyColor);
                    ComposeSimpleTable(col.Item(),
                        ["Mã giao dịch", "Đại lý", "Loại BH", "Khách hàng", "HĐ bán lẻ", "Ngày GD"],
                        summary.Deals.Take(10).Select(d => (IReadOnlyList<string>)[
                            d.DealNo,
                            d.DealerCode,
                            d.SalesType,
                            d.BuyerName ?? "-",
                            d.DlrContractNo ?? d.DealNoUser ?? "-",
                            d.DealDate.ToString("dd/MM/yyyy")
                        ]).ToList(),
                        [1.3f, 0.9f, 0.7f, 2.0f, 1.3f, 1.0f]);

                    // Top Payments
                    col.Item().Text("5. PHIẾU THANH TOÁN XE (PMT_PAYMENT) GẦN NHẤT").FontSize(10).Bold().FontColor(NavyColor);
                    ComposeSimpleTable(col.Item(),
                        ["Số phiếu", "Đại lý", "Loại", "Giá trị TT (₫)", "Trạng thái", "Ngày tạo"],
                        summary.Payments.Take(10).Select(p => (IReadOnlyList<string>)[
                            p.PaymentNo,
                            p.DealerCode,
                            p.PaymentType,
                            p.PaymentValue.ToString("N0"),
                            PmtPaymentConst.StatusLabels.Get(p.PaymentStatus),
                            p.CreatedDate.ToString("dd/MM/yyyy")
                        ]).ToList(),
                        [1.3f, 0.9f, 0.7f, 1.4f, 1.5f, 1.0f]);

                    col.Item().PaddingTop(10).ShowEntire().Element(c => ComposeSignatureFooter(c, exportedAt));
                });

                page.Footer().Element(ComposePageFooter);
            });
        }).GeneratePdf();

        return File(bytes, "application/pdf", $"MiniDMS_BaoCaoTongHop_{exportedAt:yyyyMMdd_HHmm}.pdf");
    }

    /// <summary>
    /// GET /api/v1/export/dms-summary.xlsx — Sổ làm việc Excel (.xlsx) nhiều sheet cho các bảng lõi MiniDMS.
    /// </summary>
    [HttpGet("dms-summary.xlsx")]
    public async Task<IActionResult> ExportDmsSummaryXlsx(CancellationToken ct)
    {
        var summary = await LoadDmsSummaryAsync(ct);
        var exportedAt = DateTime.Now;
        var vinLookup = summary.Vins.ToDictionary(v => v.VIN, StringComparer.OrdinalIgnoreCase);

        using var pkg = new ExcelPackage();

        // Sheet 1: Dealers
        var wsDealers = pkg.Workbook.Worksheets.Add("Dealers");
        WriteStyledTableSheet(
            wsDealers,
            "Danh sách Đại lý phân phối (Mst_Dealer)",
            $"Tổng: {summary.Dealers.Count:N0} đại lý · Xuất lúc {exportedAt:dd/MM/yyyy HH:mm}",
            ["Mã ĐL", "Tên đại lý", "Loại ĐL", "Khu vực", "Tỉnh/TP", "Điện thoại", "Trạng thái"],
            summary.Dealers.Select(d => (IReadOnlyList<string>)[
                d.DealerCode,
                d.DealerName,
                d.DealerType ?? "",
                d.AreaName ?? d.AreaCode ?? "",
                d.ProvinceCode ?? "",
                d.DealerPhoneNo ?? "",
                d.FlagActive == "1" ? "Hoạt động" : "Ngừng"
            ]).ToList());

        // Sheet 2: Cars & VINs
        var wsCarsVins = pkg.Workbook.Worksheets.Add("Cars_VIN");
        var carVinRows = new List<IReadOnlyList<string>>();
        var mappedVins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in summary.Cars)
        {
            CarVin? vinObj = null;
            if (!string.IsNullOrWhiteSpace(c.VIN))
            {
                mappedVins.Add(c.VIN);
                vinLookup.TryGetValue(c.VIN, out vinObj);
            }
            carVinRows.Add([
                "Car_Car",
                c.CarId,
                c.VIN ?? "",
                c.DealerCode,
                c.ModelCode,
                c.SpecCode,
                c.ColorCode ?? "",
                vinObj?.StorageCodeCurrent ?? c.MapVINStorage ?? "",
                c.UnitPriceActual.ToString("N0"),
                c.PaymentStatus,
                c.DeliveryStatus
            ]);
        }
        foreach (var v in summary.Vins.Where(v => !mappedVins.Contains(v.VIN)))
        {
            carVinRows.Add([
                "Car_VIN (Kho)",
                "",
                v.VIN,
                "",
                v.ModelCode ?? "",
                v.SpecCode ?? "",
                v.ColorCode ?? "",
                v.StorageCodeCurrent ?? v.StorageCodeInit ?? "",
                (v.TCGUnitPrice ?? 0m).ToString("N0"),
                v.DocumentsStatus ?? "",
                v.CustomsClearanceDate?.ToString("dd/MM/yyyy") ?? ""
            ]);
        }
        WriteStyledTableSheet(
            wsCarsVins,
            "Danh mục Xe phân phối & Số khung VIN (Car_Car / Car_VIN)",
            $"Xe phân phối: {summary.Cars.Count:N0} · Tổng VIN: {summary.Vins.Count:N0}",
            ["Nguồn", "Mã xe (CarId)", "Số VIN", "Đại lý", "Model", "Spec", "Màu", "Kho hiện tại", "Đơn giá (₫)", "TT Thanh toán / HS", "TT Giao xe / TQ"],
            carVinRows);

        // Sheet 3: Deals & Contracts
        var wsDealsContracts = pkg.Workbook.Worksheets.Add("Deals_Contracts");
        var dealContractRows = new List<IReadOnlyList<string>>();
        foreach (var d in summary.Deals)
        {
            dealContractRows.Add([
                "Deal bán lẻ (Dls_Deal)",
                d.DealNo,
                d.DealerCode,
                d.BuyerName ?? "",
                d.SalesType,
                d.DlrContractNo ?? d.DealNoUser ?? "",
                d.DealDate.ToString("dd/MM/yyyy"),
                d.PmtType ?? ""
            ]);
        }
        foreach (var ctRow in summary.DealerContracts)
        {
            dealContractRows.Add([
                "HĐ Đại lý (CT_Contract)",
                ctRow.DlrCtrNo,
                ctRow.DealerCode,
                ctRow.BankNameMD ?? "",
                ctRow.DCPType,
                ctRow.TotalAmount.ToString("N0"),
                ctRow.ContractDate?.ToString("dd/MM/yyyy") ?? ctRow.CreateDTime.ToString("dd/MM/yyyy"),
                CtDealerContractConst.DlrCtrStatus.Get(ctRow.DlrCtrStatus)
            ]);
        }
        foreach (var rc in summary.RetailContracts)
        {
            dealContractRows.Add([
                "HĐ Bán lẻ (Dlr_Contract)",
                rc.DlrContractNo,
                rc.DealerCode,
                rc.FullName ?? "",
                rc.SalesType ?? "",
                rc.PhoneNo ?? "",
                "",
                ""
            ]);
        }
        WriteStyledTableSheet(
            wsDealsContracts,
            "Giao dịch bán lẻ & Hợp đồng DMS (Deals / Contracts)",
            $"Deals: {summary.Deals.Count:N0} · HĐ ĐL: {summary.DealerContracts.Count:N0} · HĐ BL: {summary.RetailContracts.Count:N0}",
            ["Phân loại", "Số chứng từ", "Mã đại lý", "Khách hàng / Ngân hàng", "Loại / PTTT", "Tham chiếu / Giá trị", "Ngày chứng từ", "Trạng thái"],
            dealContractRows);

        // Sheet 4: Payments
        var wsPayments = pkg.Workbook.Worksheets.Add("Payments");
        WriteStyledTableSheet(
            wsPayments,
            "Phiếu thanh toán xe phân phối (Pmt_Payment)",
            $"Tổng phiếu: {summary.Payments.Count:N0} · Tổng giá trị: {summary.TotalPaymentValue:N0} ₫",
            ["Số phiếu", "Mã đại lý", "Đơn vị", "Loại TT", "Tổng tiền (₫)", "Chiết khấu (₫)", "Thực thu (₫)", "Trạng thái", "Ngày tạo"],
            summary.Payments.Select(p => (IReadOnlyList<string>)[
                p.PaymentNo,
                p.DealerCode,
                p.CompanyName ?? "",
                p.PaymentType,
                p.TotalAmount.ToString("N0"),
                p.DiscountValue.ToString("N0"),
                p.PaymentValue.ToString("N0"),
                PmtPaymentConst.StatusLabels.Get(p.PaymentStatus),
                p.CreatedDate.ToString("dd/MM/yyyy")
            ]).ToList());

        var bytes = pkg.GetAsByteArray();
        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"MiniDMS_TongHop_{exportedAt:yyyyMMdd_HHmm}.xlsx");
    }

    private sealed record DmsSummaryData(
        int TotalDealers,
        int ActiveDealerCount,
        int TotalVins,
        int TotalCars,
        int MappedCars,
        int TotalDeals,
        int TotalDealerContracts,
        int TotalRetailContracts,
        int TotalPayments,
        decimal TotalPaymentValue,
        List<MstDealer> Dealers,
        List<CarVin> Vins,
        List<CarCar> Cars,
        List<DlsDeal> Deals,
        List<CtDealerContract> DealerContracts,
        List<DlrContract> RetailContracts,
        List<PmtPayment> Payments);

    private async Task<DmsSummaryData> LoadDmsSummaryAsync(CancellationToken ct)
    {
        var totalDealers = await db.MstDealers.CountAsync(ct);
        var activeDealers = await db.MstDealers.CountAsync(d => d.FlagActive == "1", ct);
        var totalVins = await db.CarVins.CountAsync(ct);
        var totalCars = await db.CarCars.CountAsync(ct);
        var mappedCars = await db.CarCars.CountAsync(c => c.VIN != null && c.VIN != "", ct);
        var totalDeals = await db.DlsDeals.CountAsync(ct);
        var totalDealerContracts = await db.CtDealerContracts.CountAsync(ct);
        var totalRetailContracts = await db.DlrContracts.CountAsync(ct);
        var totalPayments = await db.PmtPayments.CountAsync(ct);
        var paymentValues = await db.PmtPayments.Select(p => p.PaymentValue).ToListAsync(ct);
        var totalPaymentValue = paymentValues.Sum();

        var dealers = await db.MstDealers.AsNoTracking()
            .OrderByDescending(d => d.FlagActive)
            .ThenBy(d => d.DealerCode)
            .Take(MaxRows)
            .ToListAsync(ct);

        var vins = await db.CarVins.AsNoTracking()
            .OrderByDescending(v => v.LogLUDateTime)
            .Take(MaxRows)
            .ToListAsync(ct);

        var cars = await db.CarCars.AsNoTracking()
            .OrderByDescending(c => c.CreatedDate)
            .Take(MaxRows)
            .ToListAsync(ct);

        var deals = await db.DlsDeals.AsNoTracking()
            .OrderByDescending(d => d.DealDate)
            .ThenByDescending(d => d.Id)
            .Take(MaxRows)
            .ToListAsync(ct);

        var dealerContracts = await db.CtDealerContracts.AsNoTracking()
            .OrderByDescending(c => c.CreateDTime)
            .Take(MaxRows)
            .ToListAsync(ct);

        var retailContracts = await db.DlrContracts.AsNoTracking()
            .OrderByDescending(c => c.Id)
            .Take(MaxRows)
            .ToListAsync(ct);

        var payments = await db.PmtPayments.AsNoTracking()
            .OrderByDescending(p => p.CreatedDate)
            .Take(MaxRows)
            .ToListAsync(ct);

        return new DmsSummaryData(
            totalDealers, activeDealers, totalVins, totalCars, mappedCars,
            totalDeals, totalDealerContracts, totalRetailContracts, totalPayments,
            totalPaymentValue, dealers, vins, cars, deals, dealerContracts, retailContracts, payments);
    }

    private static List<IReadOnlyList<string>> NormalizeRows(List<List<string?>>? rawRows, int colCount)
    {
        if (rawRows == null || rawRows.Count == 0) return [];
        var result = new List<IReadOnlyList<string>>(Math.Min(rawRows.Count, MaxRows));
        foreach (var rawRow in rawRows.Take(MaxRows))
        {
            var normalized = new string[colCount];
            for (int c = 0; c < colCount; c++)
                normalized[c] = rawRow != null && c < rawRow.Count ? (rawRow[c]?.Trim() ?? "") : "";
            result.Add(normalized);
        }
        return result;
    }

    private static void WriteStyledTableSheet(
        ExcelWorksheet ws,
        string title,
        string subtitle,
        IReadOnlyList<string> columns,
        IReadOnlyList<IReadOnlyList<string>> rows)
    {
        var colCount = Math.Max(1, columns.Count);
        var widths = new int[colCount];

        // Row 1: Title banner
        ws.Cells[1, 1].Value = title;
        ws.Cells[1, 1, 1, colCount].Merge = true;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1].Style.Font.Size = 13;
        ws.Cells[1, 1].Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(0, 44, 95));
        ws.Row(1).Height = 24;

        // Row 2: Subtitle
        ws.Cells[2, 1].Value = subtitle;
        ws.Cells[2, 1, 2, colCount].Merge = true;
        ws.Cells[2, 1].Style.Font.Size = 9.5f;
        ws.Cells[2, 1].Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(100, 116, 139));
        ws.Row(2).Height = 18;

        // Row 3: Header
        const int headerRow = 3;
        ws.Row(headerRow).Height = 22;
        var navy = System.Drawing.Color.FromArgb(0, 44, 95);
        var borderGray = System.Drawing.Color.FromArgb(203, 213, 225);
        var zebraGray = System.Drawing.Color.FromArgb(248, 250, 252);

        for (int c = 0; c < colCount; c++)
        {
            var headerText = columns[c];
            widths[c] = Math.Max(12, headerText.Length + 4);

            var cell = ws.Cells[headerRow, c + 1];
            cell.Value = headerText;
            cell.Style.Font.Bold = true;
            cell.Style.Font.Color.SetColor(System.Drawing.Color.White);
            cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
            cell.Style.Fill.BackgroundColor.SetColor(navy);
            cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            cell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
            cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
            cell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
            cell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
            cell.Style.Border.Top.Color.SetColor(navy);
            cell.Style.Border.Bottom.Color.SetColor(navy);
            cell.Style.Border.Left.Color.SetColor(navy);
            cell.Style.Border.Right.Color.SetColor(navy);
        }

        // Data rows
        for (int r = 0; r < rows.Count; r++)
        {
            var excelRow = headerRow + 1 + r;
            var rowValues = rows[r];
            for (int c = 0; c < colCount; c++)
            {
                var val = c < rowValues.Count ? rowValues[c] : "";
                widths[c] = Math.Max(widths[c], Math.Min(48, (val?.Length ?? 0) + 3));

                var cell = ws.Cells[excelRow, c + 1];
                cell.Value = val;
                cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                if (r % 2 == 1)
                {
                    cell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                    cell.Style.Fill.BackgroundColor.SetColor(zebraGray);
                }
                cell.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                cell.Style.Border.Top.Color.SetColor(borderGray);
                cell.Style.Border.Bottom.Color.SetColor(borderGray);
                cell.Style.Border.Left.Color.SetColor(borderGray);
                cell.Style.Border.Right.Color.SetColor(borderGray);
            }
        }

        for (int c = 0; c < colCount; c++)
            ws.Column(c + 1).Width = Math.Clamp(widths[c], 12, 48);

        ws.Cells[headerRow, 1, headerRow, colCount].AutoFilter = true;
        ws.View.FreezePanes(headerRow + 1, 1);
    }

    private static void KpiCard(IContainer container, string label, string value, string hint)
    {
        container
            .Background(CardBg)
            .Border(0.75f).BorderColor(BorderLight)
            .Padding(8)
            .Column(col =>
            {
                col.Item().Text(label).FontSize(7.5f).Bold().FontColor(SlateMuted);
                col.Item().PaddingTop(2).Text(value).FontSize(11).Bold().FontColor(NavyColor);
                col.Item().PaddingTop(1).Text(hint).FontSize(7).FontColor(SlateMuted);
            });
    }

    private static void ComposeSimpleTable(
        IContainer container,
        IReadOnlyList<string> headers,
        IReadOnlyList<IReadOnlyList<string>> rows,
        float[] relativeWidths)
    {
        container.Table(table =>
        {
            table.ColumnsDefinition(def =>
            {
                for (int i = 0; i < headers.Count; i++)
                    def.RelativeColumn(i < relativeWidths.Length ? relativeWidths[i] : 1f);
            });

            table.Header(h =>
            {
                foreach (var title in headers)
                {
                    h.Cell()
                        .Background(NavyColor)
                        .Border(0.5f).BorderColor(NavyColor)
                        .PaddingVertical(4).PaddingHorizontal(4)
                        .Text(title).FontSize(8).Bold().FontColor(Colors.White);
                }
            });

            if (rows.Count == 0)
            {
                table.Cell().ColumnSpan((uint)headers.Count)
                    .Border(0.5f).BorderColor(BorderLight)
                    .Padding(8).AlignCenter()
                    .Text("Chưa có dữ liệu.").Italic().FontColor(SlateMuted);
                return;
            }

            for (int r = 0; r < rows.Count; r++)
            {
                var bg = r % 2 == 1 ? ZebraLight : Colors.White;
                var row = rows[r];
                for (int c = 0; c < headers.Count; c++)
                {
                    table.Cell()
                        .Background(bg)
                        .Border(0.5f).BorderColor(BorderLight)
                        .PaddingVertical(3.5f).PaddingHorizontal(4)
                        .Text(c < row.Count ? row[c] : "").FontSize(8);
                }
            }
        });
    }

    private static void ComposeSignatureFooter(IContainer container, DateTime exportedAt)
    {
        container.Column(col =>
        {
            col.Item().AlignRight().Text($"Ngày {exportedAt:dd} tháng {exportedAt:MM} năm {exportedAt:yyyy}")
                .FontSize(8.5f).Italic().FontColor(SlateMuted);
            col.Item().PaddingTop(6).Row(row =>
            {
                row.RelativeItem().AlignCenter().Column(c =>
                {
                    c.Item().AlignCenter().Text("NGƯỜI LẬP BIỂU").FontSize(8.5f).Bold().FontColor(NavyColor);
                    c.Item().AlignCenter().Text("(Ký, ghi rõ họ tên)").FontSize(7.5f).Italic().FontColor(SlateMuted);
                });
                row.RelativeItem().AlignCenter().Column(c =>
                {
                    c.Item().AlignCenter().Text("KIỂM SOÁT / KẾ TOÁN").FontSize(8.5f).Bold().FontColor(NavyColor);
                    c.Item().AlignCenter().Text("(Ký, ghi rõ họ tên)").FontSize(7.5f).Italic().FontColor(SlateMuted);
                });
                row.RelativeItem().AlignCenter().Column(c =>
                {
                    c.Item().AlignCenter().Text("GIÁM ĐỐC / PHÊ DUYỆT").FontSize(8.5f).Bold().FontColor(NavyColor);
                    c.Item().AlignCenter().Text("(Ký, đóng dấu)").FontSize(7.5f).Italic().FontColor(SlateMuted);
                });
            });
        });
    }

    private static void ComposePageFooter(IContainer container)
    {
        container.BorderTop(0.5f).BorderColor(BorderLight).PaddingTop(4).Row(row =>
        {
            row.RelativeItem().Text("MiniDMS · Báo cáo xuất tự động")
                .FontSize(7.5f).FontColor(SlateMuted);
            row.ConstantItem(120).AlignRight().Text(text =>
            {
                text.DefaultTextStyle(x => x.FontFamily(PdfFont).FontSize(7.5f).FontColor(SlateMuted));
                text.Span("Trang ");
                text.CurrentPageNumber();
                text.Span(" / ");
                text.TotalPages();
            });
        });
    }

    private static string SanitizeSheetName(string? input, string fallback)
    {
        var cleaned = InvalidSheetCharsRegex().Replace(input ?? "", "_").Trim();
        if (string.IsNullOrWhiteSpace(cleaned)) cleaned = fallback;
        return cleaned.Length > 31 ? cleaned[..31] : cleaned;
    }

    private static string SanitizeFileName(string? input)
    {
        var cleaned = InvalidFileCharsRegex().Replace(input ?? "MiniDMS_Export", "_").Trim('_');
        if (string.IsNullOrWhiteSpace(cleaned)) cleaned = "MiniDMS_Export";
        return cleaned.Length > 64 ? cleaned[..64] : cleaned;
    }

    [GeneratedRegex(@"[:\\/\?\*\[\]]+")]
    private static partial Regex InvalidSheetCharsRegex();

    [GeneratedRegex(@"[^a-zA-Z0-9_\-\p{L}]+")]
    private static partial Regex InvalidFileCharsRegex();
}
