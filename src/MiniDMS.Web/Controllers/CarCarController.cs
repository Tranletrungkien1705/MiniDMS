using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// Quản lý xe (CarID) — port 1:1 CarCarController.cs — Car_Car (2023.3.DMS.Sales, 53 actions).
/// Bao gồm màn hình MVC (Index/Create/Edit/Details + 9 thao tác mutation) và nhóm POST Search mirror nguồn.
/// </summary>
[Authorize]
public class CarCarController(ICarCarService carCarService, ICarVinService carVinService) : Controller
{
    private string CurrentUser => User.Identity?.Name ?? "system";

    [HttpGet]
    public async Task<IActionResult> Index([FromQuery] CarCarSearchFilter filter)
    {
        var result = await carCarService.SearchAsync(filter);
        ViewBag.Filter = filter;
        return View(result);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new CarCar
        {
            FlagActive = CarVinConst.Flag.Active,
            FlagAllowChangeVIN = CarVinConst.Flag.Active,
            FlagisHTC = CarVinConst.FlagIsHtc.HTC,
            PaymentStatus = CarCarConst.Stage.Pending,
            DeliveryStatus = CarCarConst.Stage.Null,
            CarCancelType = CarCarConst.CancelType.NONE,
            AssemblyStatus = CarCarConst.AssemblyStatus.CKD,
            OrderMonth = DateTime.Today.ToString("yyyy-MM"),
            CreatedDate = DateTime.Now
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CarCar model)
    {
        try
        {
            var created = await carCarService.CreateAsync(model, CurrentUser);
            TempData["Success"] = $"Đã tạo mã xe {created.CarId}.";
            return RedirectToAction(nameof(Details), new { id = created.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var row = await carCarService.GetByIdAsync(id);
        if (row == null) return NotFound();
        return View(row.Car);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CarCar model)
    {
        try
        {
            var updated = await carCarService.UpdateFullAsync(id, model, CurrentUser);
            TempData["Success"] = $"Đã cập nhật mã xe {updated.CarId}.";
            return RedirectToAction(nameof(Details), new { id = updated.Id });
        }
        catch (CarDomainException ex)
        {
            ModelState.AddModelError("", $"[{ex.ErrorCode}] {ex.Message}");
            model.Id = id;
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var row = await carCarService.GetByIdAsync(id);
        if (row == null) return NotFound();
        var availVins = await carVinService.SearchAsync(new CarVinSearchFilter
        {
            FlagAvailableForMap = CarVinConst.Flag.Active,
            ModelCode = row.Car.ModelCode,
            PageSize = 50
        });
        ViewBag.AvailableVins = availVins.Items;
        return View(row);
    }

    // ── 9 Mutation nghiệp vụ từ màn Details (port 1:1 CarCarController.cs → Biz LIVE) ──

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> MapVin(int id, string carId, string vin)
    {
        try
        {
            await carCarService.MapVinAsync([new MapVinPairReq(carId, vin)], CurrentUser);
            TempData["Success"] = $"Đã ghép VIN {vin} vào xe {carId}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UnmapVin(int id, string carId)
    {
        try
        {
            await carCarService.UnmapVinAsync([carId], CurrentUser);
            TempData["Success"] = $"Đã hủy ghép VIN cho xe {carId}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DisableMapVin(int id, string carId)
    {
        try
        {
            await carCarService.DisableMapVinAsync(carId, CurrentUser);
            TempData["Success"] = $"Đã khóa ghép/đổi VIN (FlagAllowChangeVIN='0') cho xe {carId}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string carId, string? cptcStatus, string? ttcStatus, string? typeStatus)
    {
        try
        {
            await carCarService.UpdateStatusAsync([new UpdateStatusItemReq(carId, cptcStatus, ttcStatus, typeStatus)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật trạng thái CPTC/TTC cho xe {carId}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateColor(int id, string carId, string colorCodeNew)
    {
        try
        {
            await carCarService.UpdateColorAsync([new UpdateColorItemReq(carId, colorCodeNew)], CurrentUser);
            TempData["Success"] = $"Đã đổi màu xe {carId} sang {colorCodeNew}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateSpecMulti(int id, string carId, string specCodeNew)
    {
        try
        {
            await carCarService.UpdateSpecMultiAsync([new UpdateSpecItemReq(carId, specCodeNew)], CurrentUser);
            TempData["Success"] = $"Đã cập nhật SpecCode xe {carId} sang {specCodeNew}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ReactiveCar(int id, string carId)
    {
        try
        {
            await carCarService.ReactiveCarAsync(carId, CurrentUser);
            TempData["Success"] = $"Đã kích hoạt lại xe đã hủy {carId}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelCar(int id, string carId, string carCancelType, string? carCancelRemark)
    {
        try
        {
            await carCarService.CancelCarAsync(new CancelCarReq(carId, carCancelType, carCancelRemark), CurrentUser);
            TempData["Success"] = $"Đã hủy mã xe {carId} ({carCancelType}).";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdatePriceRanking(int id, string carId, decimal? unitPriceActualNew, int? mapVinRankingNew, string? checkTestCar)
    {
        try
        {
            await carCarService.UpdatePriceAndRankingAsync(new UpdatePriceRankingReq(carId, unitPriceActualNew, mapVinRankingNew, checkTestCar), CurrentUser);
            TempData["Success"] = $"Đã cập nhật giá/ưu tiên MapVIN cho xe {carId}.";
        }
        catch (CarDomainException ex)
        {
            TempData["Error"] = $"[{ex.ErrorCode}] {ex.Message}";
        }
        return RedirectToAction(nameof(Details), new { id });
    }

    // ── Nhóm endpoint POST-only mirror quy ước ClientGate CarCarController.cs ──

    [HttpPost]
    public async Task<IActionResult> SearchHQ([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchDL([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchForMng([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForLXX([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> GetWHForLXXHQByCarId([FromForm] string carId)
    {
        var row = await carCarService.GetByCarIdAsync(carId);
        return row == null ? NotFound(new { errorCode = "ErridNDMSSales.Car_Car_NotFound", error = "Không tìm thấy mã xe." }) : Json(row);
    }

    [HttpPost]
    public async Task<IActionResult> SearchWHHQForCarCancel([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForMapVinHQ([FromForm] CarCarSearchFilter filter)
    {
        filter.FlagMappedVIN = CarVinConst.Flag.Inactive;
        filter.CancelStatus = CarVinConst.Flag.Active;
        filter.FlagAllowChangeVIN = CarVinConst.Flag.Active;
        return Json(await carCarService.SearchAsync(filter));
    }

    [HttpPost]
    public async Task<IActionResult> SearchWHForUnMapVinHQ([FromForm] CarCarSearchFilter filter)
    {
        filter.FlagMappedVIN = CarVinConst.Flag.Active;
        filter.CancelStatus = CarVinConst.Flag.Active;
        return Json(await carCarService.SearchAsync(filter));
    }

    [HttpPost]
    public async Task<IActionResult> SearchForContract([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForCarDocReqHQ([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForCarDocReqDL([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHHQForUpdPrice([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForUpdColorHQ([FromForm] CarCarSearchFilter filter)
        => Json(await carCarService.SearchAsync(filter));

    [HttpPost]
    public async Task<IActionResult> SearchWHForTestCar([FromForm] CarCarSearchFilter filter)
    {
        filter.FlagTestCar = CarVinConst.Flag.Active;
        return Json(await carCarService.SearchAsync(filter));
    }
}
