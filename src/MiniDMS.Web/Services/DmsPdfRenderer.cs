using System.Collections.Concurrent;
using PdfSharpCore;
using PdfSharpCore.Drawing;
using PdfSharpCore.Fonts;
using PdfSharpCore.Pdf;

namespace MiniDMS.Services;

/// <summary>
/// Bộ dựng PDF thuần managed C# dùng PdfSharpCore (0 MB native SkiaSharp — an toàn tuyệt đối cho Render Free 512MB RAM).
/// Hỗ trợ font Unicode tiếng Việt chuẩn (DejaVu Sans trên Linux Docker, Arial/SegoeUI trên Windows).
/// </summary>
public static class DmsPdfRenderer
{
    public const int MaxPdfRows = 2000;
    private const string TruncatedFooterNote = "Hiển thị 2.000 dòng đầu; xuất Excel để lấy toàn bộ dữ liệu";

    private static readonly object FontLock = new();
    private static bool _fontResolverInitialized;
    private static readonly ConcurrentDictionary<(double Size, XFontStyle Style), XFont> FontCache = new();

    public static readonly XColor Navy = XColor.FromArgb(0, 44, 95);
    public static readonly XColor Accent = XColor.FromArgb(232, 98, 10);
    public static readonly XColor SlateDark = XColor.FromArgb(15, 23, 42);
    public static readonly XColor SlateMuted = XColor.FromArgb(100, 116, 139);
    public static readonly XColor BorderLight = XColor.FromArgb(203, 213, 225);
    public static readonly XColor ZebraBg = XColor.FromArgb(248, 250, 252);
    public static readonly XColor CardBg = XColor.FromArgb(241, 245, 249);

    private static readonly XSolidBrush BrushNavy = new(Navy);
    private static readonly XSolidBrush BrushAccent = new(Accent);
    private static readonly XSolidBrush BrushSlateDark = new(SlateDark);
    private static readonly XSolidBrush BrushSlateMuted = new(SlateMuted);
    private static readonly XSolidBrush BrushZebraBg = new(ZebraBg);
    private static readonly XSolidBrush BrushCardBg = new(CardBg);
    private static readonly XPen PenNavyHeader = new(Navy, 1.4);
    private static readonly XPen PenNavyCell = new(Navy, 0.5);
    private static readonly XPen PenCard = new(BorderLight, 0.7);
    private static readonly XPen PenFooter = new(BorderLight, 0.5);
    private static readonly XPen PenCell = new(BorderLight, 0.4);

    public sealed record PdfKpiCard(string Label, string Value, string Hint);
    public sealed record PdfSectionTable(
        string Heading,
        IReadOnlyList<string> Headers,
        IReadOnlyList<IReadOnlyList<string>> Rows,
        float[]? RelativeWidths = null);

    public static void EnsureFontResolver()
    {
        if (_fontResolverInitialized) return;
        lock (FontLock)
        {
            if (_fontResolverInitialized) return;
            try
            {
                GlobalFontSettings.FontResolver = new UnicodeFontResolver();
            }
            catch (InvalidOperationException ex)
            {
                Console.Error.WriteLine($"[MiniDMS] DmsPdfRenderer keeping existing locked font resolver: {ex.Message}");
            }
            _fontResolverInitialized = true;
        }
    }

    private static XFont MakeFont(double size, XFontStyle style = XFontStyle.Regular)
        => FontCache.GetOrAdd((size, style), static key =>
            new XFont("DmsSans", key.Size, key.Style, new XPdfFontOptions(PdfFontEncoding.Unicode)));

