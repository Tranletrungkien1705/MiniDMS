using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Biên bản giao nhận xe — port 1:1 StoDlvMinutesController.cs — Sto_DlvMinutes (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class StoDlvMinutesController(IStoDlvMinutesService service, IStoTranspReqService transpReqService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] StoDlvMinutesSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var seqNo = await service.GetSeqForStoDlvMinutesAsync();
        await LoadYcvtAsync();
        return View(new StoDlvMinutesCreateReq
        {
            DlvMnNo = seqNo,
            DealerCode = "VS058",
            FDealerCode = "HTCVN",
            TranspReqType = StoTranspReqConst.TranspReqType.CarTransport,
            TransporterCode = "TCTRANS",
            TransporterName = "Công ty CP Vận tải Thành Công",
            FStorageCode = "KHO-NB",
            TStorageCode = "OTHER",
            DlvStartDate = DateTime.Today
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StoDlvMinutesCreateReq model)
    {
        try
        {
            var created = await service.CreateHQAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo BBGN {created.DlvMnNo}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            await LoadYcvtAsync();
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        ViewBag.MinutesId = entity.Id;
        ViewBag.DlvMnNo = entity.DlvMnNo;
        ViewBag.FDlvMnStatus = entity.FDlvMnStatus;
        return View(new StoDlvMinutesCreateReq
        {
            DlvMnNo = entity.DlvMnNo,
            DealerCode = entity.DealerCode,
            FDealerCode = entity.FDealerCode,
            VIN = entity.VIN,
            TranspReqType = entity.TranspReqType,
            RefOrdNo = entity.RefOrdNo,
            TranspReqNo = entity.TranspReqNo,
            TransporterCode = entity.TransporterCode,
            TransporterName = entity.TransporterName,
            PlateNo = entity.PlateNo,
            DriverId = entity.DriverId,
            DriverName = entity.DriverName,
            DlvStartDate = entity.DlvStartDate,
            FStorageCode = entity.FStorageCode,
            TStorageCode = entity.TStorageCode,
            FProvinceCode = entity.FProvinceCode,
            FDistrictCode = entity.FDistrictCode,
            TProvinceCode = entity.TProvinceCode,
            TDistrictCode = entity.TDistrictCode,
            FAddress = entity.FAddress,
            TAddress = entity.TAddress,
            FStatus_OS_Chassis = entity.FStatus_OS_Chassis,
            FStatus_OS_Paint = entity.FStatus_OS_Paint,
            FStatus_OS_Glass = entity.FStatus_OS_Glass,
            FStatus_IS_KeyAndRemote = entity.FStatus_IS_KeyAndRemote,
            FStatus_SP_SpareWheel = entity.FStatus_SP_SpareWheel,
            FStatus_IA_Km = entity.FStatus_IA_Km,
            FStatus_DA_UserManual = entity.FStatus_DA_UserManual,
            FStatus_DA_GuarantyBooklet = entity.FStatus_DA_GuarantyBooklet,
            FGPSDvStatus = entity.FGPSDvStatus,
            FRemark = entity.FRemark,
            FStatus_IA_Remark = entity.FStatus_IA_Remark
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StoDlvMinutesCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        try
        {
            var upd = new StoDlvMinutesUpdateReq
            {
                PlateNo = model.PlateNo,
                DriverId = model.DriverId,
                DriverName = model.DriverName,
                DlvStartDate = model.DlvStartDate,
                FAddress = model.FAddress,
                TAddress = model.TAddress,
                FRemark = model.FRemark,
                FStatus_IA_Km = model.FStatus_IA_Km,
                FStatus_IA_Remark = model.FStatus_IA_Remark,
                FGPSDvStatus = model.FGPSDvStatus,
                FStatus_OS_Chassis = model.FStatus_OS_Chassis,
                FStatus_OS_Paint = model.FStatus_OS_Paint,
                FStatus_OS_Glass = model.FStatus_OS_Glass,
                FStatus_IS_KeyAndRemote = model.FStatus_IS_KeyAndRemote,
                FStatus_SP_SpareWheel = model.FStatus_SP_SpareWheel,
                FStatus_DA_UserManual = model.FStatus_DA_UserManual,
                FStatus_DA_GuarantyBooklet = model.FStatus_DA_GuarantyBooklet
            };
            var updated = existing.FDlvMnStatus == StoDlvMinutesConst.Status.Approved
                ? await service.UpdateAfterApproveHQAsync(existing.DlvMnNo, upd, CurrentUser)
                : await service.UpdateHQAsync(existing.DlvMnNo, upd, CurrentUser);
            TempData["Success"] = $"Đã cập nhật BBGN {updated.DlvMnNo}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.MinutesId = existing.Id;
            ViewBag.DlvMnNo = existing.DlvMnNo;
            ViewBag.FDlvMnStatus = existing.FDlvMnStatus;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var entity = await service.GetByIdAsync(id);
        if (entity == null) return NotFound();
        return View(entity);
    }

    [HttpGet]
    public async Task<IActionResult> ExportHQ([FromQuery] StoDlvMinutesSearchFilter filter)
        => File(await service.ExportExcelAsync(filter, isHq: true), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Sto_DlvMinutes_HQ_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveHQ(int id, string dlvMnNo)
    {
        try
        {
            await service.ApproveHQAsync(dlvMnNo, CurrentUser);
            TempData["Success"] = $"Đã duyệt BBGN nơi giao {dlvMnNo} (P → A).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectHQ(int id, string dlvMnNo)
    {
        try
        {
            await service.RejectHQAsync(dlvMnNo, CurrentUser);
            TempData["Success"] = $"Đã hủy duyệt BBGN {dlvMnNo} (→ R).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateFeeHQ(int id, string dlvMnNo, decimal? tfValReal, decimal? tpValReal, string? tfRemark, string flagFeeOrPer = "FEE")
    {
        try
        {
            await service.UpdateFeeOrFineHQAsync(dlvMnNo, new StoDlvMinutesFeeReq(tfValReal, tpValReal, tfRemark, flagFeeOrPer), CurrentUser);
            TempData["Success"] = $"Đã cập nhật {(flagFeeOrPer == "PER" ? "tiền phạt" : "cước phí")} cho BBGN {dlvMnNo}.";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmDL(int id, string dlvMnNo, StoDlvMinutesConfirmReq req)
    {
        try
        {
            await service.ConfirmDLAsync(dlvMnNo, req, CurrentUser);
            TempData["Success"] = $"Đại lý đã xác nhận nhận xe trên BBGN {dlvMnNo} (TDlvMnStatus = A).";
        }
        catch (CarDomainException ex) { TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}"; }
        return RedirectToAction(nameof(Details), new { id });
    }

    private async Task LoadYcvtAsync()
    {
        var ycvts = await transpReqService.SearchAsync(new StoTranspReqSearchFilter { PageIndex = 0, PageSize = 100 });
        ViewBag.ApprovedYcvtDetails = ycvts.Items
            .Where(y => y.TranspReqStatus == "A")
            .SelectMany(y => y.Details)
            .ToList();
    }
}
