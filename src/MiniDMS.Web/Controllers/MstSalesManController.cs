using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý Nhân viên bán hàng — port 1:1 MstSalesManController.cs — Mst_SalesMan (2023.3.DMS.Sales).
/// </summary>
[Authorize]
public class MstSalesManController(IMstSalesManService service) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] MstSalesManSearchFilter filter)
    {
        var result = await service.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var (smCode, smHyCode) = await service.GetSeqAsync("VS058");
        return View(new MstSalesManCreateReq
        {
            SMCode = smCode,
            SMHyundaiCode = smHyCode,
            DealerCode = "VS058",
            DealerName = "Hyundai Bình Dương (VS058)",
            DepartmentCode = "KD",
            SMType = MstSalesManConst.SalesManType.TVBH,
            SMStatus = MstSalesManConst.Status.ThuViec,
            SMStartDate = DateTime.Today,
            Certificates = [new MstSalesManCertificateInputItem { CertificateCode = "HTC-CERT-2026", CertificateName = "Chứng chỉ TVBH Chuẩn", EffStartCertificate = DateTime.Today }]
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MstSalesManCreateReq model)
    {
        model.Certificates = (model.Certificates ?? []).Where(c => !string.IsNullOrWhiteSpace(c.CertificateCode)).ToList();
        try
        {
            var created = await service.CreateDLAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo nhân viên {created.SMCode}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            if (model.Certificates.Count == 0) model.Certificates.Add(new MstSalesManCertificateInputItem());
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        ViewBag.SalesManId = e.Id;
        ViewBag.SMCode = e.SMCode;
        ViewBag.SMStatus = e.SMStatus;
        return View(new MstSalesManCreateReq
        {
            SMCode = e.SMCode,
            SMHyundaiCode = e.SMHyundaiCode,
            DealerCode = e.DealerCode,
            DealerName = e.DealerName,
            SMName = e.SMName,
            SMGender = e.SMGender,
            SMDateOfBirth = e.SMDateOfBirth,
            SMPhoneNo = e.SMPhoneNo,
            SMEmail = e.SMEmail,
            IdentityCardNo = e.IdentityCardNo,
            SMAddress = e.SMAddress,
            ProvinceCode = e.ProvinceCode,
            QualificationCode = e.QualificationCode,
            SMSpecialized = e.SMSpecialized,
            SMYearExperence = e.SMYearExperence,
            SMStartDate = e.SMStartDate,
            DepartmentCode = e.DepartmentCode,
            SMPosition = e.SMPosition,
            SMType = e.SMType,
            SMStatus = e.SMStatus,
            DealerSaleCode = e.DealerSaleCode,
            SMDesc = e.SMDesc,
            Certificates = e.Certificates.Select(c => new MstSalesManCertificateInputItem
            {
                SMCerNo = c.SMCerNo,
                CertificateCode = c.CertificateCode,
                CertificateName = c.CertificateName,
                EffStartCertificate = c.EffStartCertificate,
                EffEndCertificate = c.EffEndCertificate,
                Remark = c.Remark
            }).ToList()
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MstSalesManCreateReq model)
    {
        var existing = await service.GetByIdAsync(id);
        if (existing == null) return NotFound();
        model.Certificates = (model.Certificates ?? []).Where(c => !string.IsNullOrWhiteSpace(c.CertificateCode)).ToList();
        try
        {
            await service.UpdateDLAsync(existing.SMCode, new MstSalesManUpdateReq
            {
                DealerCode = model.DealerCode,
                DealerName = model.DealerName,
                SMName = model.SMName,
                SMGender = model.SMGender,
                SMDateOfBirth = model.SMDateOfBirth,
                SMPhoneNo = model.SMPhoneNo,
                SMEmail = model.SMEmail,
                IdentityCardNo = model.IdentityCardNo,
                SMAddress = model.SMAddress,
                ProvinceCode = model.ProvinceCode,
                QualificationCode = model.QualificationCode,
                SMSpecialized = model.SMSpecialized,
                SMYearExperence = model.SMYearExperence,
                SMStartDate = model.SMStartDate,
                DepartmentCode = model.DepartmentCode,
                SMPosition = model.SMPosition,
                SMType = model.SMType,
                DealerSaleCode = model.DealerSaleCode,
                SMDesc = model.SMDesc,
                Certificates = model.Certificates
            }, CurrentUser);
            TempData["Success"] = $"Đã cập nhật nhân viên {existing.SMCode}.";
            return RedirectToAction(nameof(Details), new { id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            ViewBag.SalesManId = id;
            ViewBag.SMCode = existing.SMCode;
            ViewBag.SMStatus = existing.SMStatus;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var e = await service.GetByIdAsync(id);
        if (e == null) return NotFound();
        return View(e);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string smCode, MstSalesManStatusReq req)
    {
        try
        {
            await service.UpdateStatusDLAsync(smCode, req, CurrentUser);
            TempData["Success"] = $"Đã cập nhật trạng thái nhân viên {smCode}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string smCode)
    {
        try
        {
            await service.DeleteAsync(smCode, CurrentUser);
            TempData["Success"] = $"Đã xóa nhân viên {smCode}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Export([FromQuery] MstSalesManSearchFilter filter)
        => File(await service.ExportExcelAsync(filter), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Mst_SalesMan_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
}