    public static byte[] RenderTablePdf(
        string title,
        string subtitle,
        IReadOnlyList<string> columns,
        IReadOnlyList<IReadOnlyList<string>> rows,
        DateTime? exportedAtUtcOrLocal = null)
    {
        EnsureFontResolver();
        var exportedAt = exportedAtUtcOrLocal ?? DateTime.Now;
        var landscape = columns.Count > 6;
        var fontSize = columns.Count switch
        {
            > 16 => 6.3,
            > 10 => 7.2,
            _ => 8.2
        };

        using var doc = new PdfDocument();
        doc.Info.Title = title;
        doc.Info.Creator = "MiniDMS";

        const double margin = 34;
        var pageCtx = CreatePage(doc, landscape, margin, title, subtitle, exportedAt);
        var gfx = pageCtx.Gfx;
        var y = pageCtx.ContentTop;
        var contentW = pageCtx.ContentWidth;
        var bottomLimit = pageCtx.PageHeight - 42;

        var fHeader = MakeFont(fontSize, XFontStyle.Bold);
        var fCell = MakeFont(fontSize, XFontStyle.Regular);
        var fMuted = MakeFont(8, XFontStyle.Italic);

        var colWidths = ComputeColumnWidths(columns, rows, contentW);
        var rowHeight = Math.Max(16, fontSize + 8);
        var headerHeight = Math.Max(20, fontSize + 10);

        DrawTableHeader(gfx, margin, y, colWidths, headerHeight, columns, fHeader);
        y += headerHeight;

        var truncated = rows.Count > MaxPdfRows;
        var rowLimit = Math.Min(rows.Count, MaxPdfRows);
        if (rowLimit == 0)
        {
            DrawEmptyRow(gfx, margin, y, contentW, 24, "Không có dữ liệu để hiển thị.", fMuted);
            y += 24;
        }
        else
        {
            for (int r = 0; r < rowLimit; r++)
            {
                if (y + rowHeight > bottomLimit)
                {
                    gfx.Dispose();
                    pageCtx = CreatePage(doc, landscape, margin, title, subtitle, exportedAt);
                    gfx = pageCtx.Gfx;
                    y = pageCtx.ContentTop;
                    DrawTableHeader(gfx, margin, y, colWidths, headerHeight, columns, fHeader);
                    y += headerHeight;
                }

                var bgBrush = r % 2 == 1 ? BrushZebraBg : XBrushes.White;
                var row = rows[r];
                DrawDataRow(gfx, margin, y, colWidths, rowHeight, row, bgBrush, fCell);
                y += rowHeight;
            }
        }

        // Signature block on final page (or new page if not enough space)
        if (y + 68 > bottomLimit)
        {
            gfx.Dispose();
            pageCtx = CreatePage(doc, landscape, margin, title, subtitle, exportedAt);
            gfx = pageCtx.Gfx;
            y = pageCtx.ContentTop;
        }
        DrawSignatureBlock(gfx, margin, y + 14, contentW, exportedAt);
        gfx.Dispose();

        StampPageFooters(doc, margin, truncated ? TruncatedFooterNote : null);

        using var ms = new MemoryStream();
        doc.Save(ms, false);
        return ms.ToArray();
    }

