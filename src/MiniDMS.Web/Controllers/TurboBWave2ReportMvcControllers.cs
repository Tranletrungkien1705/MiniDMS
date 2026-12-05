using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

// ═══════════════════════════════════════════════════════════════════════════
// MVC Controllers cho 15 Báo cáo Rpt* tiếp theo — MiniDMS Turbo-B Wave 2
// Port 1:1 từ 2023.3.DMS.Sales (Views/Rpt*/Index.cshtml + ExportCsv)
// ═══════════════════════════════════════════════════════════════════════════

public abstract class TurboBWave2ReportControllerBase : Controller
{
    protected async Task<IActionResult> RunViewAsync<T>(Func<Task<PagedResult<T>>> fn, object filter, int pageSize = 50)
    {
        ViewBag.Filter = filter;
        try
        {
            return View(await fn());
        }
        catch (CarDomainException ex)
        {
            ViewBag.Error = $"[{ex.ErrorCode}] {ex.Message}";
            return View(new PagedResult<T>([], 0, 0, pageSize));
        }
    }

    protected async Task<IActionResult> RunCsvAsync(Func<Task<byte[]>> fn, string filePrefix)
    {
        try
        {
            var bytes = await fn();
            return File(bytes, "text/csv; charset=utf-8", $"{filePrefix}_{DateTime.Now:yyyyMMdd_HHmm}.csv");
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

/// <summary>15. Báo cáo tuổi tồn hợp đồng bán lẻ — port 1:1 RptDlrContractInstockController.cs — Rpt_DlrContractInstock.</summary>
[Authorize]
public class RptDlrContractInstockController(IRptDlrContractInstockService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDlrContractInstockSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDlrContractInstockSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DlrContractInstock");
}

/// <summary>16. Báo cáo chi tiết KH vay ngân hàng bán lẻ — port 1:1 RptDLSDealDetailLoanEUBankMarketSum01Controller.cs — Rpt_DLSDealDetailLoanEUBankMarketSum_01.</summary>
[Authorize]
public class RptDLSDealDetailLoanEUBankMarketSum01Controller(IRptDLSDealDetailLoanEUBankMarketSum01Service service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDLSDealDetailLoanEUBankMarketSum01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDLSDealDetailLoanEUBankMarketSum01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DLSDealDetailLoanEUBankMarketSum_01");
}

/// <summary>17. Báo cáo tổng hợp thị phần NH vay KH — port 1:1 RptDLSDealLoanEUBankMarketSum01Controller.cs — Rpt_DLSDealLoanEUBankMarketSum_01.</summary>
[Authorize]
public class RptDLSDealLoanEUBankMarketSum01Controller(IRptDLSDealLoanEUBankMarketSum01Service service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDLSDealLoanEUBankMarketSum01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDLSDealLoanEUBankMarketSum01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DLSDealLoanEUBankMarketSum_01");
}

/// <summary>18. Báo cáo đơn hàng tổng đại lý DMS40 — port 1:1 RptDMS40OrdSalesOrderRootController.cs — Rpt_DMS40_Ord_SalesOrderRoot.</summary>
[Authorize]
public class RptDMS40OrdSalesOrderRootController(IRptDMS40OrdSalesOrderRootService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDMS40OrdSalesOrderRootSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDMS40OrdSalesOrderRootSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DMS40_Ord_SalesOrderRoot");
}

/// <summary>19. Báo cáo dự báo đặt hàng 5 tháng HTMV — port 1:1 RptDuBaoDatHang5THTMVController.cs — Rpt_DuBaoDatHang5THTMV.</summary>
[Authorize]
public class RptDuBaoDatHang5THTMVController(IRptDuBaoDatHang5THTMVService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDuBaoDatHang5THTMVSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDuBaoDatHang5THTMVSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DuBaoDatHang5THTMV");
}

/// <summary>20. Báo cáo dự kiến dòng tiền thanh toán BL — port 1:1 RptDuKienDongTienTTController.cs — Rpt_DuKienDongTienTT.</summary>
[Authorize]
public class RptDuKienDongTienTTController(IRptDuKienDongTienTTService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptDuKienDongTienTTSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptDuKienDongTienTTSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_DuKienDongTienTT");
}

/// <summary>21. Báo cáo kế hoạch dự kiến giao xe map VIN — port 1:1 RptEstimateDeliveryPlanController.cs — DMS40_Rpt_EstimateDeliveryPlan.</summary>
[Authorize]
public class RptEstimateDeliveryPlanController(IRptEstimateDeliveryPlanService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptEstimateDeliveryPlanSearchFilter filter)
    {
        filter.DateFrom ??= DateTime.Today.AddYears(-1);
        return RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);
    }

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptEstimateDeliveryPlanSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "DMS40_Rpt_EstimateDeliveryPlan");
}

