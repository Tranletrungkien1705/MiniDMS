using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Models.Entities;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// REST JSON API cho cụm Car_VIN & Car_Car (port 1:1 CarVINController.cs — Car_VIN & CarCarController.cs — Car_Car).
/// Chống lỗi câm §12: cả POST/PUT lưu đủ 100% cột lẫn GET trả đủ 100% cột nghiệp vụ.
/// Mọi lỗi nghiệp vụ trả đúng HTTP status (400/404/409) kèm mã lỗi nguồn ErridNDMSSales.*.
/// </summary>
[ApiController]
[Route("api/v1")]
[Authorize]
[Produces("application/json")]
public class ApiCarController(ICarVinService carVinService, ICarCarService carCarService) : ControllerBase
{
    private string CurrentUser => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

    // ═══════════════════════════════════════════════════════════════════════
    // Car_VIN — port 1:1 CarVINController.cs — Car_VIN
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-vins")]
    public async Task<IActionResult> SearchCarVins([FromQuery] CarVinSearchFilter filter)
        => Ok(await carVinService.SearchAsync(filter));

    [HttpGet("car-vins/{vin}")]
    public async Task<IActionResult> GetCarVin(string vin)
    {
        var entity = await carVinService.GetByVinAsync(vin);
        if (entity == null)
            return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_CarVINNotFound", error = $"Không tìm thấy số VIN '{vin}'." });
        return Ok(entity);
    }

    [HttpPost("car-vins")]
    public async Task<IActionResult> CreateCarVin([FromBody] CarVin model)
        => await ExecAsync(async () =>
        {
            var created = await carVinService.CreateAsync(model, CurrentUser);
            return CreatedAtAction(nameof(GetCarVin), new { vin = created.VIN }, created);
        });

    [HttpPut("car-vins/{vin}")]
    public async Task<IActionResult> UpdateCarVin(string vin, [FromBody] CarVinPatchReq model)
        => await ExecAsync(async () => Ok(await carVinService.PatchByVinAsync(vin, model, CurrentUser)));

    [HttpPost("car-vins/update-actual-spec")]
    public async Task<IActionResult> UpdateActualSpec([FromBody] CarVinUpdateActualSpecReq req)
        => await ExecAsync(async () => Ok(await carVinService.UpdateActualSpecAsync(req, CurrentUser)));

    [HttpPost("car-vins/update-type-cb")]
    public async Task<IActionResult> UpdateTypeCB([FromBody] CarVinUpdateTypeCBReq req)
        => await ExecAsync(async () => Ok(await carVinService.UpdateTypeCBAsync(req, CurrentUser)));

    [HttpPost("car-vins/update-xnk-price")]
    public async Task<IActionResult> UpdateXnkPrice([FromBody] List<CarVinUpdateXnkPriceItem> items)
        => await ExecAsync(async () => Ok(new { updated = await carVinService.UpdateXnkUnitPriceAsync(items, CurrentUser) }));

    [HttpPost("car-vins/update-doc-delivery-req-date")]
    public async Task<IActionResult> UpdateDocDeliveryReqDate([FromBody] List<CarVinUpdateDocReqDateItem> items)
        => await ExecAsync(async () => Ok(new { updated = await carVinService.UpdateDocDeliveryReqDateAsync(items, CurrentUser) }));

    [HttpPost("car-vins/update-xnk-info")]
    public async Task<IActionResult> UpdateXnkInfo([FromBody] List<CarVinUpdateXnkInfoItem> items)
        => await ExecAsync(async () => Ok(new { updated = await carVinService.UpdateXnkInfoAsync(items, CurrentUser) }));

    [HttpPost("car-vins/search-xnk")]
    public async Task<IActionResult> SearchCarVinsXnk([FromBody] CarVinSearchFilter? filter)
        => Ok(await carVinService.SearchAsync(filter ?? new CarVinSearchFilter()));

    [HttpPost("car-vins/search-avail-map-vin")]
    public async Task<IActionResult> SearchAvailVinForMap([FromBody] CarVinSearchFilter? filter)
    {
        var f = filter ?? new CarVinSearchFilter();
        f.FlagAvailableForMap = CarVinConst.Flag.Active;
        return Ok(await carVinService.SearchAsync(f));
    }

    [HttpGet("car-vins/search-wh/{contextMode}")]
    public async Task<IActionResult> SearchCarVinsWhContext(string contextMode, [FromQuery] CarVinSearchFilter filter)
        => Ok(await carVinService.SearchWHForContextAsync(contextMode, filter));

    [HttpPost("car-vins/batch-actual-spec")]
    public async Task<IActionResult> BatchUpdateActualSpec([FromBody] List<CarVinUpdateActualSpecReq> items)
        => await ExecAsync(async () => Ok(new { updated = await carVinService.BatchUpdateActualSpecAsync(items, CurrentUser) }));

    [HttpPost("car-vins/batch-type-cb")]
    public async Task<IActionResult> BatchUpdateTypeCB([FromBody] List<CarVinUpdateTypeCBReq> items)
        => await ExecAsync(async () => Ok(new { updated = await carVinService.BatchUpdateTypeCBAsync(items, CurrentUser) }));