    public static byte[] RenderSummaryPdf(
        string bannerTitle,
        string bannerSubtitle,
        IReadOnlyList<PdfKpiCard> kpis,
        IReadOnlyList<PdfSectionTable> sections,
        bool landscape = false,
        DateTime? exportedAtInput = null)
    {
        EnsureFontResolver();
        var exportedAt = exportedAtInput ?? DateTime.Now;

        using var doc = new PdfDocument();
        doc.Info.Title = bannerTitle;
        doc.Info.Creator = "MiniDMS";

        const double margin = 32;
        var pageCtx = CreatePage(doc, landscape, margin, bannerTitle, bannerSubtitle, exportedAt);
        var gfx = pageCtx.Gfx;
        var y = pageCtx.ContentTop;
        var contentW = pageCtx.ContentWidth;
        var bottomLimit = pageCtx.PageHeight - 40;

        var fSec = MakeFont(9.5, XFontStyle.Bold);
        var fKpiLbl = MakeFont(7.2, XFontStyle.Bold);
        var fKpiVal = MakeFont(10.5, XFontStyle.Bold);
        var fKpiHint = MakeFont(6.8, XFontStyle.Regular);
        var fHeader = MakeFont(7.8, XFontStyle.Bold);
        var fCell = MakeFont(7.6, XFontStyle.Regular);
        var fMuted = MakeFont(7.8, XFontStyle.Italic);

        if (kpis.Count > 0)
        {
            gfx.DrawString("1. CHỈ SỐ VẬN HÀNH CHỦ CHỐT (KPI)", fSec, BrushNavy, new XPoint(margin, y + 10));
            y += 18;
            var gap = 6.0;
            var cardW = (contentW - gap * (kpis.Count - 1)) / kpis.Count;
            var cardH = 48.0;
            for (int i = 0; i < kpis.Count; i++)
            {
                var cx = margin + i * (cardW + gap);
                gfx.DrawRectangle(PenCard, BrushCardBg, cx, y, cardW, cardH);
                gfx.DrawString(ClipToWidth(gfx, kpis[i].Label, fKpiLbl, cardW - 10), fKpiLbl, BrushSlateMuted, new XPoint(cx + 6, y + 13));
                gfx.DrawString(ClipToWidth(gfx, kpis[i].Value, fKpiVal, cardW - 10), fKpiVal, BrushNavy, new XPoint(cx + 6, y + 29));
                gfx.DrawString(ClipToWidth(gfx, kpis[i].Hint, fKpiHint, cardW - 10), fKpiHint, BrushSlateMuted, new XPoint(cx + 6, y + 41));
            }
            y += cardH + 14;
        }

        var truncated = false;
        foreach (var sec in sections)
        {
            if (y + 52 > bottomLimit)
            {
                gfx.Dispose();
                pageCtx = CreatePage(doc, landscape, margin, bannerTitle, bannerSubtitle, exportedAt);
                gfx = pageCtx.Gfx;
                y = pageCtx.ContentTop;
            }

            gfx.DrawString(sec.Heading, fSec, BrushNavy, new XPoint(margin, y + 10));
            y += 16;

            var widths = ResolveSectionWidths(sec.Headers, sec.RelativeWidths, contentW);
            const double hdrH = 18;
            const double rowH = 15.5;
            DrawTableHeader(gfx, margin, y, widths, hdrH, sec.Headers, fHeader);
            y += hdrH;

            if (sec.Rows.Count == 0)
            {
                DrawEmptyRow(gfx, margin, y, contentW, 20, "Chưa có dữ liệu.", fMuted);
                y += 24;
            }
            else
            {
                if (sec.Rows.Count > MaxPdfRows) truncated = true;
                var secRowLimit = Math.Min(sec.Rows.Count, MaxPdfRows);
                for (int r = 0; r < secRowLimit; r++)
                {
                    if (y + rowH > bottomLimit)
                    {
                        gfx.Dispose();
                        pageCtx = CreatePage(doc, landscape, margin, bannerTitle, bannerSubtitle, exportedAt);
                        gfx = pageCtx.Gfx;
                        y = pageCtx.ContentTop;
                        DrawTableHeader(gfx, margin, y, widths, hdrH, sec.Headers, fHeader);
                        y += hdrH;
                    }
                    var bgBrush = r % 2 == 1 ? BrushZebraBg : XBrushes.White;
                    DrawDataRow(gfx, margin, y, widths, rowH, sec.Rows[r], bgBrush, fCell);
                    y += rowH;
                }
                y += 12;
            }
        }

        if (y + 68 > bottomLimit)
        {
            gfx.Dispose();
            pageCtx = CreatePage(doc, landscape, margin, bannerTitle, bannerSubtitle, exportedAt);
            gfx = pageCtx.Gfx;
            y = pageCtx.ContentTop;
        }
        DrawSignatureBlock(gfx, margin, y + 10, contentW, exportedAt);
        gfx.Dispose();

        StampPageFooters(doc, margin, truncated ? TruncatedFooterNote : null);

        using var ms = new MemoryStream();
        doc.Save(ms, false);
        return ms.ToArray();
    }

    private sealed record PageContext(PdfPage Page, XGraphics Gfx, double ContentTop, double ContentWidth, double PageHeight);

    private static PageContext CreatePage(PdfDocument doc, bool landscape, double margin, string title, string subtitle, DateTime exportedAt)
    {
        var page = doc.AddPage();
        page.Size = PageSize.A4;
        page.Orientation = landscape ? PageOrientation.Landscape : PageOrientation.Portrait;

        var gfx = XGraphics.FromPdfPage(page);
        var w = page.Width.Point;
        var h = page.Height.Point;
        var contentW = w - 2 * margin;

        var fBrand = MakeFont(7.8, XFontStyle.Bold);
        var fTitle = MakeFont(12.5, XFontStyle.Bold);
        var fSub = MakeFont(8, XFontStyle.Regular);
        var fMeta = MakeFont(7.6, XFontStyle.Regular);

        gfx.DrawString("MINIDMS · HỆ THỐNG QUẢN LÝ PHÂN PHỐI Ô TÔ", fBrand, BrushAccent, new XPoint(margin, margin + 8));
        gfx.DrawString(ClipToWidth(gfx, title, fTitle, contentW - 145), fTitle, BrushNavy, new XPoint(margin, margin + 24));
        gfx.DrawString(ClipToWidth(gfx, subtitle, fSub, contentW - 145), fSub, BrushSlateMuted, new XPoint(margin, margin + 37));

        var rightX = margin + contentW;
        gfx.DrawString($"Ngày xuất: {exportedAt:dd/MM/yyyy HH:mm}", fMeta, BrushSlateMuted,
            new XRect(rightX - 150, margin + 4, 150, 12), XStringFormats.TopRight);
        gfx.DrawString($"Khổ giấy: A4 {(landscape ? "Ngang" : "Dọc")}", fMeta, BrushSlateMuted,
            new XRect(rightX - 150, margin + 17, 150, 12), XStringFormats.TopRight);

        var lineY = margin + 44;
        gfx.DrawLine(PenNavyHeader, margin, lineY, margin + contentW, lineY);

        return new PageContext(page, gfx, lineY + 8, contentW, h);
    }