/// <summary>22. Báo cáo gợi ý đặt hàng đại lý — port 1:1 RptGoiYDatHangController.cs — Rpt_GoiYDatHang.</summary>
[Authorize]
public class RptGoiYDatHangController(IRptGoiYDatHangService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptGoiYDatHangSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptGoiYDatHangSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_GoiYDatHang");
}

/// <summary>23. Báo cáo công nợ bảo lãnh — port 1:1 RptGuaranteeDebit01Controller.cs — RptGuarantee_Debit_01.</summary>
[Authorize]
public class RptGuaranteeDebit01Controller(IRptGuaranteeDebit01Service service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptGuaranteeDebit01SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptGuaranteeDebit01SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptGuarantee_Debit_01");
}

/// <summary>24. Báo cáo gửi HMC V2 (CKD/CBU) — port 1:1 RptHMCReportV2Controller.cs — RptHMCReport_V2.</summary>
[Authorize]
public class RptHMCReportV2Controller(IRptHMCReportV2Service service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptHMCReportV2SearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptHMCReportV2SearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptHMCReport_V2");
}

/// <summary>25. Báo cáo nhân sự bán hàng ĐL/Vùng — port 1:1 RptHRSalesManController.cs — Rpt_HRSalesMan.</summary>
[Authorize]
public class RptHRSalesManController(IRptHRSalesManService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptHRSalesManSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptHRSalesManSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_HRSalesMan");
}

/// <summary>26. Báo cáo tình trạng Map VIN — port 1:1 RptMapVINController.cs — Rpt_MapVIN.</summary>
[Authorize]
public class RptMapVINController(IRptMapVINService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptMapVINSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptMapVINSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_MapVIN");
}

/// <summary>27. Báo cáo tổng hợp Master 8 nhánh — port 1:1 RptMasterController.cs — RptMaster.</summary>
[Authorize]
public class RptMasterController(IRptMasterService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptMasterSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptMasterSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "RptMaster");
}

/// <summary>28. Báo cáo dữ liệu tổng hợp theo đại lý & tháng — port 1:1 RptMasterDataController.cs — Rpt_MasterData.</summary>
[Authorize]
public class RptMasterDataController(IRptMasterDataService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptMasterDataSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptMasterDataSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_MasterData");
}

/// <summary>29. Báo cáo khớp tồn kho ĐL & tồn HĐ bán lẻ — port 1:1 RptMatchInvDealerAndContractController.cs — Rpt_MatchInvDealerAndContract.</summary>
[Authorize]
public class RptMatchInvDealerAndContractController(IRptMatchInvDealerAndContractService service) : TurboBWave2ReportControllerBase
{
    [HttpGet]
    public Task<IActionResult> Index([FromQuery] RptMatchInvDealerAndContractSearchFilter filter)
        => RunViewAsync(() => service.SearchAsync(filter), filter, filter.PageSize);

    [HttpGet]
    public Task<IActionResult> ExportCsv([FromQuery] RptMatchInvDealerAndContractSearchFilter filter)
        => RunCsvAsync(() => service.ExportCsvAsync(filter), "Rpt_MatchInvDealerAndContract");
}
