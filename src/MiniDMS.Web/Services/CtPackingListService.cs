using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm CT_PackingList — port 1:1 CTPackingListController.SearchHQ.</summary>
public class CtPackingListSearchFilter
{
    public string? PackingListNo { get; set; }
    public string? LCNo { get; set; }
    public string? ContractNo { get; set; }
    public string? PortCode { get; set; }
    public string? PLType { get; set; }
    public string? PLStatus { get; set; }
    public string? VIN { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CtPackingListVinInputItem
{
    public string VIN { get; set; } = "";
    public string WorkOrderNo { get; set; } = "";
    public string SpecCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string ColorCode { get; set; } = "";
    public string EngineNo { get; set; } = "";
    public string? KeyNo { get; set; }
    public string? StorageCodeInit { get; set; }
    public DateTime? StoreDate { get; set; }
    public DateTime? CQStartDate { get; set; }
    public string? VINYear { get; set; }
    public string TypeCB { get; set; } = CarVinConst.TypeCB.BinhThuong;
    public string? LoaiThung { get; set; }
    public string? ProductionMonth { get; set; }
}

public class CtPackingListCreateReq
{
    public string? PackingListNo { get; set; }
    public string LCNo { get; set; } = "";
    public string? PortCode { get; set; }
    public DateTime? ShippingDateStart { get; set; }
    public DateTime? ShippingDateEndExpected { get; set; }
    public string PLType { get; set; } = CtPackingListConst.PLType.HMC;
    public List<CtPackingListVinInputItem> Vins { get; set; } = [];
}

public class CtPackingListDetailDto
{
    public CtPackingList PackingList { get; set; } = null!;
    public List<CarVin> Vins { get; set; } = [];
}

public interface ICtPackingListService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<CtPackingList>> SearchAsync(CtPackingListSearchFilter filter);
    Task<CtPackingListDetailDto?> GetByIdAsync(int id);
    Task<CtPackingListDetailDto?> GetByPackingListNoAsync(string packingListNo);
    Task<CtPackingListDetailDto> CreateHQAsync(CtPackingListCreateReq req, string user);
    Task<CtPackingListDetailDto> CreateAutoHQAsync(CtPackingListCreateReq req, string user);
    Task<CtPackingList> UpdateShipDateHQAsync(string packingListNo, DateTime shippingDateStart, DateTime shippingDateEnd, string user);
    Task<CtPackingList> UpdateShipDateExpectHQAsync(string packingListNo, DateTime shippingDateEndExpected, string user);
    Task<CarVin> UpdateVINStatusHQAsync(string vin, string flagRepair, string? repairRemark, string user);
    Task DeleteHQAsync(string packingListNo, string user);
    Task<byte[]> ExportExcelAsync(CtPackingListSearchFilter filter);
}

public class CtPackingListService(AppDbContext db) : ICtPackingListService
{
    static CtPackingListService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}PL";
        var existing = await db.CtPackingLists.AsNoTracking()
            .Where(x => EF.Functions.Like(x.PackingListNo, $"{prefix}%"))
            .Select(x => x.PackingListNo).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<CtPackingList>> SearchAsync(CtPackingListSearchFilter f)
    {
        var q = db.CtPackingLists.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.PackingListNo))
        {
            var k = f.PackingListNo.Trim();
            q = q.Where(x => x.PackingListNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.LCNo))
        {
            var k = f.LCNo.Trim();
            q = q.Where(x => x.LCNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.ContractNo))
        {
            var k = f.ContractNo.Trim();
            q = q.Where(x => x.ContractNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.PortCode))
        {
            var k = f.PortCode.Trim();
            q = q.Where(x => x.PortCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.PLType))
        {
            var k = f.PLType.Trim();
            q = q.Where(x => x.PLType == k);
        }
        if (!string.IsNullOrWhiteSpace(f.PLStatus))
        {
            var sts = f.PLStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => sts.Contains(x.PLStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vinKey = f.VIN.Trim();
            var plNos = db.CarVins.AsNoTracking().Where(v => v.VIN == vinKey && v.PackingListNo != null).Select(v => v.PackingListNo!);
            q = q.Where(x => plNos.Contains(x.PackingListNo));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CtPackingList>(items, total, idx, size);
    }

    public async Task<CtPackingListDetailDto?> GetByIdAsync(int id)
    {
        var pl = await db.CtPackingLists.FirstOrDefaultAsync(x => x.Id == id);
        if (pl == null) return null;
        var vins = await db.CarVins.Where(v => v.PackingListNo == pl.PackingListNo).OrderBy(v => v.VIN).AsNoTracking().ToListAsync();
        return new CtPackingListDetailDto { PackingList = pl, Vins = vins };
    }

    public async Task<CtPackingListDetailDto?> GetByPackingListNoAsync(string packingListNo)
    {
        var key = (packingListNo ?? "").Trim();
        var pl = await db.CtPackingLists.FirstOrDefaultAsync(x => x.PackingListNo == key);
        if (pl == null) return null;
        var vins = await db.CarVins.Where(v => v.PackingListNo == pl.PackingListNo).OrderBy(v => v.VIN).AsNoTracking().ToListAsync();
        return new CtPackingListDetailDto { PackingList = pl, Vins = vins };
    }

    public Task<CtPackingListDetailDto> CreateAutoHQAsync(CtPackingListCreateReq req, string user)
        => CreateHQAsync(req, user);

    public async Task<CtPackingListDetailDto> CreateHQAsync(CtPackingListCreateReq req, string user)
    {
        var plNo = string.IsNullOrWhiteSpace(req.PackingListNo) ? await GetSeqAsync() : req.PackingListNo.Trim().ToUpperInvariant();
        if (plNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidPackingListNo", $"Số Packing List '{plNo}' phải >= 5 ký tự.");

        var lcNo = (req.LCNo ?? "").Trim().ToUpperInvariant();
        var lc = await db.CtLcs.AsNoTracking().FirstOrDefaultAsync(x => x.LCNo == lcNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_ContractLCNotFound", $"Không tìm thấy LC '{lcNo}'.", 404);

        if (req.ShippingDateStart.HasValue && req.ShippingDateEndExpected.HasValue
            && req.ShippingDateStart.Value.Date > req.ShippingDateEndExpected.Value.Date)
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidShippingDateEndExpected", "Ngày dự kiến đến cảng không được trước ngày lên tàu.");

        var plType = (req.PLType ?? "").Trim().ToUpperInvariant();
        if (plType is not (CtPackingListConst.PLType.HMC or CtPackingListConst.PLType.HTMV))
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidPLType", $"Loại Packing List '{req.PLType}' phải là HMC hoặc HTMV.");

        if (await db.CtPackingLists.AnyAsync(x => x.PackingListNo == plNo))
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidPackingListNo", $"Packing List '{plNo}' đã tồn tại.", 409);

        var items = (req.Vins ?? []).Where(v => !string.IsNullOrWhiteSpace(v.VIN)).ToList();
        if (items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_TableDetailBeBlank", "Danh sách VIN của Packing List không được trống.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var now = DateTime.UtcNow;
        var createdVins = new List<CarVin>();

        foreach (var item in items)
        {
            var vin = item.VIN.Trim().ToUpperInvariant();
            if (!seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_DuplicateKeyDetail", $"VIN '{vin}' bị trùng trong Packing List.");
            if (vin.Length != 17)
                throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidVINLength", $"VIN '{vin}' phải đủ 17 ký tự.");
            if (string.IsNullOrWhiteSpace(item.WorkOrderNo) || string.IsNullOrWhiteSpace(item.EngineNo))
                throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_ImportantParamBeBlank", $"VIN '{vin}' thiếu WorkOrderNo hoặc EngineNo.");

            var typeCb = string.IsNullOrWhiteSpace(item.TypeCB) ? CarVinConst.TypeCB.BinhThuong : item.TypeCB.Trim().ToUpperInvariant();
            var loaiThung = item.LoaiThung?.Trim().ToUpperInvariant();
            var modelCode = (item.ModelCode ?? "").Trim().ToUpperInvariant();

            if (typeCb == CarVinConst.TypeCB.DongThung)
            {
                if (string.IsNullOrWhiteSpace(loaiThung) || !CarVinConst.LoaiThung.Labels.ContainsKey(loaiThung))
                    throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidLoaiThung", $"VIN '{vin}' đóng thùng phải có LoaiThung hợp lệ.");
            }
            else if (!string.IsNullOrWhiteSpace(loaiThung))
            {
                throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidLoaiThung", $"VIN '{vin}' chưa đóng thùng không được nhập LoaiThung.");
            }

            if (modelCode == "HR-CKD" && typeCb is not (CarVinConst.TypeCB.DongThung or CarVinConst.TypeCB.ChuaDongThung))
                throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidTypeCBAndFlagInvoiceFac", $"Model HR-CKD bắt buộc TypeCB là Y hoặc N.");
            if (modelCode != "HR-CKD" && typeCb is (CarVinConst.TypeCB.DongThung or CarVinConst.TypeCB.ChuaDongThung))
                throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidTypeCBAndFlagInvoiceFac02", $"Model '{modelCode}' không được nhập TypeCB Y/N.");

            if (plType == CtPackingListConst.PLType.HTMV)
            {
                if (string.IsNullOrWhiteSpace(item.StorageCodeInit))
                    throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidPLType_HTMV_StorageCodeInit", $"PL HTMV bắt buộc StorageCodeInit cho VIN '{vin}'.");
                if (!item.CQStartDate.HasValue)
                    throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidPLType_HTMV_CQStartDate", $"PL HTMV bắt buộc CQStartDate cho VIN '{vin}'.");
                if (!item.StoreDate.HasValue)
                    throw new CarDomainException("ErridNDMSSales.CT_PackingList_Create_InvalidPLType_HTMV_StoreDate", $"PL HTMV bắt buộc StoreDate cho VIN '{vin}'.");
            }

            if (await db.CarVins.AnyAsync(v => v.VIN == vin))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINFound", $"VIN '{vin}' đã tồn tại trong hệ thống.", 409);

            var carVin = new CarVin
            {
                VIN = vin,
                PackingListNo = plNo,
                WorkOrderNo = item.WorkOrderNo.Trim(),
                SpecCode = item.SpecCode.Trim(),
                ActualSpec = item.SpecCode.Trim(),
                ModelCode = item.ModelCode.Trim(),
                ColorCode = item.ColorCode.Trim(),
                EngineNo = item.EngineNo.Trim(),
                KeyNo = item.KeyNo?.Trim(),
                StorageCodeInit = item.StorageCodeInit?.Trim() ?? "KHO-NB",
                StorageCodeCurrent = item.StorageCodeInit?.Trim() ?? "KHO-NB",
                StoreDate = item.StoreDate,
                CQStartDate = item.CQStartDate,
                VINYear = item.VINYear?.Trim() ?? DateTime.Today.Year.ToString(),
                TypeCB = typeCb,
                LoaiThung = loaiThung,
                ProductionMonth = item.ProductionMonth?.Trim() ?? DateTime.Today.ToString("yyyy-MM"),
                DocumentsStatus = "P",
                FlagisHTC = CarVinConst.FlagIsHtc.HTC,
                LogLUDateTime = now,
                LogLUBy = user
            };
            createdVins.Add(carVin);
        }

        var pl = new CtPackingList
        {
            PackingListNo = plNo,
            ContractNo = lc.ContractNo,
            LCNo = lcNo,
            PortCode = req.PortCode?.Trim(),
            CreatedDate = now,
            CreatedBy = user,
            ShippingDateStart = req.ShippingDateStart,
            ShippingDateEndExpected = req.ShippingDateEndExpected,
            ShippingDateEnd = req.ShippingDateEndExpected,
            PLType = plType,
            PLStatus = CtPackingListConst.PLStatus.Pending,
            LogLUDateTime = now,
            LogLUBy = user
        };

        db.CtPackingLists.Add(pl);
        db.CarVins.AddRange(createdVins);
        await db.SaveChangesAsync();
        return new CtPackingListDetailDto { PackingList = pl, Vins = createdVins };
    }

    public async Task<CtPackingList> UpdateShipDateHQAsync(string packingListNo, DateTime shippingDateStart, DateTime shippingDateEnd, string user)
    {
        var pl = await db.CtPackingLists.FirstOrDefaultAsync(x => x.PackingListNo == packingListNo.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.CT_PackingList_Update_HQ", $"Không tìm thấy Packing List '{packingListNo}'.", 404);

        if (shippingDateEnd.Date < shippingDateStart.Date)
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_Update_InvalidShippingDate", "Ngày tàu đến cảng không được nhỏ hơn ngày lên tàu.");

        var now = DateTime.UtcNow;
        pl.ShippingDateStart = shippingDateStart.Date;
        pl.ShippingDateEnd = shippingDateEnd.Date;
        pl.PLStatus = CtPackingListConst.PLStatus.Approved;
        pl.LogLUDateTime = now;
        pl.LogLUBy = user;

        var vins = await db.CarVins.Where(v => v.PackingListNo == pl.PackingListNo).ToListAsync();
        foreach (var v in vins)
        {
            v.StoreDateExpected = shippingDateEnd.Date.AddDays(3);
            v.CQExpectedDate = shippingDateEnd.Date.AddDays(5);
            v.CQEndDateExpected = shippingDateEnd.Date.AddDays(8);
            v.CCDateExpected = shippingDateEnd.Date.AddDays(7);
            v.CODateExpected = shippingDateEnd.Date.AddDays(10);
            v.LogLUDateTime = now;
            v.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return pl;
    }

    public async Task<CtPackingList> UpdateShipDateExpectHQAsync(string packingListNo, DateTime shippingDateEndExpected, string user)
    {
        var pl = await db.CtPackingLists.FirstOrDefaultAsync(x => x.PackingListNo == packingListNo.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.CT_PackingList_Update_ShpDateEndExp_HQ", $"Không tìm thấy Packing List '{packingListNo}'.", 404);

        if (pl.ShippingDateStart.HasValue && shippingDateEndExpected.Date < pl.ShippingDateStart.Value.Date)
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_Update_InvalidShippingDateExpected", "Ngày dự kiến đến cảng không được nhỏ hơn ngày lên tàu.");

        pl.ShippingDateEndExpected = shippingDateEndExpected.Date;
        pl.LogLUDateTime = DateTime.UtcNow;
        pl.LogLUBy = user;
        await db.SaveChangesAsync();
        return pl;
    }

    public async Task<CarVin> UpdateVINStatusHQAsync(string vin, string flagRepair, string? repairRemark, string user)
    {
        if (string.IsNullOrWhiteSpace(vin))
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_UpdateVINStatusHQ_VINNullOrEmpty", "VIN không được trống.");

        var v = await db.CarVins.FirstOrDefaultAsync(x => x.VIN == vin.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

        v.FlagRepair = flagRepair == CarVinConst.Flag.Active ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive;
        v.RepairRemark = repairRemark?.Trim();
        v.LogLUDateTime = DateTime.UtcNow;
        v.LogLUBy = user;
        await db.SaveChangesAsync();
        return v;
    }

    public async Task DeleteHQAsync(string packingListNo, string user)
    {
        var pl = await db.CtPackingLists.FirstOrDefaultAsync(x => x.PackingListNo == packingListNo.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.CT_PackingList_Delete_HQ", $"Không tìm thấy Packing List '{packingListNo}'.", 404);

        var vins = await db.CarVins.Where(v => v.PackingListNo == pl.PackingListNo).ToListAsync();
        var vinList = vins.Select(v => v.VIN).ToList();
        var hasMappedCar = await db.CarCars.AnyAsync(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN != null && vinList.Contains(c.VIN));
        if (hasMappedCar || vins.Any(v => !string.IsNullOrWhiteSpace(v.DeclarationNo)))
            throw new CarDomainException("ErridNDMSSales.CT_PackingList_Delete_VINInUse", "Không thể xóa Packing List vì có VIN đã mở TKHQ hoặc đã ghép CarID.", 409);

        db.CarVins.RemoveRange(vins);
        db.CtPackingLists.Remove(pl);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CtPackingListSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 200;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("CT_PackingList");
        string[] headers = ["PackingListNo", "ContractNo", "LCNo", "PortCode", "PLType", "PLStatus", "ShippingDateStart", "ShippingDateEndExpected", "ShippingDateEnd", "CreatedDate"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.PackingListNo;
            ws.Cells[r, 2].Value = x.ContractNo;
            ws.Cells[r, 3].Value = x.LCNo;
            ws.Cells[r, 4].Value = x.PortCode;
            ws.Cells[r, 5].Value = x.PLType;
            ws.Cells[r, 6].Value = x.PLStatus;
            ws.Cells[r, 7].Value = x.ShippingDateStart?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 8].Value = x.ShippingDateEndExpected?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 9].Value = x.ShippingDateEnd?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 10].Value = x.CreatedDate.ToString("yyyy-MM-dd");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
