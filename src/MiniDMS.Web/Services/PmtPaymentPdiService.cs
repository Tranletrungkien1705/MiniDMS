using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Pmt_PaymentPDI — port 1:1 PmtPaymentPDIController.SearchHQ.</summary>
public class PmtPaymentPdiSearchFilter
{
    public string? PmtPDINo { get; set; }
    public string? PmtMonth { get; set; }
    public string? PmtPDIStatus { get; set; }
    public string? HTVSignStatus { get; set; }
    public string? TCMSSignStatus { get; set; }
    public string? VIN { get; set; }
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentPdiDetailInputItem
{
    public string VIN { get; set; } = "";
    public string? CarId { get; set; }
    public string? StorageCodeInit { get; set; }
    public DateTime? StorageDateInit { get; set; }
    public string? StorageCodeOut { get; set; }
    public DateTime? StorageDateOut { get; set; }
    public string? DeliveryOrderNo { get; set; }
    public string? DealerCode { get; set; }
    public decimal PDINAmount { get; set; }
    public decimal PDIXAmount { get; set; }
    public decimal RXAmount { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? ActualSpec { get; set; }
    public string? ActualSpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? ColorExtNameVN { get; set; }
    public string? AssemblyStatus { get; set; }
    public string? Remark { get; set; }
}

public class PmtPaymentPdiCreateReq
{
    public string? PmtPDINo { get; set; }
    public DateTime PmtMonth { get; set; } = new(DateTime.Today.Year, DateTime.Today.Month, 1);
    public DateTime PmtPeriodStartDTime { get; set; } = DateTime.Today.AddDays(-6);
    public DateTime PmtPeriodEndDTime { get; set; } = DateTime.Today;
    public decimal VAT { get; set; } = 10m;
    public List<PmtPaymentPdiDetailInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Pmt_PaymentPDI (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class PmtPaymentPdiUpdateReq
{
    public DateTime? PmtMonth { get; set; }
    public DateTime? PmtPeriodStartDTime { get; set; }
    public DateTime? PmtPeriodEndDTime { get; set; }
    public decimal? VAT { get; set; }
    public List<PmtPaymentPdiDetailInputItem>? Details { get; set; }
}

public class PmtPaymentPdiESignReq
{
    public string PDIEContractFileName { get; set; } = "";
    public string RXEContractFileName { get; set; } = "";
}

public interface IPmtPaymentPdiService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<PmtPaymentPdi>> SearchAsync(PmtPaymentPdiSearchFilter filter);
    Task<PmtPaymentPdi?> GetByIdAsync(int id);
    Task<PmtPaymentPdi?> GetByNoAsync(string pmtPdiNo);
    Task<List<PmtPaymentPdiDetailInputItem>> GetVINForCreateAsync(DateTime start, DateTime end);
    Task<PmtPaymentPdi> CreateHQAsync(PmtPaymentPdiCreateReq req, string user);
    Task<PmtPaymentPdi> UpdateHQAsync(string pmtPdiNo, PmtPaymentPdiUpdateReq req, string user);
    Task<PmtPaymentPdi> Approve1HQAsync(string pmtPdiNo, string user);
    Task<PmtPaymentPdi> Approve2HQAsync(string pmtPdiNo, string user);
    Task<PmtPaymentPdi> RejectHQAsync(string pmtPdiNo, string user);
    Task<PmtPaymentPdi> TCMSESignHQAsync(string pmtPdiNo, PmtPaymentPdiESignReq req, string user);
    Task<PmtPaymentPdi> HTVESignHQAsync(string pmtPdiNo, PmtPaymentPdiESignReq req, string user);
    Task<PmtPaymentPdi> UploadFileInvoiceAsync(string pmtPdiNo, string kind, string filePath, string user);
    Task DeleteHQAsync(string pmtPdiNo, string user);
    Task<byte[]> ExportExcelAsync(PmtPaymentPdiSearchFilter filter);
}

public class PmtPaymentPdiService(AppDbContext db) : IPmtPaymentPdiService
{
    static PmtPaymentPdiService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}PDI";
        var existing = await db.PmtPaymentPdis.AsNoTracking()
            .Where(x => EF.Functions.Like(x.PmtPDINo, $"{prefix}%"))
            .Select(x => x.PmtPDINo).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<PmtPaymentPdi>> SearchAsync(PmtPaymentPdiSearchFilter f)
    {
        var q = db.PmtPaymentPdis.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.PmtPDINo))
        {
            var no = f.PmtPDINo.Trim();
            q = q.Where(x => x.PmtPDINo == no);
        }
        if (!string.IsNullOrWhiteSpace(f.PmtMonth) && DateTime.TryParse(f.PmtMonth.Trim() + "-01", out var pm))
            q = q.Where(x => x.PmtMonth.Year == pm.Year && x.PmtMonth.Month == pm.Month);
        if (!string.IsNullOrWhiteSpace(f.PmtPDIStatus))
        {
            var sts = f.PmtPDIStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => sts.Contains(x.PmtPDIStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus))
            q = q.Where(x => x.HTVSignStatus == f.HTVSignStatus.Trim());
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus))
            q = q.Where(x => x.TCMSSignStatus == f.TCMSSignStatus.Trim());
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var v = f.VIN.Trim();
            q = q.Where(x => x.Details.Any(d => d.VIN == v));
        }
        if (f.CreateDTimeFrom.HasValue)
            q = q.Where(x => x.CreateDTime >= f.CreateDTimeFrom.Value.Date);
        if (f.CreateDTimeTo.HasValue)
            q = q.Where(x => x.CreateDTime < f.CreateDTimeTo.Value.Date.AddDays(1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<PmtPaymentPdi>(items, total, idx, size);
    }

    public Task<PmtPaymentPdi?> GetByIdAsync(int id)
        => db.PmtPaymentPdis.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<PmtPaymentPdi?> GetByNoAsync(string pmtPdiNo)
    {
        var key = (pmtPdiNo ?? "").Trim();
        return db.PmtPaymentPdis.Include(x => x.Details)
            .FirstOrDefaultAsync(x => EF.Functions.Like(x.PmtPDINo, key));
    }

    public async Task<List<PmtPaymentPdiDetailInputItem>> GetVINForCreateAsync(DateTime start, DateTime end)
    {
        var paidVins = await db.PmtPaymentPdiDetails.AsNoTracking()
            .Where(d => d.PaymentPdi != null && d.PaymentPdi.PmtPDIStatus != PmtPaymentPdiConst.Status.Cancel && d.PaymentPdi.PmtPDIStatus != PmtPaymentPdiConst.Status.Rejected)
            .Select(d => d.VIN).Distinct().ToListAsync();

        var vins = await db.CarVins.AsNoTracking()
            .Where(v => !paidVins.Contains(v.VIN))
            .OrderBy(v => v.VIN).Take(20).ToListAsync();

        return vins.Select(v => new PmtPaymentPdiDetailInputItem
        {
            VIN = v.VIN,
            StorageCodeInit = v.StorageCodeInit,
            StorageDateInit = v.StoreDate,
            StorageCodeOut = v.StorageCodeCurrent,
            PDINAmount = 350_000m,
            PDIXAmount = 450_000m,
            RXAmount = 150_000m,
            ModelCode = v.ModelCode,
            ActualSpec = v.ActualSpec ?? v.SpecCode,
            ColorCode = v.ColorCode
        }).ToList();
    }

    public async Task<PmtPaymentPdi> CreateHQAsync(PmtPaymentPdiCreateReq req, string user)
    {
        var pmtNo = string.IsNullOrWhiteSpace(req.PmtPDINo) ? await GetSeqAsync() : req.PmtPDINo.Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(pmtNo))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_PmtPDINoIsEmpty", "Số thanh toán PDI không được trống.");
        if (req.VAT < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_VATLessThanZero", "Thuế suất VAT không được nhỏ hơn 0.");
        if (req.PmtPeriodEndDTime.Date < req.PmtPeriodStartDTime.Date)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_PmtPeriodStartGreaterThanEnd", "Kỳ thanh toán đến ngày phải >= từ ngày.");

        if (await db.PmtPaymentPdis.AnyAsync(x => EF.Functions.Like(x.PmtPDINo, pmtNo)))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoExist", $"Số thanh toán PDI '{pmtNo}' đã tồn tại.", 409);

        // PaymentPDI.cs:901 — Chỉ tạo được thanh toán khi mọi phiếu trước đó ở trạng thái F, C, R
        var unfinishedPrev = await db.PmtPaymentPdis.AsNoTracking()
            .FirstOrDefaultAsync(x => x.PmtPDIStatus != PmtPaymentPdiConst.Status.Finished
                                   && x.PmtPDIStatus != PmtPaymentPdiConst.Status.Cancel
                                   && x.PmtPDIStatus != PmtPaymentPdiConst.Status.Rejected);
        if (unfinishedPrev != null)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_InvalidPrevPmtPDIStatus",
                $"Chỉ tạo được thanh toán mới khi phiếu trước '{unfinishedPrev.PmtPDINo}' đã Hoàn tất (F) hoặc Hủy/Từ chối (hiện tại '{unfinishedPrev.PmtPDIStatus}').");

        // PaymentPDI.cs:842 — Kỳ thanh toán phải liên tiếp (LastEnd + 1 ngày)
        var lastPeriod = await db.PmtPaymentPdis.AsNoTracking()
            .Where(x => x.PmtPDIStatus != PmtPaymentPdiConst.Status.Cancel && x.PmtPDIStatus != PmtPaymentPdiConst.Status.Rejected)
            .OrderByDescending(x => x.PmtPeriodEndDTime)
            .FirstOrDefaultAsync();
        if (lastPeriod != null)
        {
            var expectedStart = lastPeriod.PmtPeriodEndDTime.Date.AddDays(1);
            if (req.PmtPeriodStartDTime.Date != expectedStart)
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_PmtPeriodNotContinuous",
                    $"Kỳ thanh toán mới phải bắt đầu từ '{expectedStart:yyyy-MM-dd}' (liền sau kỳ '{lastPeriod.PmtPDINo}' kết thúc ngày '{lastPeriod.PmtPeriodEndDTime:yyyy-MM-dd}').");
        }

        var details = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_Pmt_PaymentPDIDetailTblNotFound", "Danh sách VIN thanh toán PDI không được trống.");

        var now = DateTime.UtcNow;
        var entity = new PmtPaymentPdi
        {
            PmtPDINo = pmtNo,
            PmtMonth = new DateTime(req.PmtMonth.Year, req.PmtMonth.Month, 1),
            CreateDTime = now,
            CreateBy = user,
            PmtPeriodStartDTime = req.PmtPeriodStartDTime.Date,
            PmtPeriodEndDTime = req.PmtPeriodEndDTime.Date,
            VAT = req.VAT,
            HTVSignStatus = PmtPaymentPdiConst.SignStatus.Pending,
            TCMSSignStatus = PmtPaymentPdiConst.SignStatus.Pending,
            PmtPDIStatus = PmtPaymentPdiConst.Status.Pending,
            LogLUDateTime = now,
            LogLUBy = user
        };

        ApplyDetailsAndRecalc(entity, details, now, user);
        db.PmtPaymentPdis.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtPaymentPdi> UpdateHQAsync(string pmtPdiNo, PmtPaymentPdiUpdateReq req, string user)
    {
        var entity = await GetByNoAsync(pmtPdiNo)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", $"Không tìm thấy phiếu PDI '{pmtPdiNo}'.", 404);

        if (entity.PmtPDIStatus != PmtPaymentPdiConst.Status.Pending || entity.HTVSignStatus != "P" || entity.TCMSSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", $"Chỉ được sửa phiếu PDI ở trạng thái Chờ duyệt (P).");

        if (req.PmtMonth.HasValue) entity.PmtMonth = new DateTime(req.PmtMonth.Value.Year, req.PmtMonth.Value.Month, 1);
        if (req.PmtPeriodStartDTime.HasValue) entity.PmtPeriodStartDTime = req.PmtPeriodStartDTime.Value.Date;
        if (req.PmtPeriodEndDTime.HasValue) entity.PmtPeriodEndDTime = req.PmtPeriodEndDTime.Value.Date;
        if (entity.PmtPeriodEndDTime.Date < entity.PmtPeriodStartDTime.Date)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_PmtPeriodStartGreaterThanEnd", "Kỳ thanh toán đến ngày phải >= từ ngày.");
        if (req.VAT.HasValue)
        {
            if (req.VAT.Value < 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_Input_VATLessThanZero", "VAT không được nhỏ hơn 0.");
            entity.VAT = req.VAT.Value;
        }

        var now = DateTime.UtcNow;
        if (req.Details != null)
        {
            var valid = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
            if (valid.Count == 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Update_Input_Pmt_PaymentPDIDetailTblNotFound", "Danh sách VIN thanh toán PDI không được trống.");
            db.PmtPaymentPdiDetails.RemoveRange(entity.Details);
            entity.Details.Clear();
            ApplyDetailsAndRecalc(entity, valid, now, user, isUpdate: true);
        }

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtPaymentPdi> Approve1HQAsync(string pmtPdiNo, string user)
    {
        var entity = await GetByNoAsync(pmtPdiNo)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", $"Không tìm thấy phiếu PDI '{pmtPdiNo}'.", 404);
        if (entity.PmtPDIStatus != PmtPaymentPdiConst.Status.Pending || entity.HTVSignStatus != "P" || entity.TCMSSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", $"Phiếu '{entity.PmtPDINo}' phải ở trạng thái P để duyệt cấp 1.");

        var now = DateTime.UtcNow;
        entity.PmtPDIStatus = PmtPaymentPdiConst.Status.Approved1;
        entity.App1DTime = now;
        entity.App1By = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtPaymentPdi> Approve2HQAsync(string pmtPdiNo, string user)
    {
        var entity = await GetByNoAsync(pmtPdiNo)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", $"Không tìm thấy phiếu PDI '{pmtPdiNo}'.", 404);
        if (entity.PmtPDIStatus != PmtPaymentPdiConst.Status.Approved1 || entity.HTVSignStatus != "P" || entity.TCMSSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", $"Phiếu '{entity.PmtPDINo}' phải ở trạng thái A1 để duyệt cấp 2.");

        var now = DateTime.UtcNow;
        entity.PmtPDIStatus = PmtPaymentPdiConst.Status.Approved2;
        entity.App2DTime = now;
        entity.App2By = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtPaymentPdi> RejectHQAsync(string pmtPdiNo, string user)
    {
        var entity = await GetByNoAsync(pmtPdiNo)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", $"Không tìm thấy phiếu PDI '{pmtPdiNo}'.", 404);
        if (entity.PmtPDIStatus != PmtPaymentPdiConst.Status.Pending || entity.HTVSignStatus != "P" || entity.TCMSSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", $"Chỉ từ chối được phiếu PDI ở trạng thái P.");

        var now = DateTime.UtcNow;
        entity.PmtPDIStatus = PmtPaymentPdiConst.Status.Rejected;
        entity.RejectDTime = now;
        entity.RejectBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtPaymentPdi> TCMSESignHQAsync(string pmtPdiNo, PmtPaymentPdiESignReq req, string user)
    {
        var entity = await GetByNoAsync(pmtPdiNo)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", $"Không tìm thấy phiếu PDI '{pmtPdiNo}'.", 404);
        if (string.IsNullOrWhiteSpace(req.PDIEContractFileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_TCMSESign_Input_PDIEContractFileNameIsEmpty", "Tên file ký số PDI không được trống.");
        if (string.IsNullOrWhiteSpace(req.RXEContractFileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_TCMSESign_Input_RXEContractFileNameIsEmpty", "Tên file ký số RX không được trống.");
        if (entity.PmtPDIStatus != PmtPaymentPdiConst.Status.Approved2 || entity.HTVSignStatus != "P" || entity.TCMSSignStatus != "P")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", "TCMS ký yêu cầu PmtPDIStatus=A2, HTVSign=P, TCMSSign=P.");

        var now = DateTime.UtcNow;
        entity.TCMSSignStatus = PmtPaymentPdiConst.SignStatus.Approved;
        entity.TCMSSignDTime = now;
        entity.TCMSSignBy = user;
        entity.PDIFilePath = req.PDIEContractFileName.Trim();
        entity.RXFilePath = req.RXEContractFileName.Trim();
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtPaymentPdi> HTVESignHQAsync(string pmtPdiNo, PmtPaymentPdiESignReq req, string user)
    {
        var entity = await GetByNoAsync(pmtPdiNo)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", $"Không tìm thấy phiếu PDI '{pmtPdiNo}'.", 404);
        if (string.IsNullOrWhiteSpace(req.PDIEContractFileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_HTVESign_Input_PDIEContractFileNameIsEmpty", "Tên file ký số PDI không được trống.");
        if (string.IsNullOrWhiteSpace(req.RXEContractFileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_HTVESign_Input_RXEContractFileNameIsEmpty", "Tên file ký số RX không được trống.");
        if (entity.PmtPDIStatus != PmtPaymentPdiConst.Status.Approved2 || entity.HTVSignStatus != "P" || entity.TCMSSignStatus != "A")
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", "HTV ký yêu cầu PmtPDIStatus=A2, HTVSign=P và TCMSSign=A (TCMS phải ký trước).");

        var now = DateTime.UtcNow;
        entity.HTVSignStatus = PmtPaymentPdiConst.SignStatus.Approved;
        entity.HTVSignDTime = now;
        entity.HTVSignBy = user;
        entity.PmtPDIStatus = PmtPaymentPdiConst.Status.Finished;
        entity.PDIFilePath = req.PDIEContractFileName.Trim();
        if (!string.IsNullOrWhiteSpace(req.RXEContractFileName)) entity.RXFilePath = req.RXEContractFileName.Trim();
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtPaymentPdi> UploadFileInvoiceAsync(string pmtPdiNo, string kind, string filePath, string user)
    {
        var isRx = string.Equals(kind, "RX", StringComparison.OrdinalIgnoreCase);
        var entity = await GetByNoAsync(pmtPdiNo)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", $"Không tìm thấy phiếu PDI '{pmtPdiNo}'.", 404);
        if (entity.PmtPDIStatus != PmtPaymentPdiConst.Status.Finished)
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", $"Chỉ được upload hóa đơn khi phiếu PDI ở trạng thái Hoàn thành (F), hiện tại: '{entity.PmtPDIStatus}'.");
        if (string.IsNullOrWhiteSpace(filePath))
            throw new CarDomainException(
                isRx ? "ErridNDMSSales.Pmt_PaymentPDI_UploadFileInvoiceRX_Input_FileInvoiceNameIsEmpty"
                     : "ErridNDMSSales.Pmt_PaymentPDI_UploadFileInvoicePDI_Input_FileInvoiceNameIsEmpty",
                "Đường dẫn file hóa đơn không được trống.");
        if (!filePath.Trim().EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException(
                isRx ? "ErridNDMSSales.Pmt_PaymentPDI_UploadFileInvoiceRX_Input_InvalidFileType"
                     : "ErridNDMSSales.Pmt_PaymentPDI_UploadFileInvoicePDI_Input_InvalidFileType",
                "File hóa đơn chỉ chấp nhận định dạng .pdf.");

        var now = DateTime.UtcNow;
        if (isRx)
        {
            entity.RXFileInvPath = filePath.Trim();
            entity.RXFileInvUpDTime = now;
            entity.RXFileInvUpBy = user;
        }
        else
        {
            entity.PDIFileInvPath = filePath.Trim();
            entity.PDIFileInvUpDTime = now;
            entity.PDIFileInvUpBy = user;
        }
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteHQAsync(string pmtPdiNo, string user)
    {
        var entity = await GetByNoAsync(pmtPdiNo)
            ?? throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_PmtPDINoNotFound", $"Không tìm thấy phiếu PDI '{pmtPdiNo}'.", 404);
        if (entity.PmtPDIStatus is not (PmtPaymentPdiConst.Status.Pending or PmtPaymentPdiConst.Status.Rejected))
            throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_CheckDB_StatusNotMatched", $"Chỉ xóa được phiếu ở trạng thái P hoặc R.");

        db.PmtPaymentPdis.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(PmtPaymentPdiSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_PaymentPDI");
        var headers = new[] { "PmtPDINo", "PmtMonth", "PeriodStart", "PeriodEnd", "VAT(%)", "PDITotalAmount", "RXTotalAmount", "PmtPDIStatus", "TCMSSign", "HTVSign", "VIN", "PDINAmount", "PDIXAmount", "RXAmount" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }
        int row = 2;
        foreach (var m in data.Items)
        {
            foreach (var d in m.Details)
            {
                ws.Cells[row, 1].Value = m.PmtPDINo;
                ws.Cells[row, 2].Value = m.PmtMonth.ToString("yyyy-MM");
                ws.Cells[row, 3].Value = m.PmtPeriodStartDTime.ToString("yyyy-MM-dd");
                ws.Cells[row, 4].Value = m.PmtPeriodEndDTime.ToString("yyyy-MM-dd");
                ws.Cells[row, 5].Value = m.VAT;
                ws.Cells[row, 6].Value = m.PDITotalAmount;
                ws.Cells[row, 7].Value = m.RXTotalAmount;
                ws.Cells[row, 8].Value = PmtPaymentPdiConst.Status.Get(m.PmtPDIStatus);
                ws.Cells[row, 9].Value = m.TCMSSignStatus;
                ws.Cells[row, 10].Value = m.HTVSignStatus;
                ws.Cells[row, 11].Value = d.VIN;
                ws.Cells[row, 12].Value = d.PDINAmount;
                ws.Cells[row, 13].Value = d.PDIXAmount;
                ws.Cells[row, 14].Value = d.RXAmount;
                row++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private static void ApplyDetailsAndRecalc(PmtPaymentPdi entity, List<PmtPaymentPdiDetailInputItem> items, DateTime now, string user, bool isUpdate = false)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in items)
        {
            var vin = d.VIN.Trim().ToUpperInvariant();
            if (!seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.Pmt_PaymentPDI_Create_InvalidInputDetail", $"Trùng VIN '{vin}' trong bảng kê PDI.");
            if (d.PDINAmount < 0)
                throw new CarDomainException(isUpdate ? "ErridNDMSSales.Pmt_PaymentPDI_Update_Input_Detail_PDINAmountLessThanZero" : "ErridNDMSSales.Pmt_PaymentPDI_Create_Input_Detail_PDINAmountLessThanZero", $"PDINAmount cho VIN '{vin}' không được < 0.");
            if (d.PDIXAmount < 0)
                throw new CarDomainException(isUpdate ? "ErridNDMSSales.Pmt_PaymentPDI_Update_Input_Detail_PDIXAmountLessThanZero" : "ErridNDMSSales.Pmt_PaymentPDI_Create_Input_Detail_PDIXAmountLessThanZero", $"PDIXAmount cho VIN '{vin}' không được < 0.");
            if (d.RXAmount < 0)
                throw new CarDomainException(isUpdate ? "ErridNDMSSales.Pmt_PaymentPDI_Update_Input_Detail_RXAmountLessThanZero" : "ErridNDMSSales.Pmt_PaymentPDI_Create_Input_Detail_RXAmountLessThanZero", $"RXAmount cho VIN '{vin}' không được < 0.");
            var pdiAmt = d.PDINAmount + d.PDIXAmount;
            entity.Details.Add(new PmtPaymentPdiDetail
            {
                PmtPDINo = entity.PmtPDINo,
                VIN = vin,
                CarId = d.CarId?.Trim(),
                StorageCodeInit = d.StorageCodeInit?.Trim(),
                StorageDateInit = d.StorageDateInit,
                StorageCodeOut = d.StorageCodeOut?.Trim(),
                StorageDateOut = d.StorageDateOut,
                DeliveryOrderNo = d.DeliveryOrderNo?.Trim(),
                DealerCode = d.DealerCode?.Trim(),
                PDINAmount = d.PDINAmount,
                PDIXAmount = d.PDIXAmount,
                PDIAmount = pdiAmt,
                RXAmount = d.RXAmount,
                TotalAmount = pdiAmt + d.RXAmount,
                ModelCode = d.ModelCode?.Trim(),
                ModelName = d.ModelName?.Trim(),
                ActualSpec = d.ActualSpec?.Trim(),
                ActualSpecDescription = d.ActualSpecDescription?.Trim(),
                ColorCode = d.ColorCode?.Trim(),
                ColorExtNameVN = d.ColorExtNameVN?.Trim(),
                AssemblyStatus = d.AssemblyStatus?.Trim(),
                Remark = d.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
        entity.PDINTotalAmount = entity.Details.Sum(x => x.PDINAmount);
        entity.PDIXTotalAmount = entity.Details.Sum(x => x.PDIXAmount);
        entity.PDITotalAmount = entity.Details.Sum(x => x.PDIAmount);
        entity.RXTotalAmount = entity.Details.Sum(x => x.RXAmount);
    }
}
