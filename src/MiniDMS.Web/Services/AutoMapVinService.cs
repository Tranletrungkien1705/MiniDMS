using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Auto_MapVIN — port 1:1 AutoMapVINController.MapVINDetailSearch.</summary>
public class AutoMapVinSearchFilter
{
    public string? ATMVNo { get; set; }
    public string? ATMVType { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? DealerCode { get; set; }
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class AutoMapVinCreateReq
{
    public string? ATMVNo { get; set; }
    public string ATMVType { get; set; } = AutoMapVinConst.AtmvType.Normal;
    public List<string>? DealerCodes { get; set; }
    public List<string>? ModelCodes { get; set; }
}

public interface IAutoMapVinService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<AutoMapVin>> SearchAsync(AutoMapVinSearchFilter filter);
    Task<AutoMapVin?> GetByIdAsync(int id);
    Task<AutoMapVin?> GetByATMVNoAsync(string atmvNo);
    Task<AutoMapVin> RunStepAsync(string? atmvNo, string atmvType, string user, AutoMapVinCreateReq? req = null);
    Task<byte[]> ExportExcelAsync(AutoMapVinSearchFilter filter);
}

public class AutoMapVinService(AppDbContext db) : IAutoMapVinService
{
    static AutoMapVinService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}ATMV";
        var existing = await db.AutoMapVins.AsNoTracking()
            .Where(x => EF.Functions.Like(x.ATMVNo, $"{prefix}%"))
            .Select(x => x.ATMVNo).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<AutoMapVin>> SearchAsync(AutoMapVinSearchFilter f)
    {
        var q = db.AutoMapVins.AsNoTracking()
            .Include(x => x.DetailsCar)
            .Include(x => x.DetailsVin)
            .Include(x => x.HistoryCar)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.ATMVNo))
        {
            var k = f.ATMVNo.Trim();
            q = q.Where(x => x.ATMVNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.ATMVType))
        {
            var k = f.ATMVType.Trim();
            q = q.Where(x => x.ATMVType == k);
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var k = f.CarId.Trim();
            q = q.Where(x => x.DetailsCar.Any(d => d.CarId == k));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var k = f.VIN.Trim();
            q = q.Where(x => x.DetailsCar.Any(d => d.VIN == k) || x.DetailsVin.Any(v => v.VIN == k));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            q = q.Where(x => x.DetailsCar.Any(d => d.DealerCode == k));
        }
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime <= f.CreateDTimeTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<AutoMapVin>(items, total, idx, size);
    }

    public Task<AutoMapVin?> GetByIdAsync(int id)
        => db.AutoMapVins
            .Include(x => x.DetailsCar)
            .Include(x => x.DetailsVin)
            .Include(x => x.HistoryCar)
            .FirstOrDefaultAsync(x => x.Id == id);

    public Task<AutoMapVin?> GetByATMVNoAsync(string atmvNo)
    {
        var key = (atmvNo ?? "").Trim();
        return db.AutoMapVins
            .Include(x => x.DetailsCar)
            .Include(x => x.DetailsVin)
            .Include(x => x.HistoryCar)
            .FirstOrDefaultAsync(x => x.ATMVNo == key);
    }

    /// <summary>
    /// Thực thi 1 vòng tính Quota hoặc MapVIN tự động (port 1:1 19 actions của AutoMapVINController.cs + DMS40.0.20.MapVIN.cs).
    /// </summary>
    public async Task<AutoMapVin> RunStepAsync(string? atmvNo, string atmvType, string user, AutoMapVinCreateReq? req = null)
    {
        var code = string.IsNullOrWhiteSpace(atmvNo) ? await GetSeqAsync() : atmvNo.Trim().ToUpperInvariant();
        if (code.Length < 5)
            throw new CarDomainException("ErridNDMSSales.DMS40_Auto_MapVIN_SupplyDistributionSumX_InvalidATMVNo", $"Số đợt AutoMapVIN '{code}' không hợp lệ.");

        var type = (atmvType ?? AutoMapVinConst.AtmvType.Normal).Trim().ToUpperInvariant();
        if (!AutoMapVinConst.AtmvType.Labels.ContainsKey(type))
            throw new CarDomainException("ErridNDMSSales.DMS40_Auto_MapVIN_SupplyDistributionSumX_InvalidATMVNo", $"Loại AutoMapVIN '{type}' không hợp lệ.");

        var now = DateTime.UtcNow;
        var batch = await GetByATMVNoAsync(code);
        var isQuotaStep = type is AutoMapVinConst.AtmvType.SupplyDistributionSum
            or AutoMapVinConst.AtmvType.SupplyRemain1Sum
            or AutoMapVinConst.AtmvType.SupplyRemain2Sum;

        if (batch == null && type is AutoMapVinConst.AtmvType.SupplyRemain1Sum or AutoMapVinConst.AtmvType.SupplyRemain2Sum)
            throw new CarDomainException("ErridNDMSSales.DMS40_Auto_MapVIN_SupplyRemain1SumX_Demand1_InvalidSupplyDistributionSumNotFound", $"Chưa có dữ liệu Quota phân bổ chính cho '{code}'.");

        if (batch == null)
        {
            var maxSeq = await db.AutoMapVins.Select(x => (long?)x.MyIdxSeq).MaxAsync() ?? 0;
            batch = new AutoMapVin
            {
                MyIdxSeq = maxSeq + 1,
                ATMVNo = code,
                ATMVType = type,
                CreateDTime = now,
                CreateBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.AutoMapVins.Add(batch);
        }
        else
        {
            batch.ATMVType = type;
            batch.LogLUDateTime = now;
            batch.LogLUBy = user;
        }

        // Lấy danh sách VIN tự do (chưa gán cho CarCar đang hoạt động) và danh sách CarCar đủ điều kiện ghép VIN
        var mappedVins = await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN != null && c.VIN != "")
            .Select(c => c.VIN!)
            .ToListAsync();
        var mappedSet = new HashSet<string>(mappedVins, StringComparer.OrdinalIgnoreCase);

        var freeVins = await db.CarVins.AsNoTracking()
            .Where(v => v.StorageCodeCurrent != null && v.StorageCodeCurrent != "")
            .OrderBy(v => v.StoreDate).ThenBy(v => v.VIN)
            .ToListAsync();
        freeVins = freeVins.Where(v => !mappedSet.Contains(v.VIN)).ToList();

        var demandQuery = db.CarCars
            .Where(c => c.FlagActive == CarVinConst.Flag.Active
                     && c.FlagMapVIN == CarVinConst.Flag.Active
                     && c.FlagAllowChangeVIN == CarVinConst.Flag.Active
                     && (c.VIN == null || c.VIN == ""));

        if (type is AutoMapVinConst.AtmvType.SONG or AutoMapVinConst.AtmvType.SONGFirst)
            demandQuery = demandQuery.Where(c => c.SPCode == "NG");

        if (req?.DealerCodes is { Count: > 0 } dealers)
            demandQuery = demandQuery.Where(c => dealers.Contains(c.DealerCode));
        if (req?.ModelCodes is { Count: > 0 } models)
            demandQuery = demandQuery.Where(c => models.Contains(c.ModelCode));

        var demandCars = await demandQuery
            .OrderBy(c => c.MapVINRanking ?? int.MaxValue)
            .ThenBy(c => c.ApprovedDate ?? c.CreatedDate)
            .ThenBy(c => c.CarId)
            .ToListAsync();

        var roundId = (batch.HistoryCar.Select(h => (int?)h.RoundID).Max() ?? 0) + 1;
        long idx = batch.DetailsCar.Count;

        // Ghi nhận Cung (VIN) nếu chưa có trong batch
        foreach (var v in freeVins)
        {
            if (batch.DetailsVin.Any(dv => dv.VIN == v.VIN)) continue;
            batch.DetailsVin.Add(new AutoMapVinCarVin
            {
                MyIdxSeq = batch.DetailsVin.Count + 1,
                ATMVNo = code,
                VIN = v.VIN,
                SpecCode = v.SpecCode,
                ModelCode = v.ModelCode,
                ColorCode = v.ColorCode,
                ProductionMonth = v.ProductionMonth,
                StoreDate = v.StoreDate,
                StorageCodeCurrent = v.StorageCodeCurrent,
                ApprovedDate = now,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        if (!isQuotaStep)
        {
            // Phân bổ theo hạn ngạch đại lý (Mng_Quota): còn lại = QtyQuota (kèm biên độ) - số xe đã ghép VIN cùng đại lý/spec/tháng
            var quotaRemain = new Dictionary<string, decimal?>(StringComparer.OrdinalIgnoreCase);
            async Task<decimal?> GetQuotaRemainAsync(CarCar c)
            {
                var key = $"{c.DealerCode}|{c.SpecCode}|{c.OrderMonth}";
                if (quotaRemain.TryGetValue(key, out var cached)) return cached;
                var quota = await db.MngQuotas.AsNoTracking()
                    .FirstOrDefaultAsync(q => q.DealerCode == c.DealerCode && q.SpecCode == c.SpecCode && q.FlagActive == "1");
                decimal? remain = null;
                if (quota is { QtyQuota: > 0m })
                {
                    var mapped = await db.CarCars.AsNoTracking().CountAsync(x =>
                        x.DealerCode == c.DealerCode && x.SpecCode == c.SpecCode && x.OrderMonth == c.OrderMonth
                        && x.FlagActive == CarVinConst.Flag.Active && x.VIN != null && x.VIN != "");
                    remain = quota.QtyQuota - mapped;
                }
                quotaRemain[key] = remain;
                return remain;
            }

            foreach (var car in demandCars)
            {
                var carQuotaRemain = await GetQuotaRemainAsync(car);
                var overQuota = carQuotaRemain.HasValue && carQuotaRemain.Value <= 0m;

                var matchedVin = overQuota ? null : freeVins.FirstOrDefault(v =>
                    v.ModelCode == car.ModelCode &&
                    (v.SpecCode == car.SpecCode || v.ActualSpec == car.SpecCode) &&
                    (string.IsNullOrEmpty(car.ColorCode) || v.ColorCode == car.ColorCode));

                if (matchedVin != null && carQuotaRemain.HasValue)
                    quotaRemain[$"{car.DealerCode}|{car.SpecCode}|{car.OrderMonth}"] = carQuotaRemain.Value - 1m;

                if (matchedVin != null)
                {
                    freeVins.Remove(matchedVin);
                    car.VIN = matchedVin.VIN;
                    car.MapVINDate = now;
                    car.MapVINBy = user;
                    car.MapVINType = "AUTO";
                    car.MapVINStorage = matchedVin.StorageCodeCurrent;
                    car.ATMVNo = code;
                    car.ATMVType = type;
                    car.LogLUDateTime = now;
                    car.LogLUBy = user;
                }

                idx++;
                var demandType = car.SPCode == "NG" ? "SONG" : "DEMAND1";
                var existingCarRow = batch.DetailsCar.FirstOrDefault(d => d.CarId == car.CarId);
                if (existingCarRow == null)
                {
                    batch.DetailsCar.Add(new AutoMapVinCarCar
                    {
                        MyIdxSeq = idx,
                        ATMVNo = code,
                        CarId = car.CarId,
                        DealerCode = car.DealerCode,
                        SOCode = car.SOCode,
                        SpecCode = car.SpecCode,
                        ModelCode = car.ModelCode,
                        ColorCode = car.ColorCode,
                        CreatedDate = car.CreatedDate,
                        ApprovedDate = car.ApprovedDate,
                        DepositDutyEndDate = car.DepositDutyEndDate,
                        DemandType = demandType,
                        VIN = car.VIN,
                        StorageCode = matchedVin?.StorageCodeCurrent,
                        MapRoundSpecIdx = roundId,
                        LogLUDateTime = now,
                        LogLUBy = user
                    });
                }
                else if (matchedVin != null)
                {
                    existingCarRow.VIN = matchedVin.VIN;
                    existingCarRow.StorageCode = matchedVin.StorageCodeCurrent;
                    existingCarRow.MapRoundSpecIdx = roundId;
                    existingCarRow.LogLUDateTime = now;
                    existingCarRow.LogLUBy = user;
                }

                batch.HistoryCar.Add(new AutoMapVinCarCarHist
                {
                    MyIdxSeq = batch.HistoryCar.Count + 1,
                    AutoID = batch.HistoryCar.Count + 1,
                    RoundID = roundId,
                    ATMVHistType = type,
                    ATMVNo = code,
                    CarID = car.CarId,
                    DealerCode = car.DealerCode,
                    SOCode = car.SOCode,
                    SpecCode = car.SpecCode,
                    ModelCode = car.ModelCode,
                    ColorCode = car.ColorCode,
                    CreatedDate = car.CreatedDate,
                    ApprovedDate = car.ApprovedDate,
                    DepositDutyEndDate = car.DepositDutyEndDate,
                    DemandType = demandType,
                    VIN = car.VIN,
                    StorageCode = matchedVin?.StorageCodeCurrent,
                    MapRoundSpecIdx = roundId,
                    LogLUDateTime = now,
                    LogLUBy = user
                });
            }
            batch.ProcessDTime = now;
        }

        await db.SaveChangesAsync();
        return batch;
    }

    public async Task<byte[]> ExportExcelAsync(AutoMapVinSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 200;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Auto_MapVIN");
        string[] headers = ["ATMVNo", "ATMVType", "CreateDTime", "CreateBy", "ProcessDTime", "CarId", "DealerCode", "SOCode", "ModelCode", "SpecCode", "ColorCode", "VIN", "DemandType"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var b in res.Items)
        {
            if (b.DetailsCar.Count == 0)
            {
                ws.Cells[r, 1].Value = b.ATMVNo;
                ws.Cells[r, 2].Value = b.ATMVType;
                ws.Cells[r, 3].Value = b.CreateDTime.ToString("yyyy-MM-dd HH:mm");
                ws.Cells[r, 4].Value = b.CreateBy;
                ws.Cells[r, 5].Value = b.ProcessDTime?.ToString("yyyy-MM-dd HH:mm") ?? "";
                r++;
                continue;
            }
            foreach (var d in b.DetailsCar)
            {
                ws.Cells[r, 1].Value = b.ATMVNo;
                ws.Cells[r, 2].Value = b.ATMVType;
                ws.Cells[r, 3].Value = b.CreateDTime.ToString("yyyy-MM-dd HH:mm");
                ws.Cells[r, 4].Value = b.CreateBy;
                ws.Cells[r, 5].Value = b.ProcessDTime?.ToString("yyyy-MM-dd HH:mm") ?? "";
                ws.Cells[r, 6].Value = d.CarId;
                ws.Cells[r, 7].Value = d.DealerCode;
                ws.Cells[r, 8].Value = d.SOCode;
                ws.Cells[r, 9].Value = d.ModelCode;
                ws.Cells[r, 10].Value = d.SpecCode;
                ws.Cells[r, 11].Value = d.ColorCode;
                ws.Cells[r, 12].Value = d.VIN;
                ws.Cells[r, 13].Value = d.DemandType;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