    private static void StampPageFooters(PdfDocument doc, double margin, string? extraNote = null)
    {
        var fFoot = MakeFont(7.3, XFontStyle.Regular);
        var leftText = string.IsNullOrWhiteSpace(extraNote)
            ? "MiniDMS · Báo cáo xuất tự động (PdfSharpCore)"
            : $"MiniDMS · {extraNote}";
        var total = doc.PageCount;
        for (int i = 0; i < total; i++)
        {
            var page = doc.Pages[i];
            using var gfx = XGraphics.FromPdfPage(page, XGraphicsPdfPageOptions.Append);
            var w = page.Width.Point;
            var h = page.Height.Point;
            var yLine = h - 28;
            gfx.DrawLine(PenFooter, margin, yLine, w - margin, yLine);
            gfx.DrawString(leftText, fFoot, BrushSlateMuted,
                new XRect(margin, yLine + 4, w - 2 * margin - 120, 14), XStringFormats.TopLeft);
            gfx.DrawString($"Trang {i + 1} / {total}", fFoot, BrushSlateMuted,
                new XRect(w - margin - 120, yLine + 4, 120, 14), XStringFormats.TopRight);
        }
    }

    private static double[] ComputeColumnWidths(IReadOnlyList<string> cols, IReadOnlyList<IReadOnlyList<string>> rows, double totalW)
    {
        var n = Math.Max(1, cols.Count);
        var weights = new double[n];
        for (int c = 0; c < n; c++)
            weights[c] = Math.Clamp(cols[c].Length + 4, 8, 28);
        foreach (var row in rows.Take(60))
        {
            for (int c = 0; c < n && c < row.Count; c++)
                weights[c] = Math.Max(weights[c], Math.Clamp((row[c]?.Length ?? 0) + 3, 8, 32));
        }
        var sum = weights.Sum();
        return weights.Select(w => totalW * w / sum).ToArray();
    }

    private static double[] ResolveSectionWidths(IReadOnlyList<string> headers, float[]? rel, double totalW)
    {
        var n = Math.Max(1, headers.Count);
        var weights = new double[n];
        for (int i = 0; i < n; i++)
            weights[i] = rel != null && i < rel.Length && rel[i] > 0 ? rel[i] : 1.0;
        var sum = weights.Sum();
        return weights.Select(w => totalW * w / sum).ToArray();
    }

    private static void DrawTableHeader(XGraphics gfx, double x, double y, double[] widths, double h, IReadOnlyList<string> headers, XFont font)
    {
        var curX = x;
        for (int c = 0; c < headers.Count; c++)
        {
            var cw = widths[c];
            gfx.DrawRectangle(PenNavyCell, BrushNavy, curX, y, cw, h);
            var text = ClipToWidth(gfx, headers[c], font, cw - 6);
            gfx.DrawString(text, font, XBrushes.White, new XRect(curX + 3, y + 2, Math.Max(4, cw - 6), h - 4), XStringFormats.CenterLeft);
            curX += cw;
        }
    }

    private static void DrawDataRow(XGraphics gfx, double x, double y, double[] widths, double h, IReadOnlyList<string> row, XBrush bg, XFont font)
    {
        var curX = x;
        for (int c = 0; c < widths.Length; c++)
        {
            var cw = widths[c];
            gfx.DrawRectangle(PenCell, bg, curX, y, cw, h);
            var raw = c < row.Count ? (row[c] ?? "") : "";
            var text = ClipToWidth(gfx, raw, font, cw - 6);
            gfx.DrawString(text, font, BrushSlateDark, new XRect(curX + 3, y + 1.5, Math.Max(4, cw - 6), h - 3), XStringFormats.CenterLeft);
            curX += cw;
        }
    }

