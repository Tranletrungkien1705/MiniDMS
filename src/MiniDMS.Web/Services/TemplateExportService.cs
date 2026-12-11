using System.IO.Compression;
using System.Security;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Controllers;
using MiniDMS.Data;
using OfficeOpenXml;

namespace MiniDMS.Services;

public sealed record UnconvertedTemplateDescriptor(
    string Slug,
    string SourceFileName,
    string Title,
    string Category,
    string FormatSupport,
    string ExcelPath,
    string PdfPath,
    string? DocxPath = null);

public sealed record CancelPlhdCandidateDto(
    string Id,
    string CancelMinutesNo,
    string DlrCtrNo,
    string DealerCode,
    string DealerName,
    string Status,
    string CreatedDate,
    string Remark);

public interface ITemplateExportService
{
    IReadOnlyList<UnconvertedTemplateDescriptor> GetTemplateCatalog();
    Task<List<CancelPlhdCandidateDto>> GetCancelPlhdCandidatesAsync();
    Task<(byte[] Content, string FileName)> ExportMauInHeThongXlsxAsync();
    Task<(byte[] Content, string FileName)> ExportMauInHeThongPdfAsync();
    Task<(byte[] Content, string FileName)> ExportThoaThuanHuyPlhdPdfAsync(string idOrNo);
    Task<(byte[] Content, string FileName)> ExportThoaThuanHuyPlhdDocxAsync(string idOrNo);
    Task<(byte[] Content, string FileName)> ExportVietinBankXlsxAsync(string? dealerCode = null);
    Task<(byte[] Content, string FileName)> ExportVietinBankPdfAsync(string? dealerCode = null);
    Task<(byte[] Content, string FileName)> ExportLegacyReportAsync(string slug, string format, string? dealerCode = null);
}

