using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// API BI Quản trị Điều hành (Hạn mức Tín dụng Đại lý × Bảo lãnh Ngân hàng &amp; Phễu luồng Nghiệp vụ E2E).
/// </summary>
[ApiController]
[Route("api/v1/bi")]
[Authorize]
[Produces("application/json")]
public class ApiBiAnalyticsController(IBiAnalyticsService bi) : ControllerBase
{
    [HttpGet("credit-guarantee-utilization")]
    public async Task<IActionResult> GetCreditGuaranteeUtilization([FromQuery] string? dealerCode, [FromQuery] string? bankCode)
        => Ok(await bi.GetCreditGuaranteeUtilizationAsync(dealerCode, bankCode));

    [HttpGet("workflow-funnel")]
    public async Task<IActionResult> GetWorkflowFunnel()
        => Ok(await bi.GetWorkflowFunnelAsync());

    [HttpGet("credit-guarantee-utilization/export.xlsx")]
    public async Task<IActionResult> ExportCreditUtilizationXlsx([FromQuery] string? dealerCode, [FromQuery] string? bankCode)
        => File(
            await bi.ExportCreditUtilizationXlsxAsync(dealerCode, bankCode),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"MiniDMS_BI_HanMucBaoLanh_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet("credit-guarantee-utilization/export.pdf")]
    public async Task<IActionResult> ExportCreditUtilizationPdf([FromQuery] string? dealerCode, [FromQuery] string? bankCode)
        => File(
            await bi.ExportCreditUtilizationPdfAsync(dealerCode, bankCode),
            "application/pdf",
            $"MiniDMS_BI_HanMucBaoLanh_{DateTime.Now:yyyyMMdd_HHmm}.pdf");
}
