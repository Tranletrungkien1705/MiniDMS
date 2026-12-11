using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Canonical Official Print / Excel / Legal Document Template Endpoints (/api/v1/templates/*):
/// - MauInHeThong.xlsx (.xlsx + .pdf)
/// - Bang ke su dung von vay VietinBank (.xlsx + .pdf)
/// - Thoa thuan huy bo Phu luc Hop dong (/pdf + /docx)
/// - Bao_cao_Pivot_HD_Ban_le.xlsx (.xlsx + .pdf)
/// - Rpt_HR_SalesMan_Of_Month.xlsx (.xlsx + .pdf)
/// - Thong_tin_KH_giao_xe.xlsx (.xlsx + .pdf)
/// </summary>
[ApiController]
[Route("api/v1/templates")]
[Authorize]
public class ApiTemplatesController(ITemplateExportService svc) : ControllerBase
{
    private const string XlsxMime = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    private const string PdfMime = "application/pdf";
    private const string DocxMime = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

    [HttpGet("catalog")]
    public IActionResult GetCatalog()
        => Ok(svc.GetTemplateCatalog());

    [HttpGet("mau-in-he-thong.xlsx")]
    public async Task<IActionResult> GetMauInHeThongXlsx()
    {
        var (bytes, name) = await svc.ExportMauInHeThongXlsxAsync();
        return File(bytes, XlsxMime, name);
    }

    [HttpGet("mau-in-he-thong.pdf")]
    public async Task<IActionResult> GetMauInHeThongPdf()
    {
        var (bytes, name) = await svc.ExportMauInHeThongPdfAsync();
        return File(bytes, PdfMime, name);
    }

    [HttpGet("bang-ke-von-vay-vietinbank.xlsx")]
    public async Task<IActionResult> GetVietinBankXlsx([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportVietinBankXlsxAsync(dealerCode);
        return File(bytes, XlsxMime, name);
    }

    [HttpGet("bang-ke-von-vay-vietinbank.pdf")]
    public async Task<IActionResult> GetVietinBankPdf([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportVietinBankPdfAsync(dealerCode);
        return File(bytes, PdfMime, name);
    }

    [HttpGet("thoa-thuan-huy-plhd/pdf")]
    public async Task<IActionResult> GetThoaThuanHuyPlhdPdf([FromQuery] string? id = null)
    {
        var (bytes, name) = await svc.ExportThoaThuanHuyPlhdPdfAsync(string.IsNullOrWhiteSpace(id) ? "sample" : id);
        return File(bytes, PdfMime, name);
    }

    [HttpGet("thoa-thuan-huy-plhd/docx")]
    public async Task<IActionResult> GetThoaThuanHuyPlhdDocx([FromQuery] string? id = null)
    {
        var (bytes, name) = await svc.ExportThoaThuanHuyPlhdDocxAsync(string.IsNullOrWhiteSpace(id) ? "sample" : id);
        return File(bytes, DocxMime, name);
    }

    [HttpGet("pivot-hd-ban-le.xlsx")]
    public async Task<IActionResult> GetPivotHdBanLeXlsx([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportLegacyReportAsync("bao-cao-pivot-hd-ban-le", "xlsx", dealerCode);
        return File(bytes, XlsxMime, name);
    }

    [HttpGet("pivot-hd-ban-le.pdf")]
    public async Task<IActionResult> GetPivotHdBanLePdf([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportLegacyReportAsync("bao-cao-pivot-hd-ban-le", "pdf", dealerCode);
        return File(bytes, PdfMime, name);
    }

    [HttpGet("hr-salesman-of-month.xlsx")]
    public async Task<IActionResult> GetHrSalesmanOfMonthXlsx([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportLegacyReportAsync("rpt-hr-salesman-of-month", "xlsx", dealerCode);
        return File(bytes, XlsxMime, name);
    }

    [HttpGet("hr-salesman-of-month.pdf")]
    public async Task<IActionResult> GetHrSalesmanOfMonthPdf([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportLegacyReportAsync("rpt-hr-salesman-of-month", "pdf", dealerCode);
        return File(bytes, PdfMime, name);
    }

    [HttpGet("thong-tin-kh-giao-xe.xlsx")]
    public async Task<IActionResult> GetThongTinKhGiaoXeXlsx([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportLegacyReportAsync("thong-tin-kh-giao-xe", "xlsx", dealerCode);
        return File(bytes, XlsxMime, name);
    }

    [HttpGet("thong-tin-kh-giao-xe.pdf")]
    public async Task<IActionResult> GetThongTinKhGiaoXePdf([FromQuery] string? dealerCode = null)
    {
        var (bytes, name) = await svc.ExportLegacyReportAsync("thong-tin-kh-giao-xe", "pdf", dealerCode);
        return File(bytes, PdfMime, name);
    }
}