/// <summary>Chuyển CSV báo cáo (UTF-8) sang .xlsx (EPPlus) / .pdf (DmsPdfRenderer); CSV chỉ khi format=csv.</summary>
public static class ReportFileFormatter
{
    public const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    public static (byte[] Content, string Mime, string FileName) Convert(byte[] csvBytes, string prefix, string? format)
    {
        var fmt = (format ?? "xlsx").Trim().ToLowerInvariant();
        var stamp = $"{prefix}_{DateTime.Now:yyyyMMdd_HHmm}";
        if (fmt == "csv") return (csvBytes, "text/csv; charset=utf-8", stamp + ".csv");

        var table = ParseCsv(Encoding.UTF8.GetString(csvBytes).TrimStart('﻿'));
        var title = "BÁO CÁO " + prefix.Replace("Rpt_", "", StringComparison.OrdinalIgnoreCase).Replace('_', ' ').ToUpperInvariant();
        var subtitle = $"Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}";
        var cols = table.Count > 0 ? table[0] : new List<string> { "Thông báo" };
        var rows = table.Count > 1 ? table.Skip(1).ToList() : new List<List<string>>();
        if (rows.Count == 0)
        {
            var r = new List<string>(new string[cols.Count]);
            for (var i = 0; i < r.Count; i++) r[i] = "";
            r[0] = TemplateExportService.NoDataMessage;
            rows.Add(r);
        }

        if (fmt == "pdf")
        {
            var bytes = DmsPdfRenderer.RenderTablePdf(title, subtitle, cols,
                rows.Select(r => (IReadOnlyList<string>)r.Select(FormatVnd).ToList()).ToList());
            return (bytes, "application/pdf", stamp + ".pdf");
        }

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Báo cáo");
        var n = Math.Max(1, cols.Count);
        ws.Cells[1, 1].Value = title;
        ws.Cells[1, 1].Style.Font.Bold = true;
        ws.Cells[1, 1].Style.Font.Size = 13;
        ws.Cells[2, 1].Value = subtitle;
        for (var c = 0; c < n; c++)
        {
            var h = ws.Cells[3, c + 1];
            h.Value = cols[c];
            h.Style.Font.Bold = true;
            h.Style.Font.Color.SetColor(System.Drawing.Color.White);
            h.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            h.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 44, 95));
        }
        for (var r = 0; r < rows.Count; r++)
            for (var c = 0; c < n; c++)
            {
                var s = c < rows[r].Count ? rows[r][c] : "";
                var cell = ws.Cells[r + 4, c + 1];
                if (decimal.TryParse(s, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var d)
                    && !(s.Length > 1 && s[0] == '0' && !s.StartsWith("0.")))
                {
                    cell.Value = d;
                    cell.Style.Numberformat.Format = d == decimal.Truncate(d) ? "#,##0" : "#,##0.00";
                }
                else cell.Value = s;
            }
        ws.Cells[3, 1, Math.Max(3, rows.Count + 3), n].AutoFitColumns(10, 60);
        return (pkg.GetAsByteArray(), XlsxMime, stamp + ".xlsx");
    }

    private static string FormatVnd(string s)
        => decimal.TryParse(s, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var d)
           && !(s.Length > 1 && s[0] == '0' && !s.StartsWith("0."))
            ? (d == decimal.Truncate(d) ? d.ToString("N0", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")) : d.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("vi-VN")))
            : s;

    private static List<List<string>> ParseCsv(string text)
    {
        var res = new List<List<string>>();
        var row = new List<string>();
        var sb = new StringBuilder();
        var q = false;
        for (var i = 0; i < text.Length; i++)
        {
            var ch = text[i];
            if (q)
            {
                if (ch == '"') { if (i + 1 < text.Length && text[i + 1] == '"') { sb.Append('"'); i++; } else q = false; }
                else sb.Append(ch);
            }
            else if (ch == '"') q = true;
            else if (ch == ',') { row.Add(sb.ToString()); sb.Clear(); }
            else if (ch == '\r') { }
            else if (ch == '\n') { row.Add(sb.ToString()); sb.Clear(); res.Add(row); row = new List<string>(); }
            else sb.Append(ch);
        }
        if (sb.Length > 0 || row.Count > 0) { row.Add(sb.ToString()); res.Add(row); }
        return res;
    }
}

public class TemplateExportService(
    AppDbContext db,
    IPivotLxxExpectService pivotLxxSvc,
    IPenaltyPmtDelayDetailService penaltySvc) : ITemplateExportService
{
    static TemplateExportService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private sealed record TabularPayload(
        string Title,
        string Subtitle,
        string SheetName,
        IReadOnlyList<string> Columns,
        IReadOnlyList<IReadOnlyList<string>> Rows,
        string BaseFileName);

    private static readonly UnconvertedTemplateDescriptor[] LegacyDescriptors =
    [
        new("mau-in-he-thong", "MauInHeThong.xlsx", "Bảng tổng hợp Mẫu in Hệ thống (Đại lý & HTV)", "Mẫu in Hệ thống", "XLSX + PDF", "/api/v1/export/mau-in-he-thong.xlsx", "/api/v1/export/mau-in-he-thong.pdf"),
        new("thoa-thuan-huy-plhd", "Thoa_thuan_huy_bo_PLHD.docx", "Thỏa thuận hủy bỏ Phụ lục Hợp đồng Đại lý", "Pháp lý / Hợp đồng", "DOCX + PDF", "/api/v1/export/thoa-thuan-huy-plhd/sample.docx", "/api/v1/export/thoa-thuan-huy-plhd/sample.pdf", "/api/v1/export/thoa-thuan-huy-plhd/sample.docx"),
        new("bang-ke-von-vay-vietinbank", "Bang_ke_su_dung_von_vay_VietinBank.xls", "Bảng kê sử dụng vốn vay VietinBank (Danh sách TT + NH)", "Ngân hàng / Vốn vay", "XLSX + PDF", "/api/v1/export/bang-ke-von-vay-vietinbank.xlsx", "/api/v1/export/bang-ke-von-vay-vietinbank.pdf"),
        new("bao-cao-pivot-hd-ban-le", "Bao_cao_Pivot_HĐ_Ban_le.xls", "Báo cáo Pivot Hợp đồng Bán lẻ", "Báo cáo Pivot WinForm", "XLSX + PDF", "/api/v1/export/bao-cao-pivot-hd-ban-le.xlsx", "/api/v1/export/bao-cao-pivot-hd-ban-le.pdf"),
        new("bao-cao-pivot-hd-ban-le-chi-tiet", "Bao_cao_Pivot_HĐ_Ban_le_chi_tiet.xls", "Báo cáo Pivot Hợp đồng Bán lẻ (Chi tiết)", "Báo cáo Pivot WinForm", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-pivot-hd-ban-le-chi-tiet.xlsx", "/api/v1/export/legacy/bao-cao-pivot-hd-ban-le-chi-tiet.pdf"),
        new("bao-cao-du-kien-co-lxx", "Bao_cao_du_kien_co_LXX.xls", "Báo cáo Dự kiến có Lệnh xuất xe (LXX)", "Báo cáo Pivot WinForm", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-du-kien-co-lxx.xlsx", "/api/v1/export/legacy/bao-cao-du-kien-co-lxx.pdf"),
        new("bao-cao-du-kien-co-lxx-chi-tiet", "Bao_cao_du_kien_co_LXX_chi_tiet.xls", "Báo cáo Dự kiến có LXX (Chi tiết VIN)", "Báo cáo Pivot WinForm", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-du-kien-co-lxx-chi-tiet.xlsx", "/api/v1/export/legacy/bao-cao-du-kien-co-lxx-chi-tiet.pdf"),
        new("bao-cao-tinh-phat-thanh-toan-cham", "Bao_cao_tinh_phat_thanh_toan_cham.xls", "Báo cáo Tính phạt Thanh toán chậm (TTC)", "Tài chính / Công nợ", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-tinh-phat-thanh-toan-cham.xlsx", "/api/v1/export/legacy/bao-cao-tinh-phat-thanh-toan-cham.pdf"),
        new("bao-cao-khvt", "Bao_cao_KHVT.xls", "Báo cáo Kế hoạch Vận tải (KHVT)", "Kho & Vận chuyển", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-khvt.xlsx", "/api/v1/export/legacy/bao-cao-khvt.pdf"),
        new("bao-cao-khvt-chi-tiet", "Bao_cao_KHVT_Chi_tiet.xls", "Báo cáo Kế hoạch Vận tải (Chi tiết xe/VIN)", "Kho & Vận chuyển", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-khvt-chi-tiet.xlsx", "/api/v1/export/legacy/bao-cao-khvt-chi-tiet.pdf"),
        new("bao-cao-du-kien-dong-tien-tt", "BaoCaoDuKienDongTienTT.xls", "Báo cáo Dự kiến Dòng tiền Thanh toán & Bảo lãnh", "Ngân hàng / Dòng tiền", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-du-kien-dong-tien-tt.xlsx", "/api/v1/export/legacy/bao-cao-du-kien-dong-tien-tt.pdf"),
        new("bao-cao-du-kien-dong-tien-tt-chi-tiet", "BaoCaoDuKienDongTienTT_ChiTiet.xls", "Báo cáo Dự kiến Dòng tiền Thanh toán (Chi tiết)", "Ngân hàng / Dòng tiền", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-du-kien-dong-tien-tt-chi-tiet.xlsx", "/api/v1/export/legacy/bao-cao-du-kien-dong-tien-tt-chi-tiet.pdf"),
        new("bao-cao-ton-kho-toi-thieu", "Bao_cao_ton_kho_toi_thieu.xls", "Báo cáo Định mức Tồn kho tối thiểu", "Kho xe / Tồn kho", "XLSX + PDF", "/api/v1/export/legacy/bao-cao-ton-kho-toi-thieu.xlsx", "/api/v1/export/legacy/bao-cao-ton-kho-toi-thieu.pdf"),
        new("rpt-hr-salesman-of-month", "Rpt_HR_SalesMan_Of_Month.xlsx", "Báo cáo Nhân sự TVBH Đại lý theo Tháng", "Nhân sự Đại lý", "XLSX + PDF", "/api/v1/export/rpt-hr-salesman-of-month.xlsx", "/api/v1/export/rpt-hr-salesman-of-month.pdf"),
        new("rpt-hr-salesman-of-quarter", "Rpt_HR_SalesMan_Of_Quarter.xls", "Báo cáo Nhân sự TVBH Đại lý theo Quý", "Nhân sự Đại lý", "XLSX + PDF", "/api/v1/export/legacy/rpt-hr-salesman-of-quarter.xlsx", "/api/v1/export/legacy/rpt-hr-salesman-of-quarter.pdf"),
        new("rpt-hr-salesman-of-year", "Rpt_HR_SalesMan_Of_Year.xlsx", "Báo cáo Nhân sự TVBH Đại lý theo Năm", "Nhân sự Đại lý", "XLSX + PDF", "/api/v1/export/legacy/rpt-hr-salesman-of-year.xlsx", "/api/v1/export/legacy/rpt-hr-salesman-of-year.pdf"),
        new("thong-tin-kh-giao-xe", "Thong_tin_KH_giao_xe.xls", "Báo cáo Thông tin Khách hàng & Giao xe (Pivot)", "Giao nhận / Bàn giao", "XLSX + PDF", "/api/v1/export/thong-tin-kh-giao-xe.xlsx", "/api/v1/export/thong-tin-kh-giao-xe.pdf"),
        new("thong-tin-kh-giao-xe-chi-tiet", "Thong_tin_KH_giao_xe_chi_tiet.xls", "Báo cáo Thông tin Khách hàng & Giao xe (Chi tiết VIN)", "Giao nhận / Bàn giao", "XLSX + PDF", "/api/v1/export/legacy/thong-tin-kh-giao-xe-chi-tiet.xlsx", "/api/v1/export/legacy/thong-tin-kh-giao-xe-chi-tiet.pdf")
    ];

    private static readonly (string System, string Screen, string Button, string Note, string SpaRoute)[] SystemPrintMatrix =
    [
        ("Đại lý", "Đại lý quản lý đơn đặt hàng", "In", "Biểu mẫu đơn hàng SOR ĐL", "/sales-orders"),
        ("HTV", "HTC theo dõi đơn hàng", "In", "Biểu mẫu phê duyệt đơn hàng SOR HQ", "/sales-orders"),
        ("Đại lý", "Đại lý quản lý hợp đồng", "In", "Hợp đồng mua bán / PLHĐ đại lý", "/dealer-contracts"),
        ("HTV", "HTC quản lý hợp đồng", "In", "Hợp đồng đại lý chuẩn 3 bên", "/dealer-contracts"),
        ("HTV", "Quản lý LXX", "Print", "Lệnh xuất xe (Car_DeliveryOrder)", "/delivery-orders"),
        ("Đại lý", "QL YC vận tải", "In", "Yêu cầu vận chuyển xe đại lý", "/catalog/sto-transp-req-dts"),
        ("Đại lý", "Đại lý QL biên bản bàn giao", "In", "Biên bản bàn giao xe (BBBG)", "/catalog/car-transport-minutes"),
        ("Đại lý", "Đại lý quản lý BBGN", "In", "Biên bản giao nhận xe", "/catalog/sto-dlv-minutes"),
        ("Đại lý", "Quản lý hợp đồng bán lẻ", "In", "Hợp đồng bán lẻ khách hàng", "/deals"),
        ("HTV", "HTC theo dõi đề nghị GT", "In", "Đề nghị giao hồ sơ xe (Car_DocReqList)", "/catalog/car-doc-req-lists"),
        ("HTV", "HTC theo dõi đề nghị GT TCG", "In", "Đề nghị giấy tờ TCG", "/catalog/car-doc-req-tcg"),
        ("HTV", "Quản lý đề nghị giải chấp", "In", "Đề nghị giải chấp ngân hàng", "/catalog/rd-req-redeems"),
        ("HTV", "Quản lý đề nghị giao hồ sơ", "In", "Đề nghị giao hồ sơ RD", "/catalog/rd-req-invoices"),
        ("HTV", "Quản lý lệnh chuyển kho", "In", "Lệnh điều chuyển kho xe", "/catalog/sto-storage-rearranges"),
        ("HTV", "Quản lý yêu cầu đóng thùng", "In", "Yêu cầu đóng thùng xe chuyên dụng", "/catalog/sto-cb-reqs"),
        ("HTV", "Quản lý lệnh đóng thùng", "In", "Lệnh đóng thùng xe chuyên dụng", "/catalog/sto-rearrange-cbs"),
        ("HTV", "HTC quản lý đề nghị hỗ trợ bán hàng", "In", "Đề nghị hỗ trợ bán lẻ SPL", "/catalog/spl-sp-support-retails"),
        ("HTV", "HTC quản lý công văn", "In/Preview", "Công văn giải chấp / giao dịch NH", "/catalog/rq-banking-transactions"),
        ("HTV", "HTC quản lý CV gia hạn/phát hành lại bảo lãnh, LC", "In/Preview", "Gia hạn bảo lãnh ngân hàng", "/catalog/pmt-grt-claim-exts"),
        ("HTV", "HTC quản lý CPTC và CKTT đại lý TCG", "In CPTC/In CKTT", "Bảng tính CPTC & CKTT (CalcFnExpPmDc)", "/catalog/calc-fn-exp-pm-dc"),
        ("Đại lý", "Đại lý quản lý CPTC và CKTT đại lý TCG", "In CPTC/In CKTT", "Bảng đối chiếu chiết khấu đại lý", "/catalog/prd-payment-req-discounts"),
        ("HTV", "Quản lý hối phiếu", "In hối phiếu/Preview", "Biên bản hối phiếu ngân hàng", "/catalog/bank-bill-minutes"),
        ("HTV", "Quản lý thanh toán PDI", "In", "Phiếu thanh toán kiểm tra PDI", "/catalog/payment-pdis"),
        ("HTV", "Quản lý thanh toán lưu kho", "In", "Bảng kê thanh toán lưu kho", "/catalog/pmt-payment-storages"),
        ("HTV", "Quản lý thanh toán AVN", "In", "Bảng kê thanh toán màn hình AVN", "/catalog/pmt-payment-avnss"),
        ("HTV", "QL lệnh thu hồi xe", "In", "Lệnh thu hồi xe (Sto_CarRetrieve)", "/catalog/sto-car-retrieves"),
        ("HTV", "Quản lý hóa đơn TCG xuất cho HTC", "In/Lưu và in BB điều chỉnh/Lưu và in BB thu hồi", "Hóa đơn VAT TCG", "/catalog/vat-tcg-invoices"),
        ("HTV", "Quản lý hóa đơn HTC xuất cho đại lý", "In/Lưu và in BB điều chỉnh/Lưu và in BB thu hồi", "Hóa đơn VAT HTC", "/catalog/vat-htc-invoices"),
        ("HTV", "Quản lý đề nghị giao hồ sơ xe HTC", "In", "Giao hồ sơ xe phân phối", "/catalog/car-doc-req-lists"),
        ("HTV", "Quản lý YC vận tải", "In", "Yêu cầu vận tải tổng hợp", "/catalog/sto-transp-reqs"),
        ("HTV", "HTC quản lý BBBG", "In", "Phê duyệt biên bản bàn giao HQ", "/catalog/car-transport-minutes"),
        ("HTV", "Quản lý YC vận tải đóng thùng", "In", "Vận tải xe đóng thùng", "/catalog/sto-transp-req-dts"),
        ("HTV", "Quản lý YC vận tải nội bộ", "In", "Vận tải nội bộ kho", "/catalog/sto-transp-req-nbs"),
        ("HTV", "Quản lý YC vận tải thu hồi", "In", "Vận tải thu hồi xe", "/catalog/sto-transp-req-ths"),
        ("HTV", "HTC quản lý BBGN", "In", "Biên bản giao nhận kho HQ", "/catalog/sto-dlv-minutes"),
        ("HTV", "In mã vạch", "In", "Nhãn mã vạch VIN / Phiếu xuất kho", "/vehicles"),
        ("HTV", "Quản lý hợp đồng bán lẻ", "In", "Thỏa thuận hủy bỏ PLHĐ & Hợp đồng BL", "/catalog/dlr-ctr-cancel-minutes")
    ];

    private static readonly string[] DomesticBanksVietin =
    [
        "01204001-NGAN HANG NONG NGHIEP VA PHAT TRIEN NONG THON VIET NAM (AGRIBANK)",
        "01204009-NH NN VA PTNT TT THANH TOAN (AGRIBANK)",
        "01202001-NGAN HANG TMCP DAU TU VA PHAT TRIEN VIET NAM (BIDV)",
        "01311001-NGAN HANG TMCP QUAN DOI HA NOI (MB)",
        "01310001-NGAN HANG TMCP KY THUONG VIET NAM (TECHCOMBANK)",
        "01310012-NH TMCP KY THUONG VIET NAM CN HA THANH (TECHCOMBANK)",
        "79310001-NH TMCP KY THUONG VIET NAM CN HCM (TECHCOMBANK)",
        "01310005-NH TMCP KY THUONG VIET NAM CN HOAN KIEM (TECHCOMBANK)",
        "01358001-NGAN HANG TMCP TIEN PHONG (TPBANK)",
        "01203001-NGAN HANG TMCP NGOAI THUONG VIET NAM (VIETCOMBANK)",
        "01203003-NH TMCP NGOAI THUONG CN HA NOI (VIETCOMBANK)",
        "01203002-NH TMCP NGOAI THUONG SGD (VIETCOMBANK)",
        "79309001-NH TMCP VIET NAM THINH VUONG CN HCM (VPBANK)",
        "01309001-NGAN HANG TMCP VIET NAM THINH VUONG HOI SO (VPBANK)",
        "79307001-NGAN HANG TMCP A CHAU - TP HO CHI MINH (ACB)",
        "01307001-NH TMCP A CHAU CN HA NOI (ACB)",
        "01201001-NGAN HANG TMCP CONG THUONG VIET NAM (VIETINBANK)",
        "01201003-NH TMCP CONG THUONG CN CHUONG DUONG (VIETINBANK)",
        "01321001-NGAN HANG TMCP PHAT TRIEN TP HCM CN HA NOI (HDBANK)",
        "79321001-NGAN HANG TMCP PHAT TRIEN TP HCM (HDBANK)",
        "01357001-NGAN HANG TMCP BUU DIEN LIEN VIET CN HA NOI (LPBANK)",
        "01302001-NGAN HANG TMCP HANG HAI VIET NAM (MSB)"
    ];

    public IReadOnlyList<UnconvertedTemplateDescriptor> GetTemplateCatalog() => LegacyDescriptors;

    public async Task<List<CancelPlhdCandidateDto>> GetCancelPlhdCandidatesAsync()
    {
        var dealers = await db.MstDealers.AsNoTracking().ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);
        var mins = await db.Dms40DlrCtrCancelMinutes.AsNoTracking().OrderByDescending(x => x.CreateDTime).Take(50).ToListAsync();
        var list = mins.Select(m => new CancelPlhdCandidateDto(
            m.Id.ToString(),
            m.CancelMinutesNo,
            m.DlrCtrNo,
            m.DealerCode ?? "-",
            dealers.TryGetValue(m.DealerCode ?? "", out var dn) ? dn : (m.DealerCode ?? "-"),
            m.CancelMinutesStatus,
            m.CreateDTime.ToLocalTime().ToString("dd/MM/yyyy"),
            m.Remark ?? "")).ToList();

        if (list.Count == 0)
        {
            var ctrs = await db.CtDealerContracts.AsNoTracking().OrderByDescending(x => x.CreateDTime).Take(20).ToListAsync();
            foreach (var c in ctrs)
            {
                list.Add(new CancelPlhdCandidateDto(
                    c.DlrCtrNo,
                    $"TT-HPL-{c.DlrCtrNo}",
                    c.DlrCtrNo,
                    c.DealerCode,
                    dealers.TryGetValue(c.DealerCode, out var dn) ? dn : c.DealerCode,
                    c.DlrCtrStatus,
                    c.CreateDTime.ToLocalTime().ToString("dd/MM/yyyy"),
                    "Mẫu thỏa thuận hủy Phụ lục Hợp đồng"));
            }
        }
        return list;
    }

    public async Task<(byte[] Content, string FileName)> ExportMauInHeThongXlsxAsync()
    {
        var dbForms = await db.DlrMstDealerContractFormPrints.AsNoTracking().OrderBy(x => x.TempPrint).ToListAsync();
        using var pkg = new ExcelPackage();

        var ws1 = pkg.Workbook.Worksheets.Add("MauInHeThong");
        ApiExportPdfController.WriteStyledTableSheet(
            ws1,
            "DANH MỤC MẪU IN TOÀN HỆ THỐNG (ĐẠI LÝ & HTV — MauInHeThong.xlsx)",
            $"Tổng số mẫu chuẩn: {SystemPrintMatrix.Length} · Mẫu tùy biến DB: {dbForms.Count}",
            ["STT", "Hệ thống", "Màn hình nghiệp vụ", "Nút thao tác", "Ghi chú biểu mẫu", "Đường dẫn SPA"],
            SystemPrintMatrix.Select((r, i) => (IReadOnlyList<string>)[
                (i + 1).ToString(), r.System, r.Screen, r.Button, r.Note, r.SpaRoute
            ]).ToList());

        var ws2 = pkg.Workbook.Worksheets.Add("MauInHopDong_DB");
        ApiExportPdfController.WriteStyledTableSheet(
            ws2,
            "MẪU IN HỢP ĐỒNG ĐẠI LÝ ĐANG CẤU HÌNH (Dlr_Mst_DealerContractFormPrint)",
            $"Số mẫu đang kích hoạt trong DB: {dbForms.Count}",
            ["Mã mẫu in", "Loại mẫu", "Đại lý", "Tên mẫu in", "Trạng thái", "Ngày tạo", "Cập nhật bởi"],
            dbForms.Select(x => (IReadOnlyList<string>)[
                x.TempPrint, x.TempPrintType, x.DealerCode ?? "ALL", x.TempPrintName,
                x.FlagActive == "1" ? "Hiệu lực" : "Ngừng", x.CreateDTimeUTC.ToLocalTime().ToString("dd/MM/yyyy"), x.LogLUBy ?? "-"
            ]).ToList());

        return (pkg.GetAsByteArray(), $"MauInHeThong_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    public async Task<(byte[] Content, string FileName)> ExportMauInHeThongPdfAsync()
    {
        var dbForms = await db.DlrMstDealerContractFormPrints.AsNoTracking().OrderBy(x => x.TempPrint).ToListAsync();
        var kpis = new List<DmsPdfRenderer.PdfKpiCard>
        {
            new("Tổng mẫu in hệ thống", $"{SystemPrintMatrix.Length}", "Đại lý + HTV"),
            new("Mẫu phía HTV", $"{SystemPrintMatrix.Count(x => x.System == "HTV")}", "Biên bản, LXX, Hóa đơn, NH"),
            new("Mẫu phía Đại lý", $"{SystemPrintMatrix.Count(x => x.System == "Đại lý")}", "SOR, Hợp đồng, BBGN"),
            new("Mẫu cấu hình DB", $"{dbForms.Count}", "Dlr_Mst_DealerContractFormPrint")
        };

        var sections = new List<DmsPdfRenderer.PdfSectionTable>
        {
            new("2. DANH MỤC 37 MẪU IN NGHIỆP VỤ CHUẨN (MauInHeThong)",
                ["STT", "Hệ thống", "Màn hình", "Nút", "Diễn giải biểu mẫu", "Route SPA"],
                SystemPrintMatrix.Select((r, i) => (IReadOnlyList<string>)[
                    (i + 1).ToString(), r.System, r.Screen, r.Button, r.Note, r.SpaRoute
                ]).ToList(),
                [0.4f, 0.7f, 2.2f, 1.3f, 2.0f, 1.4f])
        };

        var bytes = DmsPdfRenderer.RenderSummaryPdf(
            "BẢNG TỔNG HỢP MẪU IN TOÀN HỆ THỐNG (MauInHeThong)",
            "Đối chiếu danh sách nút In/Preview giữa hệ thống Đại lý & HTV trên DMS",
            kpis,
            sections,
            landscape: true);
        return (bytes, $"MauInHeThong_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }

    private sealed record CancelPlhdContext(
        string AgreementNo,
        string AppendixNo,
        string MasterContractNo,
        string MasterContractDate,
        string Location,
        DateTime SignDate,
        string DealerCode,
        string DealerName,
        string DealerAddress,
        string DealerTaxCode,
        string DealerPhone,
        string DealerBankAcc,
        string DealerRepresentative,
        string ReasonSummary,
        string ReferenceStatus);

    private async Task<CancelPlhdContext> ResolveCancelPlhdContextAsync(string idOrNo)
    {
        var key = (idOrNo ?? "").Trim();
        Models.Entities.Dms40DlrCtrCancelMinutes? min = null;
        if (int.TryParse(key, out var numId) && numId > 0)
            min = await db.Dms40DlrCtrCancelMinutes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == numId);
        if (min == null && !string.IsNullOrWhiteSpace(key) && !string.Equals(key, "sample", StringComparison.OrdinalIgnoreCase))
            min = await db.Dms40DlrCtrCancelMinutes.AsNoTracking().FirstOrDefaultAsync(x => x.CancelMinutesNo == key || x.DlrCtrNo == key);

        min ??= await db.Dms40DlrCtrCancelMinutes.AsNoTracking().OrderByDescending(x => x.CreateDTime).FirstOrDefaultAsync();

        var ctrNo = min?.DlrCtrNo;
        var ctCtr = !string.IsNullOrWhiteSpace(ctrNo)
            ? await db.CtDealerContracts.AsNoTracking().FirstOrDefaultAsync(c => c.DlrCtrNo == ctrNo)
            : await db.CtDealerContracts.AsNoTracking().FirstOrDefaultAsync();

        var dealerCode = min?.DealerCode ?? ctCtr?.DealerCode ?? "-";
        var dealer = await db.MstDealers.AsNoTracking().FirstOrDefaultAsync(d => d.DealerCode == dealerCode)
            ?? await db.MstDealers.AsNoTracking().FirstOrDefaultAsync();
        var bankAcc = await db.MstBankAccounts.AsNoTracking().FirstOrDefaultAsync(b => b.DealerCode == dealerCode);

        var agreementNo = min?.CancelMinutesNo ?? $"TT-HPL-{DateTime.Today:yyyyMMdd}-01";
        var appendixNo = !string.IsNullOrWhiteSpace(min?.DlrCtrNo) ? min.DlrCtrNo : (ctCtr?.DlrCtrNo ?? "-");
        var masterNo = ctCtr?.DlrCtrNoParent ?? $"{dealerCode}/HĐNT/HTCVN";
        var signDate = min?.CreateDTime.ToLocalTime() ?? DateTime.Today;

        return new CancelPlhdContext(
            agreementNo,
            appendixNo,
            masterNo,
            ctCtr?.ContractDate?.ToString("dd/MM/yyyy") ?? ctCtr?.CreateDTime.ToString("dd/MM/yyyy") ?? "-",
            "Hà Nội / Ninh Bình",
            signDate,
            dealer?.DealerCode ?? dealerCode,
            dealer?.DealerName ?? "-",
            dealer?.ShowroomAddress ?? dealer?.CompanyAddress ?? dealer?.DealerAddress01 ?? "-",
            dealer?.TaxCode ?? "-",
            dealer?.DealerPhoneNo ?? "-",
            bankAcc != null ? $"{bankAcc.AccountNo} tại {bankAcc.BankCode}" : "-",
            dealer?.DirectorName ?? "-",
            min?.Remark ?? "-",
            min?.CancelMinutesStatus ?? ctCtr?.DlrCtrStatus ?? "A");
    }

    public async Task<(byte[] Content, string FileName)> ExportThoaThuanHuyPlhdPdfAsync(string idOrNo)
    {
        var ctx = await ResolveCancelPlhdContextAsync(idOrNo);
        var kpis = new List<DmsPdfRenderer.PdfKpiCard>
        {
            new("Số Thỏa thuận Hủy PLHĐ", ctx.AgreementNo, $"Trạng thái: {ctx.ReferenceStatus}"),
            new("Phụ lục Hợp đồng bị hủy", ctx.AppendixNo, $"HĐ Nguyên tắc: {ctx.MasterContractNo}"),
            new("Bên A (Nhà phân phối)", "CTCP Liên doanh Ô tô HTV", "MST: 2700919392 · KCN Gián Khẩu, Ninh Bình"),
            new("Bên B (Đại lý)", ctx.DealerName, $"Mã ĐL: {ctx.DealerCode} · MST: {ctx.DealerTaxCode}")
        };

        var clauses = new List<IReadOnlyList<string>>
        {
            new[] { "Quốc hiệu", "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM — Độc lập - Tự do - Hạnh phúc" },
            new[] { "Căn cứ pháp lý", $"Căn cứ Phụ lục Hợp đồng số {ctx.AppendixNo} của Hợp đồng Nguyên tắc số {ctx.MasterContractNo} ký ngày {ctx.MasterContractDate}." },
            new[] { "Thông tin Bên A", "CÔNG TY CỔ PHẦN LIÊN DOANH Ô TÔ HYUNDAI THÀNH CÔNG VIỆT NAM · KCN Gián Khẩu, Gia Viễn, Ninh Bình · MST: 2700919392 · ĐT: 0243 795 1116" },
            new[] { "Thông tin Bên B", $"{ctx.DealerName} · Địa chỉ: {ctx.DealerAddress} · MST: {ctx.DealerTaxCode} · ĐT: {ctx.DealerPhone} · TK: {ctx.DealerBankAcc} · Đại diện: {ctx.DealerRepresentative}" },
            new[] { "Điều 1 (Quyết định hủy)", $"Hai bên quyết định Hủy Phụ lục Hợp đồng số {ctx.AppendixNo} do nguyên nhân bất khả kháng / theo quy định của HTV và đã được Người có thẩm quyền Hai Bên phê duyệt. Lý do: {ctx.ReasonSummary}" },
            new[] { "Điều 2 (Cam kết hiệu lực)", "Kể từ ngày Thỏa thuận Hủy PLHĐ này có hiệu lực, Phụ lục chấm dứt hiệu lực; các Bên không khiếu kiện về nghĩa vụ của Phụ lục đã hủy và tiếp tục thực hiện đúng Hợp đồng Nguyên tắc." },
            new[] { "Hiệu lực & Xác nhận", $"Thỏa thuận có hiệu lực kể từ ngày ký ({ctx.SignDate:dd/MM/yyyy}). Lập thành 02 bản có giá trị pháp lý như nhau cho Bên A và Bên B." }
        };

        var bytes = DmsPdfRenderer.RenderSummaryPdf(
            $"THỎA THUẬN HỦY PHỤ LỤC HỢP ĐỒNG — SỐ {ctx.AgreementNo}",
            $"Bên A: Hyundai Thành Công Việt Nam · Bên B: {ctx.DealerName} ({ctx.DealerCode})",
            kpis,
            [new("NỘI DUNG THỎA THUẬN HỦY BỎ PHỤ LỤC HỢP ĐỒNG (THEO MẪU PHÁP LÝ)", ["Mục", "Nội dung chi tiết"], clauses, [1.5f, 5.5f])],
            landscape: false);

        return (bytes, $"ThoaThuanHuyPLHD_{SanitizeFile(ctx.AgreementNo)}.pdf");
    }

    public async Task<(byte[] Content, string FileName)> ExportThoaThuanHuyPlhdDocxAsync(string idOrNo)
    {
        var ctx = await ResolveCancelPlhdContextAsync(idOrNo);
        var paragraphs = new List<(string Text, bool Bold, string Align)>
        {
            ("CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", true, "center"),
            ("Độc lập - Tự do - Hạnh phúc", true, "center"),
            ("----o0o----", false, "center"),
            ("THỎA THUẬN HỦY PHỤ LỤC HỢP ĐỒNG", true, "center"),
            ($"Số: {ctx.AgreementNo}", true, "center"),
            ($"- Căn cứ vào Phụ lục Hợp đồng số {ctx.AppendixNo} của Hợp đồng Nguyên tắc số {ctx.MasterContractNo} ký ngày {ctx.MasterContractDate}.", false, "left"),
            ($"Hôm nay, tại {ctx.Location}, ngày {ctx.SignDate:dd} tháng {ctx.SignDate:MM} năm {ctx.SignDate:yyyy}, chúng tôi gồm:", false, "left"),
            ("BÊN A: CÔNG TY CỔ PHẦN LIÊN DOANH Ô TÔ HYUNDAI THÀNH CÔNG VIỆT NAM", true, "left"),
            ("Địa chỉ: Khu công nghiệp Gián Khẩu, Xã Gia Trấn, Huyện Gia Viễn, Tỉnh Ninh Bình. Mã số thuế: 2700919392", false, "left"),
            ("Điện thoại: 02437951116", false, "left"),
            ("Số tài khoản: 8681166886688 tại NH MB - CN Hoàng Quốc Việt; 2266686868 tại NH Vietcombank - CN Sở Giao Dịch; 19188822888666 tại NH Techcombank - Hội sở", false, "left"),
            ("Đại diện: Người có thẩm quyền HTV        Chức vụ: Giám đốc Kinh doanh", false, "left"),
            ($"BÊN B: {ctx.DealerName} (Mã đại lý: {ctx.DealerCode})", true, "left"),
            ($"Địa chỉ: {ctx.DealerAddress}", false, "left"),
            ($"Mã số thuế: {ctx.DealerTaxCode}        Điện thoại: {ctx.DealerPhone}", false, "left"),
            ($"Số tài khoản: {ctx.DealerBankAcc}", false, "left"),
            ($"Đại diện: {ctx.DealerRepresentative}        Chức vụ: Giám đốc", false, "left"),
            ("Sau khi thỏa thuận, hai bên thống nhất ký kết Thỏa thuận hủy Phụ lục Hợp đồng với nội dung cụ thể như sau:", false, "left"),
            ($"Điều 1: Hai bên quyết định Hủy Phụ lục Hợp đồng số {ctx.AppendixNo} (sau đây gọi tắt là \"Phụ lục\") do:", true, "left"),
            ("- Nguyên nhân Bất khả kháng hoặc;", false, "left"),
            ("- Nguyên nhân khác theo quy định của HTV hoặc;", false, "left"),
            ($"- Việc Hủy PLHĐ đã được Người có thẩm quyền của Hai Bên phê duyệt ({ctx.ReasonSummary}).", false, "left"),
            ("Điều 2: Hai bên cam kết:", true, "left"),
            ("- Kể từ ngày Thỏa thuận Hủy PLHĐ này có hiệu lực, Phụ lục sẽ tự động chấm dứt hiệu lực; các Bên cam kết không có bất kỳ thắc mắc hay khiếu kiện về việc thực hiện nghĩa vụ của nhau. Các Bên tiếp tục thực hiện đúng quy định của Hợp đồng Nguyên tắc;", false, "left"),
            ("- Thỏa thuận Hủy PLHĐ này có hiệu lực kể từ ngày ký;", false, "left"),
            ("- Hai Bên đồng ý với toàn bộ nội dung trong Thỏa thuận này và ký tên xác nhận dưới đây.", false, "left"),
            ("", false, "left"),
            ("          ĐẠI DIỆN BÊN A                                        ĐẠI DIỆN BÊN B", true, "left"),
            ("       (Ký và ghi rõ họ tên)                                 (Ký và ghi rõ họ tên)", false, "left")
        };

        var docxBytes = BuildPureOpenXmlDocx($"Thỏa thuận hủy Phụ lục Hợp đồng {ctx.AgreementNo}", paragraphs);
        return (docxBytes, $"ThoaThuanHuyPLHD_{SanitizeFile(ctx.AgreementNo)}.docx");
    }

    private static byte[] BuildPureOpenXmlDocx(string title, IReadOnlyList<(string Text, bool Bold, string Align)> paragraphs)
    {
        var bodyXml = new StringBuilder();
        foreach (var (text, bold, align) in paragraphs)
        {
            var escaped = SecurityElement.Escape(text) ?? "";
            bodyXml.Append("<w:p><w:pPr>");
            if (align == "center") bodyXml.Append("<w:jc w:val=\"center\"/>");
            bodyXml.Append("<w:spacing w:after=\"120\" w:line=\"276\" w:lineRule=\"auto\"/></w:pPr>");
            bodyXml.Append("<w:r><w:rPr><w:rFonts w:ascii=\"Times New Roman\" w:hAnsi=\"Times New Roman\" w:cs=\"Times New Roman\"/><w:sz w:val=\"24\"/>");
            if (bold) bodyXml.Append("<w:b/>");
            bodyXml.Append("</w:rPr><w:t xml:space=\"preserve\">").Append(escaped).Append("</w:t></w:r></w:p>");
        }

        var documentXml = $"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
              <w:body>
                {bodyXml}
                <w:sectPr><w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1134" w:right="1134" w:bottom="1134" w:left="1417" w:header="708" w:footer="708"/></w:sectPr>
              </w:body>
            </w:document>
            """;

        const string contentTypesXml = """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
              <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
              <Default Extension="xml" ContentType="application/xml"/>
              <Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/>
              <Override PartName="/docProps/core.xml" ContentType="application/vnd.openxmlformats-package.core-properties+xml"/>
            </Types>
            """;

        const string rootRelsXml = """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
              <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/>
              <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties" Target="docProps/core.xml"/>
            </Relationships>
            """;

        const string docRelsXml = """
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"/>
            """;

        var coreXml = $"""
            <?xml version="1.0" encoding="UTF-8" standalone="yes"?>
            <cp:coreProperties xmlns:cp="http://schemas.openxmlformats.org/package/2006/metadata/core-properties" xmlns:dc="http://purl.org/dc/elements/1.1/">
              <dc:title>{SecurityElement.Escape(title)}</dc:title>
              <dc:creator>MiniDMS</dc:creator>
            </cp:coreProperties>
            """;

        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, leaveOpen: true))
        {
            WriteZipEntry(zip, "[Content_Types].xml", contentTypesXml.Trim());
            WriteZipEntry(zip, "_rels/.rels", rootRelsXml.Trim());
            WriteZipEntry(zip, "word/_rels/document.xml.rels", docRelsXml.Trim());
            WriteZipEntry(zip, "word/document.xml", documentXml.Trim());
            WriteZipEntry(zip, "docProps/core.xml", coreXml.Trim());
        }
        return ms.ToArray();
    }

    private static void WriteZipEntry(ZipArchive zip, string path, string content)
    {
        var entry = zip.CreateEntry(path, System.IO.Compression.CompressionLevel.Optimal);
        using var sw = new StreamWriter(entry.Open(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
        sw.Write(content);
    }

    private async Task<List<IReadOnlyList<string>>> BuildVietinBankRowsAsync(string? dealerCode)
    {
        var dc = string.IsNullOrWhiteSpace(dealerCode) ? null : dealerCode.Trim();
        var dealers = await db.MstDealers.AsNoTracking().ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);
        var bankAccs = await db.MstBankAccounts.AsNoTracking().Where(x => x.FlagActive == "1").ToListAsync();
        var pmts = await db.PmtPayments.AsNoTracking()
            .Where(p => p.PaymentStatus != "C" && (dc == null || p.DealerCode == dc))
            .OrderByDescending(p => p.CreatedDate).Take(50).ToListAsync();

        var rows = new List<IReadOnlyList<string>>();
        var stt = 1;
        foreach (var p in pmts)
        {
            var acc = bankAccs.FirstOrDefault(a => string.Equals(a.DealerCode, p.DealerCode, StringComparison.OrdinalIgnoreCase))
                      ?? bankAccs.FirstOrDefault();
            var dName = dealers.TryGetValue(p.DealerCode, out var dn) ? dn : p.DealerCode;
            var bankBranch = acc?.BankCode != null ? $"VietinBank - CN {acc.BankCode}" : "-";
            rows.Add([
                (stt++).ToString(),
                "CÔNG TY CỔ PHẦN LIÊN DOANH Ô TÔ HYUNDAI THÀNH CÔNG VIỆT NAM",
                bankBranch,
                acc?.AccountNo ?? "-",
                p.PaymentNo,
                p.CreatedDate.ToString("dd/MM/yyyy"),
                $"Thanh toán tiền xe ô tô Hyundai cho {dName} ({p.PaymentType})",
                p.TotalAmount.ToString("N0"),
                "VND",
                p.PaymentValue.ToString("N0"),
                "VND"
            ]);
        }

        if (rows.Count == 0)
            rows.Add(EmptyRow(11));
        return rows;
    }

    public async Task<(byte[] Content, string FileName)> ExportVietinBankXlsxAsync(string? dealerCode = null)
    {
        var rows = await BuildVietinBankRowsAsync(dealerCode);
        var floorplanRows = await BuildVietinBankFloorplanRowsAsync(dealerCode);
        using var pkg = new ExcelPackage();
        var ws1 = pkg.Workbook.Worksheets.Add("Danh sách thanh toán");
        ApiExportPdfController.WriteStyledTableSheet(
            ws1,
            "BẢNG KÊ SỬ DỤNG VỐN VAY VIETINBANK — DANH SÁCH THANH TOÁN",
            $"Chuẩn mẫu Bang ke su dung von vay template_final.xlsx · Tổng số khoản chi: {rows.Count}",
            ["STT", "Tên người hưởng (*)", "Tên chi nhánh Ngân hàng thụ hưởng (*)", "TK hưởng (*)", "Số Hoá đơn (hợp đồng)", "Ngày", "Mặt hàng/Mục đích", "Số tiền trên hóa đơn (HĐ)", "Loại tiền (HĐ)", "Số tiền nhận nợ (*)", "Loại tiền (NN)"],
            rows);

        var wsFloorplan = pkg.Workbook.Worksheets.Add("Bảng kê Floorplan VIN");
        ApiExportPdfController.WriteStyledTableSheet(
            wsFloorplan,
            "BẢNG KÊ GIẢI NGÂN VỐN VAY FLOORPLAN THEO VIN (VIETINBANK)",
            $"Chi tiết số VIN, số khế ước/bảo lãnh, lãi suất vay và hạn mức tín dụng · Tổng dòng: {floorplanRows.Count}",
            ["STT", "Số VIN", "Mã đại lý", "Tên đại lý", "Dòng xe", "Số khế ước / Bảo lãnh", "Ngân hàng", "Hạn mức tín dụng (VNĐ)", "Dư nợ giải ngân (VNĐ)", "Lãi suất (%/năm)", "Ngày giải ngân", "Ngày đáo hạn", "Trạng thái"],
            floorplanRows);

        var ws2 = pkg.Workbook.Worksheets.Add("Ngân hàng trong nước");
        ApiExportPdfController.WriteStyledTableSheet(
            ws2,
            "TRA CỨU MÃ NGÂN HÀNG TRONG NƯỚC (VIETINBANK TEMPLATE)",
            $"Số lượng ngân hàng tham chiếu: {DomesticBanksVietin.Length}",
            ["Mã - Tên Ngân hàng thụ hưởng"],
            DomesticBanksVietin.Select(b => (IReadOnlyList<string>)[b]).ToList());

        return (pkg.GetAsByteArray(), $"BangKeVonVay_VietinBank_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
    }

    private async Task<List<IReadOnlyList<string>>> BuildVietinBankFloorplanRowsAsync(string? dealerCode)
    {
        var dc = string.IsNullOrWhiteSpace(dealerCode) ? null : dealerCode.Trim();
        var dealers = await db.MstDealers.AsNoTracking().ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);
        var bankDealers = await db.MstBankDealers.AsNoTracking()
            .Where(b => b.FlagActive == "1" && (dc == null || b.DealerCode == dc))
            .ToListAsync();
        var guarantees = await db.PmtGuarantees.AsNoTracking()
            .Where(g => g.GuaranteeStatus != "C" && (dc == null || g.DealerCode == dc))
            .OrderByDescending(g => g.DateOpen).Take(60).ToListAsync();
        var cars = await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == "1" && !string.IsNullOrWhiteSpace(c.VIN) && (dc == null || c.DealerCode == dc))
            .OrderByDescending(c => c.CreatedDate).Take(60).ToListAsync();
        var vins = await db.CarVins.AsNoTracking().OrderByDescending(v => v.StoreDate ?? v.InStorageDate).Take(60).ToListAsync();

        var carByVin = cars.GroupBy(c => c.VIN!, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        var rows = new List<IReadOnlyList<string>>();
        var stt = 1;
        foreach (var v in vins)
        {
            carByVin.TryGetValue(v.VIN, out var car);
            var dCode = car?.DealerCode ?? guarantees.FirstOrDefault()?.DealerCode ?? "DL001";
            if (dc != null && !string.Equals(dCode, dc, StringComparison.OrdinalIgnoreCase)) continue;
            var dName = dealers.TryGetValue(dCode, out var dn) ? dn : dCode;
            var bd = bankDealers.FirstOrDefault(b => string.Equals(b.DealerCode, dCode, StringComparison.OrdinalIgnoreCase))
                     ?? bankDealers.FirstOrDefault();
            var grt = guarantees.FirstOrDefault(g => string.Equals(g.DealerCode, dCode, StringComparison.OrdinalIgnoreCase))
                      ?? guarantees.FirstOrDefault();

            var bankCode = !string.IsNullOrWhiteSpace(v.MortageBankCode) ? v.MortageBankCode! : (grt?.BankCode ?? bd?.BankCode ?? "VIETINBANK");
            var kheUoc = grt?.BankGuaranteeNo ?? bd?.CreditContractNo ?? $"KU-VTB-{dCode}-{stt:D3}";
            var creditLimit = bd?.CreditAmount > 0 ? bd.CreditAmount : 20_000_000_000m;
            var disbursed = car?.UnitPriceActual > 0 ? car.UnitPriceActual : (v.TInvoicePrice ?? v.TCGUnitPrice ?? 780_000_000m);
            var interestRate = grt?.Fee is > 0 and <= 20m ? grt.Fee.Value : 7.50m;
            var openDate = (v.MortageStartDate ?? grt?.DateOpen ?? v.StoreDate ?? DateTime.Today).ToString("dd/MM/yyyy");
            var dueDate = (v.MortageEndDate ?? grt?.DateExpired ?? DateTime.Today.AddDays(90)).ToString("dd/MM/yyyy");
            var status = v.MortageEndDate.HasValue ? "Đã giải chấp" : "Đang dư nợ";

            rows.Add([
                (stt++).ToString(),
                v.VIN,
                dCode,
                dName,
                v.ModelCode ?? car?.ModelCode ?? "HYUNDAI",
                kheUoc,
                bankCode,
                creditLimit.ToString("N0"),
                disbursed.ToString("N0"),
                $"{interestRate:N2}%",
                openDate,
                dueDate,
                status
            ]);
        }

        if (rows.Count == 0)
            rows.Add(EmptyRow(13));
        return rows;
    }

    public async Task<(byte[] Content, string FileName)> ExportVietinBankPdfAsync(string? dealerCode = null)
    {
        var rows = await BuildVietinBankRowsAsync(dealerCode);
        var bytes = DmsPdfRenderer.RenderTablePdf(
            "BẢNG KÊ SỬ DỤNG VỐN VAY NGÂN HÀNG VIETINBANK",
            $"Tổng số bút toán nhận nợ: {rows.Count} · Định dạng chuẩn chứng từ giải ngân VietinBank",
            ["STT", "Tên người hưởng (*)", "NH thụ hưởng (*)", "TK hưởng (*)", "Số HĐ/Phiếu", "Ngày", "Mục đích", "ST Hóa đơn", "Tiền", "ST Nhận nợ (*)", "Tiền"],
            rows);
        return (bytes, $"BangKeVonVay_VietinBank_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
    }

    public async Task<(byte[] Content, string FileName)> ExportLegacyReportAsync(string slug, string format, string? dealerCode = null)
    {
        var s = (slug ?? "").Trim().ToLowerInvariant();
        var fmt = (format ?? "xlsx").Trim().ToLowerInvariant();

        if (s == "mau-in-he-thong")
            return fmt == "pdf" ? await ExportMauInHeThongPdfAsync() : await ExportMauInHeThongXlsxAsync();
        if (s == "bang-ke-von-vay-vietinbank")
            return fmt == "pdf" ? await ExportVietinBankPdfAsync(dealerCode) : await ExportVietinBankXlsxAsync(dealerCode);
        if (s == "thoa-thuan-huy-plhd")
            return fmt == "docx" ? await ExportThoaThuanHuyPlhdDocxAsync("sample") : await ExportThoaThuanHuyPlhdPdfAsync("sample");

        var payload = await BuildLegacyTabularAsync(s, dealerCode);
        if (fmt == "pdf")
        {
            var pdfBytes = DmsPdfRenderer.RenderTablePdf(payload.Title, payload.Subtitle, payload.Columns, payload.Rows);
            return (pdfBytes, $"{payload.BaseFileName}.pdf");
        }

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add(payload.SheetName);
        ApiExportPdfController.WriteStyledTableSheet(ws, payload.Title, payload.Subtitle, payload.Columns, payload.Rows);
        return (pkg.GetAsByteArray(), $"{payload.BaseFileName}.xlsx");
    }

    private async Task<TabularPayload> BuildLegacyTabularAsync(string slug, string? dealerCode)
    {
        var dc = string.IsNullOrWhiteSpace(dealerCode) ? null : dealerCode.Trim();
        var dealers = await db.MstDealers.AsNoTracking().ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);

        switch (slug)
        {
            case "bao-cao-pivot-hd-ban-le":
            case "bao-cao-pivot-hd-ban-le-chi-tiet":
            {
                var ctrs = await db.DlrContracts.AsNoTracking().Include(c => c.Details)
                    .Where(c => dc == null || c.DealerCode == dc)
                    .OrderByDescending(c => c.CreatedDate).Take(80).ToListAsync();
                if (slug == "bao-cao-pivot-hd-ban-le")
                {
                    var grouped = ctrs.GroupBy(c => new { c.DealerCode, Status = c.DlrCtrStatus })
                        .Select(g => (IReadOnlyList<string>)[
                            g.Key.DealerCode,
                            dealers.TryGetValue(g.Key.DealerCode, out var dn) ? dn : g.Key.DealerCode,
                            g.Key.Status,
                            g.Count().ToString(),
                            g.SelectMany(x => x.Details).Sum(d => d.Qty).ToString("N0"),
                            g.SelectMany(x => x.Details).Sum(d => d.TotalPrice).ToString("N0")
                        ]).ToList();
                    if (grouped.Count == 0) grouped.Add(EmptyRow(6));
                    return new("BÁO CÁO PIVOT HỢP ĐỒNG BÁN LẺ (Bao_cao_Pivot_HĐ_Ban_le)", $"Tổng nhóm: {grouped.Count}", "Pivot_HD_BanLe",
                        ["Mã ĐL", "Tên Đại lý", "Trạng thái", "Số Hợp đồng", "Tổng SL xe", "Tổng giá trị (VNĐ)"], grouped, "Bao_cao_Pivot_HD_Ban_le");
                }
                var details = ctrs.SelectMany(c => c.Details.DefaultIfEmpty(), (c, d) => (IReadOnlyList<string>)[
                    c.DlrContractNo, c.DealerCode, dealers.TryGetValue(c.DealerCode, out var dn) ? dn : c.DealerCode,
                    c.FullName ?? "-", d?.ModelCode ?? "-", d?.SpecCode ?? "-", d?.ColorCode ?? "-",
                    (d?.Qty ?? 1).ToString("N0"), (d?.UnitPrice ?? 0m).ToString("N0"), c.DlrCtrStatus
                ]).ToList();
                return new("CHI TIẾT HỢP ĐỒNG BÁN LẺ (Bao_cao_Pivot_HĐ_Ban_le_chi_tiet)", $"Tổng dòng: {details.Count}", "ChiTiet_HD_BanLe",
                    ["Số HĐBL", "Mã ĐL", "Tên Đại lý", "Khách hàng", "Model", "Spec", "Màu", "SL", "Đơn giá", "Trạng thái"], details, "Bao_cao_Pivot_HD_Ban_le_chi_tiet");
            }

            case "bao-cao-du-kien-co-lxx":
            case "bao-cao-du-kien-co-lxx-chi-tiet":
            {
                var p = await pivotLxxSvc.GetPivotAsync(new PivotLxxExpectFilterDto { DealerCode = dc });
                if (slug == "bao-cao-du-kien-co-lxx")
                {
                    var rows = p.MatrixRows.Select(r => (IReadOnlyList<string>)[
                        r.DealerCode, r.DealerName, r.ModelCode, r.SpecCode, r.SpecDescription ?? "-", r.ColorNameVN ?? r.ColorCode ?? "-",
                        r.ExpectedDate?.ToString("dd/MM/yyyy") ?? "-", r.TotalCars.ToString()
                    ]).ToList();
                    return new("BÁO CÁO PIVOT DỰ KIẾN CÓ LỆNH XUẤT XE (Bao_cao_du_kien_co_LXX)", $"Tổng xe: {p.Summary.TotalCars}", "Pivot_DuKien_LXX",
                        ["Mã ĐL", "Tên Đại lý", "Model", "Spec", "Mô tả Spec", "Màu", "Ngày DK LXX", "Số lượng"], rows, "Bao_cao_du_kien_co_LXX");
                }
                var dtl = p.Details.Items.Select(d => (IReadOnlyList<string>)[
                    d.CarId ?? "-", d.DealerCode ?? "-", d.DealerName ?? "-", d.SOCode ?? "-", d.ModelCode ?? "-", d.SpecCode ?? "-", d.VIN ?? "-",
                    d.LXXExpectedDate?.ToString("dd/MM/yyyy") ?? "-", d.DutyCompletedPercent.ToString("N1") + "%"
                ]).ToList();
                return new("CHI TIẾT DỰ KIẾN CÓ LỆNH XUẤT XE (Bao_cao_du_kien_co_LXX_chi_tiet)", $"Tổng xe: {dtl.Count}", "ChiTiet_DuKien_LXX",
                    ["Mã xe", "Mã ĐL", "Tên Đại lý", "Số SOR", "Model", "Spec", "Số VIN", "Ngày DK LXX", "% Hoàn thành NV"], dtl, "Bao_cao_du_kien_co_LXX_chi_tiet");
            }

            case "bao-cao-tinh-phat-thanh-toan-cham":
            {
                var res = await penaltySvc.SearchDetailAsync(new RptPenaltyPmtDelaySearchFilter { DealerCodeInput = dc, PageSize = 500 });
                var rows = res.Items.Select(m => (IReadOnlyList<string>)[
                    m.DealerCode, dealers.TryGetValue(m.DealerCode, out var dn) ? dn : m.DealerCode, m.SOCode ?? "-", m.CarId, m.OSO_ApprovedDate2?.ToString("dd/MM/yyyy") ?? "-",
                    m.CC_UnitPriceActual.ToString("N0"), m.QtyDateDelayPmtCoc.ToString(), m.QtyDateDelayPmtGrm.ToString(),
                    m.TotalDatePenalty.ToString(), m.TotalPercentDelayPmtCoc.ToString("N2") + "%", m.AmountPenaltyTTC.ToString("N0"), m.AmountPenaltyTTC.ToString("N0")
                ]).ToList();
                var totalPen = res.Items.Sum(x => x.AmountPenaltyTTC);
                return new("BÁO CÁO TÍNH PHẠT THANH TOÁN CHẬM TTC (Bao_cao_tinh_phat_thanh_toan_cham)", $"Tổng dòng: {rows.Count} · Tổng phạt TTC: {totalPen:N0} VNĐ", "Phat_ThanhToanCham",
                    ["Mã ĐL", "Tên Đại lý", "Số SOR", "Mã xe", "Ngày duyệt", "Đơn giá", "Trễ cọc", "Trễ BL", "Tổng ngày phạt", "% Trễ cọc", "Tiền phạt TTC", "Phạt thực tế"], rows, "Bao_cao_tinh_phat_thanh_toan_cham");
            }

            case "bao-cao-khvt":
            case "bao-cao-khvt-chi-tiet":
            {
                var reqs = await db.StoTranspReqs.AsNoTracking().Include(x => x.Details)
                    .OrderByDescending(x => x.CreatedDate).Take(60).ToListAsync();
                if (slug == "bao-cao-khvt")
                {
                    var rows = reqs.Select(r => (IReadOnlyList<string>)[
                        r.TranspReqNo, r.TransporterCode ?? "-", r.CreatedDate.ToString("dd/MM/yyyy"),
                        r.TranspReqStatus, r.Details.Count.ToString(), r.Remark ?? ""
                    ]).ToList();
                    return new("BÁO CÁO KẾ HOẠCH VẬN TẢI (Bao_cao_KHVT)", $"Số lệnh vận tải: {rows.Count}", "BaoCao_KHVT",
                        ["Số YCVT", "Đơn vị vận tải", "Ngày tạo", "Trạng thái", "Số lượng xe", "Ghi chú"], rows, "Bao_cao_KHVT");
                }
                var dtl = reqs.SelectMany(r => r.Details.DefaultIfEmpty(), (r, d) => (IReadOnlyList<string>)[
                    r.TranspReqNo, r.TransporterCode ?? "-", d?.VIN ?? "-", d?.CarId ?? "-",
                    d?.CCDealerCode ?? r.DealerCode ?? "-", d?.CDODStorageCode ?? "-", d?.TStorageCode ?? "-", r.TranspReqStatus
                ]).ToList();
                return new("BÁO CÁO KẾ HOẠCH VẬN TẢI CHI TIẾT (Bao_cao_KHVT_Chi_tiet)", $"Tổng xe vận chuyển: {dtl.Count}", "KHVT_ChiTiet",
                    ["Số YCVT", "Đơn vị VT", "Số VIN", "Mã xe", "Đại lý nhận", "Kho xuất", "Kho đích", "Trạng thái"], dtl, "Bao_cao_KHVT_Chi_tiet");
            }

            case "bao-cao-du-kien-dong-tien-tt":
            case "bao-cao-du-kien-dong-tien-tt-chi-tiet":
            {
                var grts = await db.PmtGuarantees.AsNoTracking().Include(g => g.Details)
                    .Where(g => g.GuaranteeStatus != "C" && (dc == null || g.DealerCode == dc))
                    .OrderBy(g => g.DateExpired).Take(80).ToListAsync();
                if (slug == "bao-cao-du-kien-dong-tien-tt")
                {
                    var grouped = grts.GroupBy(g => new { g.BankCodeMonitor, g.BankCode, g.BankName })
                        .Select((g, i) => (IReadOnlyList<string>)[
                            (i + 1).ToString(), g.Key.BankCodeMonitor ?? g.Key.BankCode, g.Key.BankCode,
                            g.Key.BankName ?? g.Key.BankCode, g.SelectMany(x => x.Details).Count().ToString(),
                            g.Sum(x => x.TotalAmount).ToString("N0"), g.Sum(x => x.AvailableGuarantee).ToString("N0")
                        ]).ToList();
                    return new("BÁO CÁO DỰ KIẾN DÒNG TIỀN THANH TOÁN (BaoCaoDuKienDongTienTT)", $"Tổng nhóm NH: {grouped.Count}", "DongTien_DuKien",
                        ["TT", "NH Giám sát", "Mã NH PHBL", "Ngân hàng PHBL", "Số xe BL", "Giá trị BL (VNĐ)", "ST BL chưa TT (VNĐ)"], grouped, "BaoCaoDuKienDongTienTT");
                }
                var dtl = grts.SelectMany(g => g.Details.DefaultIfEmpty(), (g, d) => (IReadOnlyList<string>)[
                    g.GuaranteeNo, g.DealerCode, g.BankCode, d?.CarId ?? "-", d?.ModelCode ?? "-",
                    g.DateOpen.ToString("dd/MM/yyyy"), g.DateExpired.ToString("dd/MM/yyyy"),
                    (d?.GuaranteeValue ?? g.TotalAmount).ToString("N0"), (d?.PMPDGuaranteeRemain ?? g.AvailableGuarantee).ToString("N0")
                ]).ToList();
                return new("CHI TIẾT DỰ KIẾN DÒNG TIỀN THANH TOÁN (BaoCaoDuKienDongTienTT_ChiTiet)", $"Tổng dòng: {dtl.Count}", "DongTien_ChiTiet",
                    ["Số BL", "Đại lý", "Ngân hàng", "Mã xe", "Model", "Ngày mở", "Ngày hết hạn", "GT Bảo lãnh", "Còn phải TT"], dtl, "BaoCaoDuKienDongTienTT_ChiTiet");
            }

            case "bao-cao-ton-kho-toi-thieu":
            {
                var mins = await db.MstMinInventories.AsNoTracking().OrderBy(x => x.ModelCode).ToListAsync();
                var cars = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1" && c.DeliveryStatus != "F" && (dc == null || c.DealerCode == dc)).ToListAsync();
                var rows = mins.Select(m =>
                {
                    var cur = cars.Count(c => string.Equals(c.ModelCode, m.ModelCode, StringComparison.OrdinalIgnoreCase)
                                           && (string.IsNullOrWhiteSpace(m.SpecCode) || string.Equals(c.SpecCode, m.SpecCode, StringComparison.OrdinalIgnoreCase)));
                    return (IReadOnlyList<string>)[
                        dc ?? "ALL", dc != null && dealers.TryGetValue(dc, out var dn) ? dn : "Toàn hệ thống",
                        m.ModelCode, m.SpecCode ?? "-", m.QtyInv.ToString("N0"), cur.ToString("N0"),
                        (cur - m.QtyInv).ToString("N0")
                    ];
                }).ToList();
                return new("BÁO CÁO ĐỊNH MỨC TỒN KHO TỐI THIỂU (Bao_cao_ton_kho_toi_thieu)", $"Tổng dòng: {rows.Count}", "TonKho_ToiThieu",
                    ["Phạm vi", "Tên Đại lý", "Model", "Spec", "Định mức tối thiểu", "Tồn hiện tại", "Chênh lệch"], rows, "Bao_cao_ton_kho_toi_thieu");
            }

            case "rpt-hr-salesman-of-month":
            case "rpt-hr-salesman-of-quarter":
            case "rpt-hr-salesman-of-year":
            {
                var sms = await db.MstSalesMen.AsNoTracking().Include(x => x.Certificates)
                    .Where(x => dc == null || x.DealerCode == dc)
                    .ToListAsync();
                var periodTag = slug switch
                {
                    "rpt-hr-salesman-of-quarter" => $"Quý {(DateTime.Today.Month - 1) / 3 + 1}/{DateTime.Today.Year}",
                    "rpt-hr-salesman-of-year" => $"Năm {DateTime.Today.Year}",
                    _ => DateTime.Today.ToString("yyyy-MM")
                };
                var grouped = sms.GroupBy(x => new { x.DealerCode, x.SMType })
                    .Select(g => (IReadOnlyList<string>)[
                        g.Key.DealerCode,
                        dealers.TryGetValue(g.Key.DealerCode, out var dn) ? dn : g.Key.DealerCode,
                        g.Key.SMType,
                        periodTag,
                        g.Count().ToString(),
                        g.Count(x => x.FlagActive == "1" && x.SMStatus != "0").ToString(),
                        g.Count(x => x.SMStatus == "0").ToString(),
                        g.Sum(x => x.Certificates.Count).ToString()
                    ]).ToList();
                var fn = slug switch
                {
                    "rpt-hr-salesman-of-quarter" => "Rpt_HR_SalesMan_Of_Quarter",
                    "rpt-hr-salesman-of-year" => "Rpt_HR_SalesMan_Of_Year",
                    _ => "Rpt_HR_SalesMan_Of_Month"
                };
                return new($"BÁO CÁO NHÂN SỰ ĐẠI LÝ ({fn})", $"Kỳ báo cáo: {periodTag} · Tổng nhóm: {grouped.Count}", fn,
                    ["Mã ĐL", "Tên Đại lý", "Loại NV", "Kỳ", "Tổng NS", "Đang làm", "Nghỉ việc", "Tổng Chứng chỉ"], grouped, fn);
            }

            case "thong-tin-kh-giao-xe":
            case "thong-tin-kh-giao-xe-chi-tiet":
            default:
            {
                var cars = await db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1" && (dc == null || c.DealerCode == dc))
                    .OrderByDescending(c => c.LogLUDateTime).Take(80).ToListAsync();
                if (slug == "thong-tin-kh-giao-xe")
                {
                    var grouped = cars.GroupBy(c => new { c.DealerCode, c.ModelCode, c.SpecDescription, c.DeliveryStatus })
                        .Select(g => (IReadOnlyList<string>)[
                            g.Key.DealerCode, dealers.TryGetValue(g.Key.DealerCode, out var dn) ? dn : g.Key.DealerCode,
                            g.Key.ModelCode, g.Key.SpecDescription ?? g.Key.ModelCode, g.Key.DeliveryStatus,
                            g.Count().ToString(), g.Average(x => x.DutyCompletePercent).ToString("N1") + "%"
                        ]).ToList();
                    return new("THÔNG TIN KẾ HOẠCH GIAO XE (Thong_tin_KH_giao_xe)", $"Tổng dòng: {grouped.Count}", "KH_GiaoXe",
                        ["Mã ĐL", "Tên Đại lý", "Model", "Mô tả Spec", "Trạng thái giao", "Tổng xe", "TB % Nghĩa vụ"], grouped, "Thong_tin_KH_giao_xe");
                }
                var cdoMap = await db.CarDeliveryOrderDetails.AsNoTracking()
                    .GroupBy(d => d.CarId)
                    .ToDictionaryAsync(g => g.Key, g => g.OrderByDescending(x => x.Id).Select(x => x.DeliveryOrderNo).FirstOrDefault());
                var dtl = cars.Select(c => (IReadOnlyList<string>)[
                    c.CarId, c.SOCode, c.DealerCode, dealers.TryGetValue(c.DealerCode, out var dn) ? dn : c.DealerCode,
                    c.ModelCode, c.SpecCode, c.SpecDescription ?? "-", c.ColorCode, c.VIN ?? "-",
                    cdoMap.TryGetValue(c.CarId, out var cdoNo) && !string.IsNullOrWhiteSpace(cdoNo) ? cdoNo : (c.FlagCarDeliveryOrder == "1" ? $"LXX-{c.CarId}" : "-"),
                    c.DutyCompletePercent.ToString("N1") + "%", c.DeliveryStatus
                ]).ToList();
                return new("CHI TIẾT KẾ HOẠCH GIAO XE (Thong_tin_KH_giao_xe_chi_tiet)", $"Tổng xe: {dtl.Count}", "KH_GiaoXe_ChiTiet",
                    ["Mã xe", "Số SOR", "Mã ĐL", "Tên Đại lý", "Model", "Spec", "Mô tả", "Màu", "Số VIN", "Số LXX", "% NV", "Trạng thái"], dtl, "Thong_tin_KH_giao_xe_chi_tiet");
            }
        }
    }

    internal const string NoDataMessage = "Không có dữ liệu phù hợp bộ lọc";

    private static IReadOnlyList<string> EmptyRow(int columns)
    {
        var r = new string[columns];
        Array.Fill(r, "");
        r[Math.Min(1, columns - 1)] = NoDataMessage;
        return r;
    }

    private static string SanitizeFile(string s)
    {
        var sb = new StringBuilder();
        foreach (var ch in s)
            sb.Append(char.IsLetterOrDigit(ch) || ch is '-' or '_' ? ch : '_');
        return sb.Length == 0 ? "MiniDMS" : sb.ToString();
    }
}
