using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Car_BankBillMinutes — port 1:1 CarBankBillMinutesController.SearchHQ.</summary>
public class CarBankBillMinutesSearchFilter
{
    public string? BankBillMnNo { get; set; }
    public string? BankCode { get; set; }
    public string? VIN { get; set; }
    public string? GuaranteeNo { get; set; }
    public DateTime? BankBillDateFrom { get; set; }
    public DateTime? BankBillDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarBankBillMinutesDtlInputItem
{
    public string VIN { get; set; } = "";
}

public class CarBankBillMinutesCreateReq
{
    public string? BankBillMnNo { get; set; }
    public DateTime? BankBillDate { get; set; }
    public string? BankCode { get; set; }
    public DateTime? BankBillReciveDate { get; set; }
    public string? Remark { get; set; }
    public List<CarBankBillMinutesDtlInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Car_BankBillMinutes (nullable chống wipe Details khi partial PUT).</summary>
public class CarBankBillMinutesUpdateReq
{
    public DateTime? BankBillDate { get; set; }
    public string? BankCode { get; set; }
    public DateTime? BankBillReciveDate { get; set; }
    public string? Remark { get; set; }
    public List<CarBankBillMinutesDtlInputItem>? Details { get; set; }
}

public interface ICarBankBillMinutesService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<CarBankBillMinutes>> SearchAsync(CarBankBillMinutesSearchFilter filter);
    Task<CarBankBillMinutes?> GetByIdAsync(int id);
    Task<CarBankBillMinutes?> GetByBankBillMnNoAsync(string bankBillMnNo);
    Task<CarBankBillMinutes> CreateHQAsync(CarBankBillMinutesCreateReq req, string user);
    Task<CarBankBillMinutes> UpdateHQAsync(string bankBillMnNo, CarBankBillMinutesUpdateReq req, string user);
    Task<CarBankBillMinutes> PrintHQAsync(string bankBillMnNo, string user);
    Task<List<CarBankBillMinutes>> PrintMergeHQAsync(List<string> bankBillMnNos, string user);
    Task DeleteHQAsync(string bankBillMnNo, string user);
    Task<byte[]> ExportExcelAsync(CarBankBillMinutesSearchFilter filter);
}

public class CarBankBillMinutesService(AppDbContext db) : ICarBankBillMinutesService
{
    static CarBankBillMinutesService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}BBM";
        var existing = await db.CarBankBillMinutes.AsNoTracking()
            .Where(x => EF.Functions.Like(x.BankBillMnNo, $"{prefix}%"))
            .Select(x => x.BankBillMnNo).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<CarBankBillMinutes>> SearchAsync(CarBankBillMinutesSearchFilter f)
    {
        var q = db.CarBankBillMinutes.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.BankBillMnNo))
        {
            var k = f.BankBillMnNo.Trim();
            q = q.Where(x => x.BankBillMnNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var k = f.BankCode.Trim();
            q = q.Where(x => x.BankCode == k || x.BankGuarenteeCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var k = f.VIN.Trim();
            q = q.Where(x => x.Details.Any(d => d.VIN == k));
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeNo))
        {
            var k = f.GuaranteeNo.Trim();
            q = q.Where(x => x.Details.Any(d => d.GuaranteeNo == k));
        }
        if (f.BankBillDateFrom.HasValue)
            q = q.Where(x => x.BankBillDate >= f.BankBillDateFrom.Value.Date);
        if (f.BankBillDateTo.HasValue)
            q = q.Where(x => x.BankBillDate <= f.BankBillDateTo.Value.Date);

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDateTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CarBankBillMinutes>(items, total, idx, size);
    }

    public Task<CarBankBillMinutes?> GetByIdAsync(int id)
        => db.CarBankBillMinutes.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<CarBankBillMinutes?> GetByBankBillMnNoAsync(string bankBillMnNo)
    {
        var key = (bankBillMnNo ?? "").Trim();
        return db.CarBankBillMinutes.Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.BankBillMnNo == key);
    }

    public async Task<CarBankBillMinutes> CreateHQAsync(CarBankBillMinutesCreateReq req, string user)
    {
        var no = string.IsNullOrWhiteSpace(req.BankBillMnNo) ? await GetSeqAsync() : req.BankBillMnNo.Trim().ToUpperInvariant();
        if (await db.CarBankBillMinutes.AnyAsync(x => x.BankBillMnNo == no))
            throw new CarDomainException("ErridNDMSSales.Car_BankBillMinutes_CheckDB_BankBillMinutesExist", $"Biên bản hối phiếu '{no}' đã tồn tại.", 409);

        var items = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarBankBillMinutesCreateHQ_Input_Lst_Car_BankBillMinutesDtlEmpty", "Danh sách VIN hối phiếu không được trống.");

        var now = DateTime.UtcNow;
        var (details, bankCode, bankName) = await ValidateAndBuildDetailsAsync(no, items, now, user);

        var entity = new CarBankBillMinutes
        {
            BankBillMnNo = no,
            BankGuarenteeCode = bankCode,
            BankCode = string.IsNullOrWhiteSpace(req.BankCode) ? bankCode : req.BankCode.Trim(),
            MB_BankName = bankName,
            BankBillDate = req.BankBillDate ?? DateTime.Today,
            BankBillReciveDate = req.BankBillReciveDate,
            Remark = req.Remark?.Trim(),
            CreatedDateTime = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = details
        };

        db.CarBankBillMinutes.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CarBankBillMinutes> UpdateHQAsync(string bankBillMnNo, CarBankBillMinutesUpdateReq req, string user)
    {
        var entity = await GetByBankBillMnNoAsync(bankBillMnNo)
            ?? throw new CarDomainException("ErridNDMSSales.Car_BankBillMinutes_CheckDB_BankBillMinutesNotFound", $"Không tìm thấy biên bản hối phiếu '{bankBillMnNo}'.", 404);

        if (req.BankBillDate.HasValue) entity.BankBillDate = req.BankBillDate.Value;
        if (req.BankCode != null) entity.BankCode = req.BankCode.Trim();
        if (req.BankBillReciveDate.HasValue) entity.BankBillReciveDate = req.BankBillReciveDate.Value;
        if (req.Remark != null) entity.Remark = req.Remark.Trim();

        var now = DateTime.UtcNow;
        if (req.Details != null)
        {
            var valid = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
            if (valid.Count == 0)
                throw new CarDomainException("ErridNDMSSales.Car_BankBillMinutes_Save_Input_BankBillMinutesDtlTblInvalid", "Danh sách VIN hối phiếu không được trống.");

            var (details, bankCode, bankName) = await ValidateAndBuildDetailsAsync(entity.BankBillMnNo, valid, now, user);
            db.CarBankBillMinutesDetails.RemoveRange(entity.Details);
            entity.Details.Clear();
            entity.Details.AddRange(details);
            entity.BankGuarenteeCode = bankCode;
            entity.MB_BankName = bankName;
        }

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CarBankBillMinutes> PrintHQAsync(string bankBillMnNo, string user)
    {
        if (string.IsNullOrWhiteSpace(bankBillMnNo))
            throw new CarDomainException("ErridNDMSSales.CarBankBillMinutesPrintHQ_Input_BankBillMnNoIsEmpty", "Số biên bản hối phiếu không được trống.");

        var entity = await GetByBankBillMnNoAsync(bankBillMnNo)
            ?? throw new CarDomainException("ErridNDMSSales.CarBankBillMinutesPrint_Input_BankBillMinutesNotFound", $"Không tìm thấy biên bản hối phiếu '{bankBillMnNo}'.", 404);
        if (entity.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarBankBillMinutesPrint_Input_BankBillMinutesDtlEmpty", $"Biên bản '{bankBillMnNo}' không có chi tiết VIN để in.");

        var now = DateTime.UtcNow;
        entity.BankBillPrintDate = now;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<List<CarBankBillMinutes>> PrintMergeHQAsync(List<string> bankBillMnNos, string user)
    {
        if (bankBillMnNos == null || bankBillMnNos.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarBankBillMinutesPrintMergeHQ_Input_Lst_Car_BankBillMinutesEmpty", "Danh sách biên bản in gộp không được trống.");

        var result = new List<CarBankBillMinutes>();
        foreach (var no in bankBillMnNos)
            result.Add(await PrintHQAsync(no, user));
        return result;
    }

    public async Task DeleteHQAsync(string bankBillMnNo, string user)
    {
        if (string.IsNullOrWhiteSpace(bankBillMnNo))
            throw new CarDomainException("ErridNDMSSales.CarBankBillMinutesDeleteHQ_Input_BankBillMnNoIsEmpty", "Số biên bản hối phiếu không được trống.");

        var entity = await GetByBankBillMnNoAsync(bankBillMnNo)
            ?? throw new CarDomainException("ErridNDMSSales.Car_BankBillMinutes_CheckDB_BankBillMinutesNotFound", $"Không tìm thấy biên bản hối phiếu '{bankBillMnNo}'.", 404);

        db.CarBankBillMinutes.Remove(entity);
        await db.SaveChangesAsync();
    }

    private async Task<(List<CarBankBillMinutesDtl> details, string bankCode, string? bankName)> ValidateAndBuildDetailsAsync(
        string bankBillMnNo, List<CarBankBillMinutesDtlInputItem> items, DateTime now, string user)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var details = new List<CarBankBillMinutesDtl>();
        var distinctPairs = new HashSet<(string BankCode, string DealerCode)>();
        string? resolvedBankName = null;

        foreach (var item in items)
        {
            var vin = item.VIN.Trim().ToUpperInvariant();
            if (!seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.CarBankBillMinutesImportVINHQ_InvalidVINDuplicate", $"VIN '{vin}' bị trùng trong biên bản.");

            var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.FlagActive == CarVinConst.Flag.Active && c.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.Car_BankBillMinutes_Save_Input_VINNotMapCarId", $"VIN '{vin}' chưa được ghép với CarID.");

            var grtInfo = await (
                from d in db.PmtGuaranteeDetails.AsNoTracking()
                join g in db.PmtGuarantees.AsNoTracking() on d.PmtGuaranteeId equals g.Id
                where d.CarId == car.CarId && d.GuaranteeDetailStatus == CarCarConst.Stage.Approved
                select new { g.GuaranteeNo, g.BankCode, g.DealerCode, g.BankGuaranteeNo, g.DateOpen, d.DateStart, d.GuaranteeValue, d.PMPDAmount_SumForGuarantee }
            ).FirstOrDefaultAsync();

            if (grtInfo == null)
                throw new CarDomainException("ErridNDMSSales.Car_BankBillMinutes_Save_Input_NotExitsGuarantee", $"Xe '{car.CarId}' (VIN '{vin}') chưa có bảo lãnh đã duyệt (A).");

            if (string.IsNullOrWhiteSpace(grtInfo.BankCode))
                throw new CarDomainException("ErridNDMSSales.Car_BankBillMinutes_Save_NotExitsBankCode", $"Bảo lãnh của VIN '{vin}' chưa có mã ngân hàng.");

            distinctPairs.Add((grtInfo.BankCode.Trim(), grtInfo.DealerCode.Trim()));
            if (distinctPairs.Count > 1)
                throw new CarDomainException("ErridNDMSSales.Car_BankBillMinutes_Save_ListVINMoreThanOneBankGuarantee", "Các VIN trong 1 biên bản hối phiếu phải cùng ngân hàng bảo lãnh và cùng đại lý.");

            resolvedBankName ??= grtInfo.BankCode;

            var htcInv = await db.VatHtcInvoiceDetails.AsNoTracking()
                .Where(x => x.VIN == vin)
                .Join(db.VatHtcInvoices.AsNoTracking(), d => d.VatHtcInvoiceId, h => h.Id,
                    (d, h) => new { h.HTCInvoiceNo, h.HTCInvoiceDate, h.OS_HDDT_InvoiceCode, h.Buyer_Company })
                .FirstOrDefaultAsync();

            details.Add(new CarBankBillMinutesDtl
            {
                BankBillMnNo = bankBillMnNo,
                VIN = vin,
                CarId = car.CarId,
                SpecCode = car.SpecCode,
                SpecDescription = car.SpecDescription,
                EngineNo = carVin.EngineNo,
                CabinCONo = carVin.CabinCONo,
                CONo = carVin.CONo,
                DeclarationNo = carVin.DeclarationNo,
                CQNo = carVin.CQNo,
                GuaranteeNo = grtInfo.GuaranteeNo,
                BankGuaranteeNo = grtInfo.BankGuaranteeNo,
                GuaranteeBankCode = grtInfo.BankCode,
                DlrCtrNo = car.DlrCtrNo,
                GuarenteeAmont = grtInfo.GuaranteeValue,
                GuarenteePmtAmount_AF = grtInfo.PMPDAmount_SumForGuarantee,
                GuarenteeDateStart = grtInfo.DateStart,
                GuarenteeDateOpen = grtInfo.DateOpen,
                ClaimAmount = car.UnitPriceActual,
                HTCInvoiceNo = htcInv?.HTCInvoiceNo,
                HTCInvoiceDate = htcInv?.HTCInvoiceDate,
                VH_OS_HDDT_InvoiceCode = htcInv?.OS_HDDT_InvoiceCode,
                MD_CompanyName = htcInv?.Buyer_Company,
                MD_DealerName = grtInfo.DealerCode,
                InvoiceNoFactory = carVin.InvoiceNoFactory,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        var first = distinctPairs.First();
        return (details, first.BankCode, resolvedBankName);
    }

    public async Task<byte[]> ExportExcelAsync(CarBankBillMinutesSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 200;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_BankBillMinutes");
        string[] headers = ["BankBillMnNo", "BankCode", "BankBillDate", "BankBillReciveDate", "BankBillPrintDate", "VIN", "CarId", "GuaranteeNo", "BankGuaranteeNo", "ClaimAmount"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2;
        foreach (var h in res.Items)
        {
            foreach (var d in h.Details)
            {
                ws.Cells[r, 1].Value = h.BankBillMnNo;
                ws.Cells[r, 2].Value = h.BankCode ?? h.BankGuarenteeCode;
                ws.Cells[r, 3].Value = h.BankBillDate?.ToString("yyyy-MM-dd") ?? "";
                ws.Cells[r, 4].Value = h.BankBillReciveDate?.ToString("yyyy-MM-dd") ?? "";
                ws.Cells[r, 5].Value = h.BankBillPrintDate?.ToString("yyyy-MM-dd") ?? "";
                ws.Cells[r, 6].Value = d.VIN;
                ws.Cells[r, 7].Value = d.CarId;
                ws.Cells[r, 8].Value = d.GuaranteeNo;
                ws.Cells[r, 9].Value = d.BankGuaranteeNo;
                ws.Cells[r, 10].Value = d.ClaimAmount;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
