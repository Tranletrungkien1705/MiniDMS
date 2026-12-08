using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST Endpoints cho toàn bộ Mẫu in &amp; Báo cáo gốc từ 2023.3.DMS.Sales chưa chuyển đổi trước đó:
/// MauInHeThong, Thỏa thuận hủy PLHĐ (.pdf/.docx), Bảng kê vốn vay VietinBank (.xlsx/.pdf), và 14 mẫu .xls/.xlsx WinForm/Biz.
/// </summary>
[ApiController]
[Route("api/v1/export")]
[Authorize]
public class ApiTemplateExportController(ITemplateExportService svc) : ControllerBase
{
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string PdfMime = "application/pdf";
    private const string DocxMime = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    [HttpGet("templates/catalog")]
    public IActionResult GetCatalog()
        => Ok(svc.GetTemplateCatalog());

    [HttpGet("mau-in-he-thong.xlsx")]
    public async Task<IActionResult> ExportMauInHeThongXlsx()
    {
        var (bytes, name) = await svc.ExportMauInHeThongXlsxAsync();
        return File(bytes, XlsxMime, name);
    }

    [HttpGet("mau-in-he-thong.pdf")]
    public async Task<IActionResult> ExportMauInHeThongPdf()
    {
        var (bytes, name) = await svc.ExportMauInHeThongPdfAsync();
        return File(bytes, PdfMime, name);
    }

    [HttpGet("thoa-thuan-huy-plhd/candidates")]
    public async Task<IActionResult> GetCancelPlhdCandidates()
        => Ok(await svc.GetCancelPlhdCandidatesAsync());

    [HttpGet("thoa-thuan-huy-plhd/{id}.pdf")]
    public async Task<IActionResult> ExportCancelPlhdPdf(string id)
    {
        var (bytes, name) = await svc.ExportThoaThuanHuyPlhdPdfAsync(id);
        return File(bytes, PdfMime, name);
    }

    [HttpGet("thoa-thuan-huy-plhd/{id}.docx")]
    public async Task<IActionResult> ExportCancelPlhdDocx(string id)
    {
        var (bytes, name) = await svc.ExportThoaThuanHuyPlhdDocxAsync(id);
        return File(bytes, DocxMime, name);
    }

    [HttpGet("bang-ke-von-vay-vietinbank.xlsx")]
    public async Task<IActionResult> ExportVietinBankXlsx([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportVietinBankXlsxAsync(dealerCode);
        return File(bytes, XlsxMime, name);
    }

    [HttpGet("bang-ke-von-vay-vietinbank.pdf")]
    public async Task<IActionResult> ExportVietinBankPdf([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportVietinBankPdfAsync(dealerCode);
        return File(bytes, PdfMime, name);
    }

    [HttpGet("bao-cao-pivot-hd-ban-le.xlsx")]
    public async Task<IActionResult> ExportPivotRetailXlsx([FromQuery] string? dealerCode = null)
        => await ServeLegacy("bao-cao-pivot-hd-ban-le", "xlsx", dealerCode);

    [HttpGet("bao-cao-pivot-hd-ban-le.pdf")]
    public async Task<IActionResult> ExportPivotRetailPdf([FromQuery] string? dealerCode = null)
        => await ServeLegacy("bao-cao-pivot-hd-ban-le", "pdf", dealerCode);

    [HttpGet("rpt-hr-salesman-of-month.xlsx")]
    public async Task<IActionResult> ExportHrSalesManMonthXlsx([FromQuery] string? dealerCode = null)
        => await ServeLegacy("rpt-hr-salesman-of-month", "xlsx", dealerCode);

    [HttpGet("rpt-hr-salesman-of-month.pdf")]
    public async Task<IActionResult> ExportHrSalesManMonthPdf([FromQuery] string? dealerCode = null)
        => await ServeLegacy("rpt-hr-salesman-of-month", "pdf", dealerCode);

    [HttpGet("thong-tin-kh-giao-xe.xlsx")]
    public async Task<IActionResult> ExportShareDeliveryXlsx([FromQuery] string? dealerCode = null)
        => await ServeLegacy("thong-tin-kh-giao-xe", "xlsx", dealerCode);

    [HttpGet("thong-tin-kh-giao-xe.pdf")]
    public async Task<IActionResult> ExportShareDeliveryPdf([FromQuery] string? dealerCode = null)
        => await ServeLegacy("thong-tin-kh-giao-xe", "pdf", dealerCode);

    [HttpGet("legacy/{slug}.{format}")]
    public async Task<IActionResult> ExportLegacyBySlug(string slug, string format, [FromQuery] string? dealerCode = null)
        => await ServeLegacy(slug, format, dealerCode);

    private async Task<IActionResult> ServeLegacy(string slug, string format, string? dealerCode)
    {
        var fmt = format.ToLowerInvariant();
        if (fmt is not ("xlsx" or "pdf" or "docx"))
            return BadRequest(new { error = "Định dạng xuất hỗ trợ: xlsx, pdf, docx." });
        var (bytes, name) = await svc.ExportLegacyReportAsync(slug, fmt, dealerCode);
        var mime = fmt switch
        {
            "pdf" => PdfMime,
            "docx" => DocxMime,
            _ => XlsxMime
        };
        return File(bytes, mime, name);
    }
}