    [HttpPost("car-vins/move-storage")]
    public async Task<IActionResult> MoveCarVinStorage([FromBody] List<CarVinStorageMoveItem> items)
        => await ExecAsync(async () => Ok(new { moved = await carVinService.MoveStorageAsync(items, CurrentUser) }));

    [HttpGet("car-vins/export.xlsx")]
    public async Task<IActionResult> ExportCarVinsXlsx([FromQuery] CarVinSearchFilter filter)
        => File(await carVinService.ExportExcelAsync(filter),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"Car_VIN_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    // ═══════════════════════════════════════════════════════════════════════
    // Car_Car — port 1:1 CarCarController.cs — Car_Car
    // ═══════════════════════════════════════════════════════════════════════

    [HttpGet("car-cars")]
    public async Task<IActionResult> SearchCarCars([FromQuery] CarCarSearchFilter filter)
        => Ok(await carCarService.SearchAsync(filter));

    [HttpGet("car-cars/{carId}")]
    public async Task<IActionResult> GetCarCar(string carId)
    {
        var row = await carCarService.GetByCarIdAsync(carId);
        if (row == null)
            return NotFound(new { errorCode = "ErridNDMSSales.CommonAppData_CarCarIdNotFound", error = $"Không tìm thấy mã xe '{carId}'." });
        return Ok(row);
    }

    [HttpPost("car-cars")]
    public async Task<IActionResult> CreateCarCar([FromBody] CarCar model)
        => await ExecAsync(async () =>
        {
            var created = await carCarService.CreateAsync(model, CurrentUser);
            return CreatedAtAction(nameof(GetCarCar), new { carId = created.CarId }, created);
        });

    [HttpPut("car-cars/{carId}")]
    public async Task<IActionResult> UpdateCarCar(string carId, [FromBody] CarCarPatchReq model)
        => await ExecAsync(async () => Ok(await carCarService.PatchByCarIdAsync(carId, model, CurrentUser)));

    [HttpPost("car-cars/map-vin")]
    public async Task<IActionResult> MapVin([FromBody] List<MapVinPairReq> pairs)
        => await ExecAsync(async () => Ok(new { mapped = await carCarService.MapVinAsync(pairs, CurrentUser) }));

    [HttpPost("car-cars/unmap-vin")]
    public async Task<IActionResult> UnmapVin([FromBody] List<string> carIds)
        => await ExecAsync(async () => Ok(new { unmapped = await carCarService.UnmapVinAsync(carIds, CurrentUser) }));

    [HttpPost("car-cars/disable-map-vin")]
    public async Task<IActionResult> DisableMapVin([FromBody] CarIdOnlyReq req)
        => await ExecAsync(async () => Ok(await carCarService.DisableMapVinAsync(req.CarId, CurrentUser)));

    [HttpPost("car-cars/update-status")]
    public async Task<IActionResult> UpdateStatus([FromBody] List<UpdateStatusItemReq> items)
        => await ExecAsync(async () => Ok(new { updated = await carCarService.UpdateStatusAsync(items, CurrentUser) }));

    [HttpPost("car-cars/update-color")]
    public async Task<IActionResult> UpdateColor([FromBody] List<UpdateColorItemReq> items)
        => await ExecAsync(async () => Ok(new { updated = await carCarService.UpdateColorAsync(items, CurrentUser) }));

    [HttpPost("car-cars/update-spec-multi")]
    public async Task<IActionResult> UpdateSpecMulti([FromBody] List<UpdateSpecItemReq> items)
        => await ExecAsync(async () => Ok(new { updated = await carCarService.UpdateSpecMultiAsync(items, CurrentUser) }));

    [HttpPost("car-cars/reactive")]
    public async Task<IActionResult> ReactiveCar([FromBody] CarIdOnlyReq req)
        => await ExecAsync(async () => Ok(await carCarService.ReactiveCarAsync(req.CarId, CurrentUser)));

    [Authorize(Policy = "HqApprove")]
    [HttpPost("car-cars/cancel")]
    public async Task<IActionResult> CancelCar([FromBody] CancelCarReq req)
        => await ExecAsync(async () => Ok(await carCarService.CancelCarAsync(req, CurrentUser)));

    [HttpPost("car-cars/update-price-ranking")]
    public async Task<IActionResult> UpdatePriceRanking([FromBody] UpdatePriceRankingReq req)
        => await ExecAsync(async () => Ok(await carCarService.UpdatePriceAndRankingAsync(req, CurrentUser)));

    [HttpPost("car-cars/search-hq")]
    public async Task<IActionResult> SearchCarCarsHQ([FromBody] CarCarSearchFilter? filter)
        => Ok(await carCarService.SearchAsync(filter ?? new CarCarSearchFilter()));

    [HttpPost("car-cars/search-dl")]
    public async Task<IActionResult> SearchCarCarsDL([FromBody] CarCarSearchFilter? filter)
        => Ok(await carCarService.SearchAsync(filter ?? new CarCarSearchFilter()));

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> action)
    {
        try
        {
            return await action();
        }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}

public record CarIdOnlyReq(string CarId);