    private static void DrawEmptyRow(XGraphics gfx, double x, double y, double w, double h, string text, XFont font)
    {
        gfx.DrawRectangle(PenFooter, XBrushes.White, x, y, w, h);
        gfx.DrawString(text, font, BrushSlateMuted, new XRect(x, y, w, h), XStringFormats.Center);
    }

    private static void DrawSignatureBlock(XGraphics gfx, double x, double y, double contentW, DateTime exportedAt)
    {
        var fDate = MakeFont(8, XFontStyle.Italic);
        var fRole = MakeFont(8, XFontStyle.Bold);
        var fHint = MakeFont(7.2, XFontStyle.Italic);

        gfx.DrawString($"Ngày {exportedAt:dd} tháng {exportedAt:MM} năm {exportedAt:yyyy}", fDate, BrushSlateMuted,
            new XRect(x, y, contentW, 14), XStringFormats.TopRight);

        var colW = contentW / 3.0;
        var roles = new[]
        {
            ("NGƯỜI LẬP BIỂU", "(Ký, ghi rõ họ tên)"),
            ("KIỂM SOÁT / KẾ TOÁN", "(Ký, ghi rõ họ tên)"),
            ("GIÁM ĐỐC / PHÊ DUYỆT", "(Ký, đóng dấu)")
        };
        for (int i = 0; i < 3; i++)
        {
            var rx = x + i * colW;
            gfx.DrawString(roles[i].Item1, fRole, BrushNavy, new XRect(rx, y + 18, colW, 13), XStringFormats.TopCenter);
            gfx.DrawString(roles[i].Item2, fHint, BrushSlateMuted, new XRect(rx, y + 31, colW, 12), XStringFormats.TopCenter);
        }
    }

    private static string ClipToWidth(XGraphics gfx, string text, XFont font, double maxWidth)
    {
        if (string.IsNullOrEmpty(text) || maxWidth <= 8) return "";
        if (text.Length * font.Size * 0.85 <= maxWidth) return text;
        if (gfx.MeasureString(text, font).Width <= maxWidth) return text;
        var lo = 0;
        var hi = text.Length;
        while (lo < hi)
        {
            var mid = (lo + hi + 1) / 2;
            if (gfx.MeasureString(text[..mid] + "…", font).Width <= maxWidth) lo = mid;
            else hi = mid - 1;
        }
        return lo <= 0 ? "" : text[..lo] + "…";
    }

    private sealed class UnicodeFontResolver : IFontResolver
    {
        private static readonly ConcurrentDictionary<string, byte[]> Cache = new();
        public string DefaultFontName => "DmsSans";

        public byte[] GetFont(string faceName)
        {
            return Cache.GetOrAdd(faceName, name =>
            {
                var candidates = name switch
                {
                    "DmsSans#Bold" => new[]
                    {
                        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf",
                        "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf",
                        @"C:\Windows\Fonts\arialbd.ttf",
                        @"C:\Windows\Fonts\segoeuib.ttf",
                        @"C:\Windows\Fonts\tahomabd.ttf"
                    },
                    "DmsSans#Italic" => new[]
                    {
                        "/usr/share/fonts/truetype/dejavu/DejaVuSans-Oblique.ttf",
                        "/usr/share/fonts/truetype/liberation/LiberationSans-Italic.ttf",
                        @"C:\Windows\Fonts\ariali.ttf",
                        @"C:\Windows\Fonts\segoeuii.ttf"
                    },
                    _ => new[]
                    {
                        "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf",
                        "/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf",
                        @"C:\Windows\Fonts\arial.ttf",
                        @"C:\Windows\Fonts\segoeui.ttf",
                        @"C:\Windows\Fonts\tahoma.ttf"
                    }
                };
                foreach (var path in candidates)
                {
                    if (File.Exists(path))
                        return File.ReadAllBytes(path);
                }
                throw new FileNotFoundException($"Không tìm thấy tệp font Unicode cho '{name}'.");
            });
        }

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (isBold) return new FontResolverInfo("DmsSans#Bold");
            if (isItalic) return new FontResolverInfo("DmsSans#Italic");
            return new FontResolverInfo("DmsSans#Regular");
        }
    }
}
