using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Car_TransportMinutes — port 1:1 CarTransportMinutesController.Search.</summary>
public class CarTransportMinutesSearchFilter
{
    public string? TransportMinutesNo { get; set; }
    public string? DealerCode { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? SOCode { get; set; }
    public string? DlrCtrNo { get; set; }
    public string? GuaranteeNo { get; set; }
    public string? BankCode { get; set; }
    public string? BankCodeMonitor { get; set; }
    public string? DeliveryOrderNo { get; set; }
    public string? DLTransportMinutesStatus { get; set; }
    public string? HTCTransportMinutesStatus { get; set; }
    public string? TransportMinutesStatus { get; set; }
    public string? TransportMinutesDtlStatus { get; set; }
    public DateTime? DLCreatedDateTimeFrom { get; set; }
    public DateTime? DLCreatedDateTimeTo { get; set; }
    public DateTime? HTCAppr2DateTimeFrom { get; set; }
    public DateTime? HTCAppr2DateTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarTransportMinutesCreateReq
{
    public string? TransportMinutesNo { get; set; }
    public string DealerCode { get; set; } = "";
    public DateTime? TransportMinutesDate { get; set; }
    public List<CarTransportMinutesDtlInput> Details { get; set; } = [];
}

public class CarTransportMinutesDtlInput
{
    public string CarId { get; set; } = "";
    public string? VIN { get; set; }
    public string? DeliveryOrderNo { get; set; }
    public DateTime? DeliveryEndDate { get; set; }
    public string? GuaranteeNo { get; set; }
    public string? BankCode { get; set; }
    public string? BankCodeMonitor { get; set; }
}

public interface ICarTransportMinutesService
{
    Task<PagedResult<CarTransportMinutes>> SearchAsync(CarTransportMinutesSearchFilter filter);
    Task<CarTransportMinutes?> GetByIdAsync(int id);
    Task<CarTransportMinutes?> GetByNoAsync(string transportMinutesNo);
    Task<string> GetSeqAsync();
    Task<CarTransportMinutes> CreateDLAsync(CarTransportMinutesCreateReq req, string user);
    Task<CarTransportMinutes> Approve1DLAsync(string transportMinutesNo, string? filePath, string user);
    Task<CarTransportMinutes> HTCAppr1HQAsync(string transportMinutesNo, string user);
    Task<CarTransportMinutes> Approve2HQAsync(string transportMinutesNo, string? filePath, string user);
    Task<CarTransportMinutes> HTCApprSpecialHQAsync(string transportMinutesNo, string user);
    Task<CarTransportMinutes> HTCCancelHQAsync(string transportMinutesNo, string user);
    Task DeleteDLAsync(string transportMinutesNo, string user);
    Task<byte[]> ExportExcelAsync(CarTransportMinutesSearchFilter filter);
}

public class CarTransportMinutesService(AppDbContext db) : ICarTransportMinutesService
{
    static CarTransportMinutesService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CarTransportMinutes>> SearchAsync(CarTransportMinutesSearchFilter f)
    {
        var q = db.CarTransportMinutes.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.TransportMinutesNo))
        {
            var pat = $"%{f.TransportMinutesNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TransportMinutesNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dealers = f.DealerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (dealers.Length > 0) q = q.Where(x => dealers.Contains(x.DealerCode));
        }
        if (!string.IsNullOrWhiteSpace(f.DLTransportMinutesStatus))
        {
            var k = f.DLTransportMinutesStatus.Trim();
            q = q.Where(x => x.DLTransportMinutesStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.HTCTransportMinutesStatus))
        {
            var k = f.HTCTransportMinutesStatus.Trim();
            q = q.Where(x => x.HTCTransportMinutesStatus == k);
        }
        if (!string.IsNullOrWhiteSpace(f.TransportMinutesStatus))
        {
            var statuses = f.TransportMinutesStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.TransportMinutesStatus));
        }
        if (f.DLCreatedDateTimeFrom.HasValue)
            q = q.Where(x => x.DLCreatedDateTime >= f.DLCreatedDateTimeFrom.Value.Date);
        if (f.DLCreatedDateTimeTo.HasValue)
            q = q.Where(x => x.DLCreatedDateTime <= f.DLCreatedDateTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.HTCAppr2DateTimeFrom.HasValue)
            q = q.Where(x => x.HTCAppr2DateTime.HasValue && x.HTCAppr2DateTime.Value >= f.HTCAppr2DateTimeFrom.Value.Date);
        if (f.HTCAppr2DateTimeTo.HasValue)
            q = q.Where(x => x.HTCAppr2DateTime.HasValue && x.HTCAppr2DateTime.Value <= f.HTCAppr2DateTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.VIN != null && EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var pat = $"%{f.SOCode.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.SOCode != null && EF.Functions.Like(d.SOCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrCtrNo))
        {
            var pat = $"%{f.DlrCtrNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.DlrCtrNo != null && EF.Functions.Like(d.DlrCtrNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeNo))
        {
            var pat = $"%{f.GuaranteeNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.GuaranteeNo != null && EF.Functions.Like(d.GuaranteeNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var k = f.BankCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.BankCode == k));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCodeMonitor))
        {
            var k = f.BankCodeMonitor.Trim();
            q = q.Where(x => x.Details.Any(d => d.BankCodeMonitor == k));
        }
        if (!string.IsNullOrWhiteSpace(f.TransportMinutesDtlStatus))
        {
            var dtlSt = f.TransportMinutesDtlStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (dtlSt.Length > 0) q = q.Where(x => x.Details.Any(d => dtlSt.Contains(d.TransportMinutesDtlStatus)));
        }
        if (!string.IsNullOrWhiteSpace(f.DeliveryOrderNo))
        {
            var pat = $"%{f.DeliveryOrderNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.DeliveryOrderNo != null && EF.Functions.Like(d.DeliveryOrderNo, pat)));
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.DLCreatedDateTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CarTransportMinutes>(items, total, idx, size);
    }

    public Task<CarTransportMinutes?> GetByIdAsync(int id)
        => db.CarTransportMinutes.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<CarTransportMinutes?> GetByNoAsync(string transportMinutesNo)
    {
        var k = (transportMinutesNo ?? "").Trim();
        return db.CarTransportMinutes.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportMinutesNo == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}TMN";
        var existing = await db.CarTransportMinutes.AsNoTracking()
            .Where(x => x.TransportMinutesNo.StartsWith(prefix))
            .Select(x => x.TransportMinutesNo).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<CarTransportMinutes> CreateDLAsync(CarTransportMinutesCreateReq req, string user)
    {
        var no = string.IsNullOrWhiteSpace(req.TransportMinutesNo) ? await GetSeqAsync() : req.TransportMinutesNo.Trim();
        if (no.Length < 3)
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_Create_InvalidTransportMinutesNo", "Số biên bản bàn giao (TransportMinutesNo) không hợp lệ.");
        if (await db.CarTransportMinutes.AnyAsync(x => x.TransportMinutesNo == no))
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_TransportMinutesNoExist", $"Số BBBG '{no}' đã tồn tại.");
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_Create_TableBlank", "Danh sách xe chi tiết không được trống.");

        var dealerCode = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_Create_DL", "Mã đại lý (DealerCode) không được trống.");

        var now = DateTime.UtcNow;
        var master = new CarTransportMinutes
        {
            TransportMinutesNo = no,
            DealerCode = dealerCode,
            DLCreatedBy = user,
            DLCreatedDateTime = now,
            DLTransportMinutesStatus = CarTransportMinutesConst.DlStatus.Pending,
            HTCTransportMinutesStatus = CarTransportMinutesConst.HtcStatus.Pending,
            TransportMinutesStatus = CarTransportMinutesConst.Status.Pending,
            TransportMinutesDate = req.TransportMinutesDate?.Date ?? DateTime.Today,
            LogLUBy = user,
            LogLUDateTime = now
        };

        string? firstBank = null;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var carId = (d.CarId ?? "").Trim();
            if (string.IsNullOrWhiteSpace(carId) || !seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_Create_CheckOnDB_Detail", $"Mã xe '{carId}' trống hoặc trùng.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.CarId == carId && x.FlagActive == CarVinConst.Flag.Active)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy xe '{carId}'.", 404);

            if (!string.Equals(car.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_Create_CarIdBelongToAnotherDealer", $"Xe '{carId}' thuộc đại lý '{car.DealerCode}', không phải '{dealerCode}'.");

            var inUse = await db.CarTransportMinutesDetails.AsNoTracking()
                .AnyAsync(x => x.CarId == carId && (x.TransportMinutesDtlStatus == "P" || x.TransportMinutesDtlStatus == "A"));
            if (inUse)
                throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_Create_CarIdInUse", $"Xe '{carId}' đã thuộc một BBBG khác (P/A).");

            var bankCode = d.BankCode?.Trim();
            if (!string.IsNullOrWhiteSpace(bankCode))
            {
                firstBank ??= bankCode;
                if (!string.Equals(firstBank, bankCode, StringComparison.OrdinalIgnoreCase))
                    throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_Create_ExistTwoBankCodeIn1TransporterNo", "Không được gộp 2 ngân hàng bảo lãnh khác nhau trong cùng 1 BBBG.");
            }

            var vinObj = string.IsNullOrWhiteSpace(car.VIN) ? null : await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);
            master.Details.Add(new CarTransportMinutesDetail
            {
                TransportMinutesNo = no,
                CarId = carId,
                VIN = d.VIN?.Trim() ?? car.VIN,
                ActualSpec = vinObj?.ActualSpec ?? car.SpecCode,
                ColorCode = vinObj?.ColorCode ?? car.ColorCode,
                EngineNo = vinObj?.EngineNo,
                DeliveryEndDate = d.DeliveryEndDate,
                DeliveryOrderNo = d.DeliveryOrderNo?.Trim(),
                SOCode = car.SOCode,
                DlrCtrNo = car.DlrCtrNo,
                GuaranteeNo = d.GuaranteeNo?.Trim(),
                BankCode = bankCode,
                BankCodeMonitor = d.BankCodeMonitor?.Trim(),
                TransportMinutesDtlStatus = CarTransportMinutesConst.Status.Pending
            });
        }

        db.CarTransportMinutes.Add(master);
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<CarTransportMinutes> Approve1DLAsync(string transportMinutesNo, string? filePath, string user)
    {
        var no = (transportMinutesNo ?? "").Trim();
        var m = await db.CarTransportMinutes.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportMinutesNo == no)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_TransportMinutesNoNotFound", $"Không tìm thấy BBBG '{no}'.", 404);

        if (m.DLTransportMinutesStatus != CarTransportMinutesConst.DlStatus.Pending
            || m.HTCTransportMinutesStatus != CarTransportMinutesConst.HtcStatus.Pending
            || m.TransportMinutesStatus != CarTransportMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_InvalidDLTransportMinutesStatusNotMatch", $"BBBG '{no}' phải ở trạng thái DL=P, HTC=P, Status=P mới được đại lý duyệt.");

        var now = DateTime.UtcNow;
        m.DLTransportMinutesStatus = CarTransportMinutesConst.DlStatus.Approve;
        m.DLApprBy = user;
        m.DLApprDateTime = now;
        m.FilePath = string.IsNullOrWhiteSpace(filePath) ? $"UploadedFiles/CarTransportMinutes/{no.Replace("/", "_")}.pdf" : filePath.Trim();
        m.FileName = Path.GetFileName(m.FilePath);
        m.LogLUBy = user;
        m.LogLUDateTime = now;
        await db.SaveChangesAsync();
        return m;
    }

    public async Task<CarTransportMinutes> HTCAppr1HQAsync(string transportMinutesNo, string user)
    {
        var no = (transportMinutesNo ?? "").Trim();
        var m = await db.CarTransportMinutes.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportMinutesNo == no)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_TransportMinutesNoNotFound", $"Không tìm thấy BBBG '{no}'.", 404);

        if (m.DLTransportMinutesStatus != CarTransportMinutesConst.DlStatus.Approve
            || m.HTCTransportMinutesStatus != CarTransportMinutesConst.HtcStatus.Pending
            || m.TransportMinutesStatus != CarTransportMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_InvalidTransportMinutesStatusNotMatch", $"BBBG '{no}' phải ở trạng thái DL=A, HTC=P, Status=P mới được HTC duyệt C1.");

        var now = DateTime.UtcNow;
        m.HTCTransportMinutesStatus = CarTransportMinutesConst.HtcStatus.Approve1;
        m.HTCAppr1By = user;
        m.HTCAppr1DateTime = now;
        m.LogLUBy = user;
        m.LogLUDateTime = now;
        await db.SaveChangesAsync();
        return m;
    }

    public async Task<CarTransportMinutes> Approve2HQAsync(string transportMinutesNo, string? filePath, string user)
    {
        var no = (transportMinutesNo ?? "").Trim();
        var m = await db.CarTransportMinutes.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportMinutesNo == no)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_TransportMinutesNoNotFound", $"Không tìm thấy BBBG '{no}'.", 404);

        if (m.DLTransportMinutesStatus != CarTransportMinutesConst.DlStatus.Approve
            || m.HTCTransportMinutesStatus != CarTransportMinutesConst.HtcStatus.Approve1
            || m.TransportMinutesStatus != CarTransportMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_InvalidTransportMinutesStatusNotMatch", $"BBBG '{no}' phải ở trạng thái DL=A, HTC=A1, Status=P mới được HTC duyệt C2.");

        var now = DateTime.UtcNow;
        m.HTCTransportMinutesStatus = CarTransportMinutesConst.HtcStatus.Approve2;
        m.TransportMinutesStatus = CarTransportMinutesConst.Status.Approve;
        m.HTCAppr2By = user;
        m.HTCAppr2DateTime = now;
        if (!string.IsNullOrWhiteSpace(filePath))
        {
            m.FilePath = filePath.Trim();
            m.FileName = Path.GetFileName(m.FilePath);
        }
        m.LogLUBy = user;
        m.LogLUDateTime = now;
        foreach (var d in m.Details)
            d.TransportMinutesDtlStatus = CarTransportMinutesConst.Status.Approve;
        await db.SaveChangesAsync();
        return m;
    }

    public async Task<CarTransportMinutes> HTCApprSpecialHQAsync(string transportMinutesNo, string user)
    {
        var no = (transportMinutesNo ?? "").Trim();
        var m = await db.CarTransportMinutes.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportMinutesNo == no)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_TransportMinutesNoNotFound", $"Không tìm thấy BBBG '{no}'.", 404);

        var now = DateTime.UtcNow;
        if (m.DLTransportMinutesStatus == CarTransportMinutesConst.DlStatus.Pending
            && m.HTCTransportMinutesStatus == CarTransportMinutesConst.HtcStatus.Pending
            && m.TransportMinutesStatus == CarTransportMinutesConst.Status.Pending)
        {
            m.DLTransportMinutesStatus = CarTransportMinutesConst.DlStatus.Approve;
            m.DLApprBy = user;
            m.DLApprDateTime = now;
        }
        else if (m.DLTransportMinutesStatus == CarTransportMinutesConst.DlStatus.Approve
            && m.HTCTransportMinutesStatus == CarTransportMinutesConst.HtcStatus.Approve1
            && m.TransportMinutesStatus == CarTransportMinutesConst.Status.Pending)
        {
            m.HTCTransportMinutesStatus = CarTransportMinutesConst.HtcStatus.Approve2;
            m.TransportMinutesStatus = CarTransportMinutesConst.Status.Approve;
            m.HTCAppr2By = user;
            m.HTCAppr2DateTime = now;
            foreach (var d in m.Details)
                d.TransportMinutesDtlStatus = CarTransportMinutesConst.Status.Approve;
        }
        else
        {
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_InvalidTransportMinutesStatusNotMatch", $"BBBG '{no}' không ở trạng thái hợp lệ để duyệt đặc biệt.");
        }

        m.LogLUBy = user;
        m.LogLUDateTime = now;
        await db.SaveChangesAsync();
        return m;
    }

    public async Task<CarTransportMinutes> HTCCancelHQAsync(string transportMinutesNo, string user)
    {
        var no = (transportMinutesNo ?? "").Trim();
        var m = await db.CarTransportMinutes.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportMinutesNo == no)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_TransportMinutesNoNotFound", $"Không tìm thấy BBBG '{no}'.", 404);

        if (m.DLTransportMinutesStatus != CarTransportMinutesConst.DlStatus.Approve
            || (m.HTCTransportMinutesStatus != CarTransportMinutesConst.HtcStatus.Pending && m.HTCTransportMinutesStatus != CarTransportMinutesConst.HtcStatus.Approve1)
            || m.TransportMinutesStatus != CarTransportMinutesConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_InvalidTransportMinutesStatusNotMatch", $"BBBG '{no}' chỉ được hủy khi DL=A, HTC=(P/A1), Status=P.");

        var now = DateTime.UtcNow;
        m.HTCTransportMinutesStatus = CarTransportMinutesConst.HtcStatus.Cancel;
        m.TransportMinutesStatus = CarTransportMinutesConst.Status.Cancel;
        m.HTCCancelBy = user;
        m.HTCCancelDateTime = now;
        m.LogLUBy = user;
        m.LogLUDateTime = now;
        foreach (var d in m.Details)
            d.TransportMinutesDtlStatus = CarTransportMinutesConst.Status.Cancel;
        await db.SaveChangesAsync();
        return m;
    }

    public async Task DeleteDLAsync(string transportMinutesNo, string user)
    {
        var no = (transportMinutesNo ?? "").Trim();
        var m = await db.CarTransportMinutes.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportMinutesNo == no)
            ?? throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_TransportMinutesNoNotFound", $"Không tìm thấy BBBG '{no}'.", 404);

        if (m.DLTransportMinutesStatus != CarTransportMinutesConst.DlStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_TransportMinutes_CheckDB_InvalidDLTransportMinutesStatusNotMatch", $"Chỉ được xóa BBBG '{no}' khi DLTransportMinutesStatus=P.");

        db.CarTransportMinutes.Remove(m);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(CarTransportMinutesSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws1 = pkg.Workbook.Worksheets.Add("Car_TransportMinutes");
        string[] h1 = ["TransportMinutesNo", "DealerCode", "DLCreatedDateTime", "DLStatus", "HTCStatus", "Status", "FilePath"];
        for (int c = 0; c < h1.Length; c++) ws1.Cells[1, c + 1].Value = h1[c];
        var ws2 = pkg.Workbook.Worksheets.Add("Car_TransportMinutesDetail");
        string[] h2 = ["TransportMinutesNo", "CarId", "VIN", "DeliveryOrderNo", "GuaranteeNo", "BankCode", "TransportMinutesDtlStatus"];
        for (int c = 0; c < h2.Length; c++) ws2.Cells[1, c + 1].Value = h2[c];
        int r1 = 2, r2 = 2;
        foreach (var m in res.Items)
        {
            ws1.Cells[r1, 1].Value = m.TransportMinutesNo;
            ws1.Cells[r1, 2].Value = m.DealerCode;
            ws1.Cells[r1, 3].Value = m.DLCreatedDateTime.ToString("yyyy-MM-dd HH:mm");
            ws1.Cells[r1, 4].Value = m.DLTransportMinutesStatus;
            ws1.Cells[r1, 5].Value = m.HTCTransportMinutesStatus;
            ws1.Cells[r1, 6].Value = m.TransportMinutesStatus;
            ws1.Cells[r1, 7].Value = m.FilePath;
            r1++;
            foreach (var d in m.Details)
            {
                ws2.Cells[r2, 1].Value = d.TransportMinutesNo;
                ws2.Cells[r2, 2].Value = d.CarId;
                ws2.Cells[r2, 3].Value = d.VIN;
                ws2.Cells[r2, 4].Value = d.DeliveryOrderNo;
                ws2.Cells[r2, 5].Value = d.GuaranteeNo;
                ws2.Cells[r2, 6].Value = d.BankCode;
                ws2.Cells[r2, 7].Value = d.TransportMinutesDtlStatus;
                r2++;
            }
        }
        return pkg.GetAsByteArray();
    }
}
