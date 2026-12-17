using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Req_RequestInvoice — port 1:1 ReqRequestInvoiceController.Search.</summary>
public class ReqRequestInvoiceSearchFilter
{
    public string? ReqInvoiceNo { get; set; }
    public string? DealerCode { get; set; }
    public string? CustomerName { get; set; }
    public string? DlrContractNo { get; set; }
    public string? VIN { get; set; }
    public string? CtrCarId { get; set; }
    public string? InvoiceStatus { get; set; }
    public string? ReqInvoiceStatus { get; set; }
    public string? ReqInvoiceExportType { get; set; }
    public string? ReqInvoiceType { get; set; }
    public DateTime? CreateDTimeFrom { get; set; }
    public DateTime? CreateDTimeTo { get; set; }
    public DateTime? InvoiceDateFrom { get; set; }
    public DateTime? InvoiceDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class ReqRequestInvoiceDtlInputItem
{
    public string CtrCarId { get; set; } = "";
    public string VIN { get; set; } = "";
    public string? BrandName { get; set; } = "HYUNDAI";
    public string? CarType { get; set; }
    public decimal VAT { get; set; } = 10m;
    public decimal UPAfterVAT { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? ColorName { get; set; }
    public string? EngineNo { get; set; }
    public string? NumberOfSeats { get; set; }
    public string? ProductionYearActual { get; set; }
    public string? CQNo { get; set; }
    public string? FGFormNo { get; set; }
}

public class ReqRequestInvoicePrdInputItem
{
    public int Idx { get; set; }
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string? Unit { get; set; } = "Cái";
    public decimal Qty { get; set; } = 1m;
    public decimal VAT { get; set; } = 10m;
    public decimal UP { get; set; }
    public string FlagIsProduct { get; set; } = "1";
    public string FlagIsDiscount { get; set; } = "0";
}

public class ReqRequestInvoiceCreateReq
{
    public string? ReqInvoiceNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string ReqInvoiceType { get; set; } = ReqRequestInvoiceConst.InvoiceType.Base;
    public string ReqInvoiceExportType { get; set; } = ReqRequestInvoiceConst.ExportType.Before;
    public string? ReqInvoiceBaseNo { get; set; }
    public string? InvoiceBaseNo { get; set; }
    public string DlrContractNo { get; set; } = "";
    public string? SalesType { get; set; }
    public string CustomerCode { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string? CustomerType { get; set; } = "INDIVIDUAL";
    public string? CustomerAddress { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerPhone { get; set; }
    public string? MST { get; set; }
    public string? TInvoiceCode { get; set; } = "1C26TYY";
    public string FlagIsQInvoice { get; set; } = "0";
    public string FlagPDI { get; set; } = "1";
    public string? ReasonNotPDI { get; set; }
    public string? Remark { get; set; }
    public List<ReqRequestInvoiceDtlInputItem> Details { get; set; } = [];
    public List<ReqRequestInvoicePrdInputItem> Products { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Req_RequestInvoice (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class ReqRequestInvoiceUpdateReq
{
    public string? CustomerName { get; set; }
    public string? CustomerAddress { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerPhone { get; set; }
    public string? MST { get; set; }
    public string? TInvoiceCode { get; set; }
    public string? FlagPDI { get; set; }
    public string? ReasonNotPDI { get; set; }
    public string? Remark { get; set; }
    public List<ReqRequestInvoiceDtlInputItem>? Details { get; set; }
    public List<ReqRequestInvoicePrdInputItem>? Products { get; set; }
}

public record ReqRequestInvoiceOtherReq(string InvoiceCode, string InvoiceNo, DateTime InvoiceDate, string FormNo, string InvoiceFileName, string? InvoiceSign);

public interface IReqRequestInvoiceService
{
    Task<string> GetSeqForReqInvoiceAsync(string dealerCode);
    Task<PagedResult<ReqRequestInvoice>> SearchAsync(ReqRequestInvoiceSearchFilter filter);
    Task<ReqRequestInvoice?> GetByIdAsync(int id);
    Task<ReqRequestInvoice?> GetByReqInvoiceNoAsync(string reqInvoiceNo);
    Task<ReqRequestInvoice> CreateBaseAsync(ReqRequestInvoiceCreateReq req, string user);
    Task<ReqRequestInvoice> CreateAdjustedAsync(ReqRequestInvoiceCreateReq req, string user);
    Task<ReqRequestInvoice> CreateReplacedAsync(ReqRequestInvoiceCreateReq req, string user);
    Task<ReqRequestInvoice> UpdateAsync(string reqInvoiceNo, ReqRequestInvoiceUpdateReq req, string user);
    Task<ReqRequestInvoice> UpdatePrdAsync(string reqInvoiceNo, List<ReqRequestInvoicePrdInputItem> products, string user);
    Task DeleteAsync(string reqInvoiceNo, string user);
    Task<ReqRequestInvoice> AddInvoiceDraftAsync(string reqInvoiceNo, string user);
    Task<ReqRequestInvoice> DeleteInvoiceDraftAsync(string reqInvoiceNo, string user);
    Task<ReqRequestInvoice> AddInvoiceAsync(string reqInvoiceNo, string user);
    Task<ReqRequestInvoice> UpdInvoiceOtherAsync(string reqInvoiceNo, ReqRequestInvoiceOtherReq req, string user);
    Task<ReqRequestInvoice> SignAndSentTCTAsync(string reqInvoiceNo, string user);
    Task<ReqRequestInvoice> CancelAsync(string reqInvoiceNo, string? reason, string user);
    Task<bool> CheckPDIAsync(string reqInvoiceNo);
    Task<byte[]> ExportExcelAsync(ReqRequestInvoiceSearchFilter filter);
    byte[] ExportTplPrdExcel();
}

public class ReqRequestInvoiceService(AppDbContext db) : IReqRequestInvoiceService
{
    static ReqRequestInvoiceService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqForReqInvoiceAsync(string dealerCode)
    {
        var prefix = $"{DateTime.Now:yyMM}XHD";
        var existing = await db.ReqRequestInvoices.AsNoTracking()
            .Where(x => EF.Functions.Like(x.ReqInvoiceNo, $"{prefix}%"))
            .Select(x => x.ReqInvoiceNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<ReqRequestInvoice>> SearchAsync(ReqRequestInvoiceSearchFilter f)
    {
        var q = db.ReqRequestInvoices.AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.Products)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.ReqInvoiceNo))
        {
            var key = f.ReqInvoiceNo.Trim();
            q = q.Where(x => x.ReqInvoiceNo == key);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dls = f.DealerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (dls.Length > 0) q = q.Where(x => dls.Contains(x.DealerCode));
        }
        if (!string.IsNullOrWhiteSpace(f.CustomerName))
        {
            var pat = $"%{f.CustomerName.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerName, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrContractNo))
        {
            var pat = $"%{f.DlrContractNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DlrContractNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.InvoiceStatus))
        {
            var sts = f.InvoiceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => x.InvoiceStatus != null && sts.Contains(x.InvoiceStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.ReqInvoiceStatus))
        {
            var sts = f.ReqInvoiceStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => sts.Contains(x.ReqInvoiceStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.ReqInvoiceExportType))
        {
            var ets = f.ReqInvoiceExportType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (ets.Length > 0) q = q.Where(x => ets.Contains(x.ReqInvoiceExportType));
        }
        if (!string.IsNullOrWhiteSpace(f.ReqInvoiceType))
        {
            var t = f.ReqInvoiceType.Trim();
            q = q.Where(x => x.ReqInvoiceType == t);
        }
        if (f.CreateDTimeFrom.HasValue)
        {
            var d = f.CreateDTimeFrom.Value.Date;
            q = q.Where(x => x.CreateDTime >= d);
        }
        if (f.CreateDTimeTo.HasValue)
        {
            var d = f.CreateDTimeTo.Value.Date.AddDays(1);
            q = q.Where(x => x.CreateDTime < d);
        }
        if (f.InvoiceDateFrom.HasValue)
        {
            var d = f.InvoiceDateFrom.Value.Date;
            q = q.Where(x => x.InvoiceDate >= d);
        }
        if (f.InvoiceDateTo.HasValue)
        {
            var d = f.InvoiceDateTo.Value.Date.AddDays(1);
            q = q.Where(x => x.InvoiceDate < d);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.CtrCarId))
        {
            var pat = $"%{f.CtrCarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CtrCarId, pat)));
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id).Skip(pageIndex * pageSize).Take(pageSize).AsNoTracking().ToListAsync();
        return new PagedResult<ReqRequestInvoice>(items, total, pageIndex, pageSize);
    }

    public Task<ReqRequestInvoice?> GetByIdAsync(int id)
        => db.ReqRequestInvoices.AsNoTracking().Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.Id == id);

    public Task<ReqRequestInvoice?> GetByReqInvoiceNoAsync(string reqInvoiceNo)
    {
        if (string.IsNullOrWhiteSpace(reqInvoiceNo))
            throw new CarDomainException("ErridNDMSSales.ReqRequestInvoiceGetByReqInvoiceNo_InvalidReqInvoiceNo", "Số đề nghị ReqInvoiceNo không được để trống.");
        var key = reqInvoiceNo.Trim();
        return db.ReqRequestInvoices.AsNoTracking().Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
    }

    public Task<ReqRequestInvoice> CreateBaseAsync(ReqRequestInvoiceCreateReq req, string user)
        => CreateCoreAsync(req, ReqRequestInvoiceConst.InvoiceType.Base, "ErridNDMSSales.ReqRequestInvoiceCreateBase_ReqInvoiceTypeNotMatch", user);

    public Task<ReqRequestInvoice> CreateAdjustedAsync(ReqRequestInvoiceCreateReq req, string user)
        => CreateCoreAsync(req, ReqRequestInvoiceConst.InvoiceType.Adjusted, "ErridNDMSSales.ReqRequestInvoiceCreateAdjusted_ReqInvoiceTypeNotMatch", user);

    public Task<ReqRequestInvoice> CreateReplacedAsync(ReqRequestInvoiceCreateReq req, string user)
        => CreateCoreAsync(req, ReqRequestInvoiceConst.InvoiceType.Replaced, "ErridNDMSSales.ReqRequestInvoiceCreateReplaced_ReqInvoiceTypeNotMatch", user);

    private async Task<ReqRequestInvoice> CreateCoreAsync(ReqRequestInvoiceCreateReq req, string expectedType, string typeErrCode, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_Create", "Dữ liệu đề nghị xuất hóa đơn không hợp lệ.");

        var reqType = (req.ReqInvoiceType ?? expectedType).Trim().ToUpperInvariant();
        if (reqType != expectedType)
            throw new CarDomainException(typeErrCode, $"ReqInvoiceType '{reqType}' không khớp loại '{expectedType}'.");

        var exportType = (req.ReqInvoiceExportType ?? "").Trim().ToUpperInvariant();
        if (exportType != ReqRequestInvoiceConst.ExportType.Before && exportType != ReqRequestInvoiceConst.ExportType.After)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CreateX_ReqInvoiceExportTypeInvalid", $"Loại xuất hóa đơn '{exportType}' không hợp lệ (chỉ nhận BEFORE hoặc AFTER).");

        if (string.IsNullOrWhiteSpace(req.DealerCode) || string.IsNullOrWhiteSpace(req.DlrContractNo) || string.IsNullOrWhiteSpace(req.CustomerCode) || string.IsNullOrWhiteSpace(req.CustomerName))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_Create", "DealerCode, DlrContractNo, CustomerCode và CustomerName không được để trống.");

        var salesType = req.SalesType?.Trim();
        if (string.Equals(salesType, "F7", StringComparison.OrdinalIgnoreCase) && exportType != ReqRequestInvoiceConst.ExportType.Before)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CreateX_ReqInvoiceExportTypeMustBeBeforeForSellToDealer", "Hợp đồng bán ngang (F7) chỉ được chọn loại Xuất trước (BEFORE).");

        // Quy tắc PDI theo ReqInvoice.cs:2006-2110
        var flagPdi = (req.FlagPDI ?? "1").Trim() == "0" ? "0" : "1";
        var reasonNotPdi = req.ReasonNotPDI?.Trim();
        if (exportType == ReqRequestInvoiceConst.ExportType.After)
        {
            flagPdi = "1";
            reasonNotPdi = null;
        }
        else if (string.Equals(salesType, "F7", StringComparison.OrdinalIgnoreCase))
        {
            flagPdi = "0";
            reasonNotPdi = "Giao dịch bán ngang";
        }
        else if (flagPdi == "1")
        {
            reasonNotPdi = null;
        }
        else if (string.IsNullOrWhiteSpace(reasonNotPdi))
        {
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CreateX_ReasonNotPDIIsEmpty", "Không qua PDI (FlagPDI=0) thì bắt buộc nhập ReasonNotPDI.");
        }

        if (reqType is ReqRequestInvoiceConst.InvoiceType.Adjusted or ReqRequestInvoiceConst.InvoiceType.Replaced)
        {
            var baseNo = (req.ReqInvoiceBaseNo ?? "").Trim();
            if (string.IsNullOrWhiteSpace(baseNo))
                throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CreateX_ReqInvoiceBaseNoExist", "Hóa đơn điều chỉnh/thay thế bắt buộc có ReqInvoiceBaseNo.");
            var baseEntity = await db.ReqRequestInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.ReqInvoiceNo == baseNo);
            if (baseEntity == null)
                throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị gốc '{baseNo}'.", 404);
            if (!string.IsNullOrWhiteSpace(req.InvoiceBaseNo) && baseEntity.InvoiceNo != req.InvoiceBaseNo.Trim())
                throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CreateX_InvoiceBaseNoNotMatch", $"InvoiceBaseNo '{req.InvoiceBaseNo}' không khớp số hóa đơn gốc '{baseEntity.InvoiceNo}'.");
        }

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CreateX_RequestInvoiceDtlNotFound", "Danh sách chi tiết xe (Req_RequestInvoiceDtl) không được để trống.");

        var reqInvoiceNo = string.IsNullOrWhiteSpace(req.ReqInvoiceNo)
            ? await GetSeqForReqInvoiceAsync(req.DealerCode)
            : req.ReqInvoiceNo.Trim();

        if (await db.ReqRequestInvoices.AnyAsync(x => x.ReqInvoiceNo == reqInvoiceNo))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceExist", $"Số đề nghị '{reqInvoiceNo}' đã tồn tại.", 409);

        var now = DateTime.Now;
        var details = await BuildDetailsAsync(reqInvoiceNo, req.Details, user, now);
        var products = BuildProducts(reqInvoiceNo, req.Products ?? [], isUpdate: false, user, now);

        var entity = new ReqRequestInvoice
        {
            ReqInvoiceNo = reqInvoiceNo,
            DealerCode = req.DealerCode.Trim(),
            DealerName = req.DealerName?.Trim(),
            ReqInvoiceType = reqType,
            ReqInvoiceTypeName = ReqRequestInvoiceConst.InvoiceType.Labels.GetValueOrDefault(reqType, reqType),
            ReqInvoiceExportType = exportType,
            ReqInvoiceBaseNo = req.ReqInvoiceBaseNo?.Trim(),
            InvoiceBaseNo = req.InvoiceBaseNo?.Trim(),
            DlrContractNo = req.DlrContractNo.Trim(),
            SalesType = salesType,
            CustomerCode = req.CustomerCode.Trim(),
            CustomerName = req.CustomerName.Trim(),
            CustomerType = string.IsNullOrWhiteSpace(req.CustomerType) ? "INDIVIDUAL" : req.CustomerType.Trim(),
            CustomerAddress = req.CustomerAddress?.Trim(),
            CustomerEmail = req.CustomerEmail?.Trim(),
            CustomerPhone = req.CustomerPhone?.Trim(),
            MST = req.MST?.Trim(),
            TInvoiceCode = string.IsNullOrWhiteSpace(req.TInvoiceCode) ? "1C26TYY" : req.TInvoiceCode.Trim(),
            Remark = req.Remark?.Trim(),
            ReqInvoiceStatus = ReqRequestInvoiceConst.Status.Pending,
            ReqInvoiceStatusName = ReqRequestInvoiceConst.Status.Get(ReqRequestInvoiceConst.Status.Pending),
            FlagInvoice = "0",
            FlagIsQInvoice = (req.FlagIsQInvoice ?? "0").Trim() == "1" ? "1" : "0",
            FlagPDI = flagPdi,
            ReasonNotPDI = reasonNotPdi,
            CreateDTime = now,
            CreateBy = user,
            LogLUDTime = now,
            LogLUBy = user,
            Details = details,
            Products = products
        };
        RecalculateTotals(entity);

        db.ReqRequestInvoices.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<ReqRequestInvoice> UpdateAsync(string reqInvoiceNo, ReqRequestInvoiceUpdateReq req, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.ReqInvoiceExportType == ReqRequestInvoiceConst.ExportType.After)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdateX_ReqInvoiceExportTypeNotAllowUpdate", "Đề nghị loại Xuất sau (AFTER) không được sửa.", 409);

        if (HasInvoiceDraft(entity))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdateX_InvoiceDraftExist", "Đề nghị đang có hóa đơn nháp trên QInvoice, phải xóa nháp trước khi sửa.", 409);

        if (entity.FlagInvoice == "1")
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceStatusNotMatched", "Đề nghị đã xuất hóa đơn, không được sửa.", 409);

        var now = DateTime.Now;
        entity.CustomerName = string.IsNullOrWhiteSpace(req.CustomerName) ? entity.CustomerName : req.CustomerName.Trim();
        entity.CustomerAddress = req.CustomerAddress ?? entity.CustomerAddress;
        entity.CustomerEmail = req.CustomerEmail ?? entity.CustomerEmail;
        entity.CustomerPhone = req.CustomerPhone ?? entity.CustomerPhone;
        entity.MST = req.MST ?? entity.MST;
        entity.TInvoiceCode = string.IsNullOrWhiteSpace(req.TInvoiceCode) ? entity.TInvoiceCode : req.TInvoiceCode.Trim();
        entity.Remark = req.Remark ?? entity.Remark;

        if (!string.IsNullOrWhiteSpace(req.FlagPDI))
        {
            var flagPdi = req.FlagPDI.Trim() == "0" ? "0" : "1";
            if (flagPdi == "0")
            {
                var reason = req.ReasonNotPDI ?? entity.ReasonNotPDI;
                if (string.IsNullOrWhiteSpace(reason))
                    throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdateX_ReasonNotPDIIsEmpty", "Không qua PDI bắt buộc nhập ReasonNotPDI.");
                entity.FlagPDI = "0";
                entity.ReasonNotPDI = reason.Trim();
            }
            else
            {
                entity.FlagPDI = "1";
                entity.ReasonNotPDI = null;
            }
        }
        else if (req.ReasonNotPDI != null && entity.FlagPDI == "0")
        {
            entity.ReasonNotPDI = req.ReasonNotPDI.Trim();
        }

        if (req.Details != null)
        {
            if (req.Details.Count == 0)
                throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdateX_RequestInvoiceDtlNotFound", "Chi tiết xe không được để trống.");
            db.ReqRequestInvoiceDetails.RemoveRange(entity.Details);
            entity.Details = await BuildDetailsAsync(entity.ReqInvoiceNo, req.Details, user, now, isUpdate: true);
        }
        if (req.Products != null)
        {
            db.ReqRequestInvoiceProducts.RemoveRange(entity.Products);
            entity.Products = BuildProducts(entity.ReqInvoiceNo, req.Products, isUpdate: true, user, now);
        }

        RecalculateTotals(entity);
        entity.LogLUDTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<ReqRequestInvoice> UpdatePrdAsync(string reqInvoiceNo, List<ReqRequestInvoicePrdInputItem> products, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.ReqInvoiceStatus != ReqRequestInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceStatusNotMatched", "Chỉ được cập nhật hàng hóa khi đề nghị ở trạng thái Mới tạo (P).", 409);

        if (entity.ReqInvoiceExportType == ReqRequestInvoiceConst.ExportType.After)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdatePrdX_ReqInvoiceExportTypeNotAllowUpdatePrd", "Đề nghị loại Xuất sau không được cập nhật hàng hóa.", 409);
        if (HasInvoiceDraft(entity))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdatePrdX_InvoiceDraftExist", "Đề nghị đang có hóa đơn nháp, phải xóa nháp trước khi cập nhật hàng hóa.", 409);
        if (entity.InvoiceStatus == ReqRequestInvoiceConst.InvoiceStatus.Issued)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdatePrdX_InvoiceStatusNotAllowUpdatePrd", "Hóa đơn đã phát hành, không được sửa hàng hóa.", 409);

        var now = DateTime.Now;
        db.ReqRequestInvoiceProducts.RemoveRange(entity.Products);
        entity.Products = BuildProducts(entity.ReqInvoiceNo, products ?? [], isUpdate: true, user, now);
        RecalculateTotals(entity);
        entity.LogLUDTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(string reqInvoiceNo, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.ReqInvoiceExportType == ReqRequestInvoiceConst.ExportType.After)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_DeleteX_ReqInvoiceExportTypeNotAllowDelete", "Đề nghị loại Xuất sau không được xóa.", 409);
        if (HasInvoiceDraft(entity))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_DeleteX_InvoiceDraftExist", "Đề nghị đang có hóa đơn nháp, phải xóa nháp trước.", 409);
        if (entity.FlagInvoice == "1" || entity.ReqInvoiceStatus != ReqRequestInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceStatusNotMatched", $"Chỉ được xóa đề nghị ở trạng thái Mới tạo (P) và chưa xuất hóa đơn.", 409);

        db.ReqRequestInvoices.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<ReqRequestInvoice> AddInvoiceDraftAsync(string reqInvoiceNo, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.ReqInvoiceStatus != ReqRequestInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceStatusNotMatched", "Chỉ được tạo hóa đơn nháp khi đề nghị ở trạng thái Mới tạo (P).", 409);
        if (entity.FlagInvoice == "1")
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_SaveInvoiceDraftX_FlagInvoiceNotMatch", "Đề nghị đã phát hành hóa đơn.", 409);
        if (HasInvoiceDraft(entity))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_SaveInvoiceDraftX_InvoiceDraftExist", $"Đề nghị '{key}' đã có hóa đơn nháp '{entity.InvoiceCode}'.", 409);
        if (string.IsNullOrWhiteSpace(entity.TInvoiceCode))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_SaveInvoiceDraftX_TInvoiceCodeNotFound", "Chưa cấu hình mẫu hóa đơn TInvoiceCode.");

        var now = DateTime.Now;
        entity.InvoiceCode = $"DRAFT-{now:yyyyMMddHHmmss}-{entity.Id}";
        entity.InvoiceStatus = ReqRequestInvoiceConst.InvoiceStatus.Pending;
        entity.InvoiceStatusName = ReqRequestInvoiceConst.InvoiceStatus.Get(entity.InvoiceStatus);
        entity.InvoiceDTime = now;
        entity.InvoiceBy = user;
        entity.LogLUDTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<ReqRequestInvoice> DeleteInvoiceDraftAsync(string reqInvoiceNo, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.ReqInvoiceStatus != ReqRequestInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceStatusNotMatched", "Chỉ được xóa hóa đơn nháp khi đề nghị ở trạng thái Mới tạo (P).", 409);
        if (!HasInvoiceDraft(entity))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_SaveInvoiceDraftX_InvoiceDraftNotFound", $"Đề nghị '{key}' không có hóa đơn nháp để xóa.", 409);

        var now = DateTime.Now;
        entity.InvoiceCode = null;
        entity.InvoiceStatus = null;
        entity.InvoiceStatusName = null;
        entity.LogLUDTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<ReqRequestInvoice> AddInvoiceAsync(string reqInvoiceNo, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.ReqInvoiceStatus != ReqRequestInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceStatusNotMatched", "Chỉ được phát hành hóa đơn khi đề nghị ở trạng thái Mới tạo (P).", 409);
        if (entity.FlagInvoice == "1")
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_AddInvoiceX_FlagInvoiceNotMatch", "Đề nghị đã xuất hóa đơn rồi.", 409);
        if (string.IsNullOrWhiteSpace(entity.TInvoiceCode))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_AddInvoiceX_TInvoiceCodeNotFound", "Chưa có mẫu hóa đơn TInvoiceCode.");

        var now = DateTime.Now;
        var nextNo = (await db.ReqRequestInvoices.AsNoTracking().CountAsync(x => x.InvoiceNo != null)) + 1;
        entity.InvoiceCode = string.IsNullOrWhiteSpace(entity.InvoiceCode) ? $"QINV-{now:yyyyMM}-{entity.Id:D4}" : entity.InvoiceCode;
        entity.InvoiceNo = $"{nextNo:D7}";
        entity.InvoiceDate = now.Date;
        entity.InvoiceSign = "1";
        entity.FormNo = entity.TInvoiceCode;
        entity.FlagInvoice = "1";
        entity.FlagIsQInvoice = "1";
        entity.InvoiceStatus = ReqRequestInvoiceConst.InvoiceStatus.Issued;
        entity.InvoiceStatusName = ReqRequestInvoiceConst.InvoiceStatus.Get(entity.InvoiceStatus);
        entity.ReqInvoiceStatus = entity.ReqInvoiceType switch
        {
            ReqRequestInvoiceConst.InvoiceType.Adjusted => ReqRequestInvoiceConst.Status.Adjusted,
            ReqRequestInvoiceConst.InvoiceType.Replaced => ReqRequestInvoiceConst.Status.Replaced,
            _ => ReqRequestInvoiceConst.Status.Issued
        };
        entity.ReqInvoiceStatusName = ReqRequestInvoiceConst.Status.Get(entity.ReqInvoiceStatus);
        entity.InvoiceDTime ??= now;
        entity.InvoiceBy ??= user;
        entity.IssuedDTime = now;
        entity.IssuedBy = user;
        if (entity.ReqInvoiceType == ReqRequestInvoiceConst.InvoiceType.Adjusted)
        {
            entity.AdjustedDTime = now;
            entity.AdjustedBy = user;
        }
        else if (entity.ReqInvoiceType == ReqRequestInvoiceConst.InvoiceType.Replaced)
        {
            entity.ReplacedDTime = now;
            entity.ReplacedBy = user;
        }
        entity.LogLUDTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.ReqInvoiceDtlStatus = entity.ReqInvoiceStatus;
            d.LogLUDTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<ReqRequestInvoice> UpdInvoiceOtherAsync(string reqInvoiceNo, ReqRequestInvoiceOtherReq req, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        if (string.IsNullOrWhiteSpace(key))
            throw new CarDomainException("ErridNDMSSales.ReqRequestInvoiceUpdInvoiceOther_ReqInvoiceNoIsNotNull", "Số đề nghị không được để trống.");
        if (string.IsNullOrWhiteSpace(req.InvoiceCode))
            throw new CarDomainException("ErridNDMSSales.ReqRequestInvoiceUpdInvoiceOther_InvoiceCodeIsNotNull", "Mã tra cứu InvoiceCode không được để trống.");
        if (string.IsNullOrWhiteSpace(req.InvoiceNo))
            throw new CarDomainException("ErridNDMSSales.ReqRequestInvoiceUpdInvoiceOther_InvoiceNoIsNotNull", "Số hóa đơn InvoiceNo không được để trống.");
        if (string.IsNullOrWhiteSpace(req.FormNo))
            throw new CarDomainException("ErridNDMSSales.ReqRequestInvoiceUpdInvoiceOther_FormNoIsNotNull", "Ký hiệu hóa đơn FormNo không được để trống.");
        if (string.IsNullOrWhiteSpace(req.InvoiceFileName))
            throw new CarDomainException("ErridNDMSSales.ReqRequestInvoiceUpdInvoiceOther_InvoiceFileNameIsNotNull", "Tên file hóa đơn không được để trống.");

        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.ReqInvoiceStatus != ReqRequestInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceStatusNotMatched", "Chỉ được cập nhật hóa đơn ngoài khi đề nghị ở trạng thái Mới tạo (P).", 409);
        if (entity.FlagInvoice == "1")
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdInvoiceOtherX_FlagInvoiceNotMatch", "Đề nghị đã phát hành hóa đơn.", 409);
        if (entity.FlagIsQInvoice == "1")
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdInvoiceOtherX_FlagIsQInvoiceNotMatch", "Đề nghị sử dụng QInvoice, không thể cập nhật hóa đơn ngoài.", 409);
        if (HasInvoiceDraft(entity))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_UpdInvoiceOtherX_InvoiceDraftExist", "Đề nghị đang có hóa đơn nháp QInvoice, phải xóa nháp trước.", 409);

        var now = DateTime.Now;
        entity.FlagIsQInvoice = "0";
        entity.FlagInvoice = "1";
        entity.InvoiceCode = req.InvoiceCode.Trim();
        entity.InvoiceNo = req.InvoiceNo.Trim();
        entity.InvoiceDate = req.InvoiceDate.Date;
        entity.FormNo = req.FormNo.Trim();
        entity.InvoiceSign = req.InvoiceSign?.Trim() ?? "1";
        entity.InvoiceFileName = req.InvoiceFileName.Trim();
        entity.InvoiceFilePath = $"/files/invoices/{entity.InvoiceFileName}";
        entity.InvoiceFileUrl = $"/files/invoices/{entity.InvoiceFileName}";
        entity.InvoiceStatus = ReqRequestInvoiceConst.InvoiceStatus.Issued;
        entity.InvoiceStatusName = ReqRequestInvoiceConst.InvoiceStatus.Get(entity.InvoiceStatus);
        entity.ReqInvoiceStatus = ReqRequestInvoiceConst.Status.Issued;
        entity.ReqInvoiceStatusName = ReqRequestInvoiceConst.Status.Get(entity.ReqInvoiceStatus);
        entity.IssuedDTime = now;
        entity.IssuedBy = user;
        entity.LogLUDTime = now;
        entity.LogLUBy = user;
        foreach (var d in entity.Details)
        {
            d.ReqInvoiceDtlStatus = entity.ReqInvoiceStatus;
            d.LogLUDTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<ReqRequestInvoice> SignAndSentTCTAsync(string reqInvoiceNo, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.FlagInvoice != "1" || string.IsNullOrWhiteSpace(entity.InvoiceNo))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_SignAndSentTCT", "Phải phát hành cấp số hóa đơn trước khi ký và gửi thuế.", 409);

        var now = DateTime.Now;
        entity.InvoiceStatus = ReqRequestInvoiceConst.InvoiceStatus.SentTCT;
        entity.InvoiceStatusName = ReqRequestInvoiceConst.InvoiceStatus.Get(entity.InvoiceStatus);
        entity.LogLUDTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<ReqRequestInvoice> CancelAsync(string reqInvoiceNo, string? reason, string user)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.Include(x => x.Details).Include(x => x.Products).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.ReqInvoiceExportType == ReqRequestInvoiceConst.ExportType.After)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CancelX_ReqInvoiceExportTypeNotAllowCancel", "Đề nghị loại Xuất sau (AFTER) không được hủy.", 409);

        if (HasInvoiceDraft(entity))
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CancelX_InvoiceDraftExist", "Đề nghị đang có hóa đơn nháp, phải xóa nháp trước khi hủy.", 409);

        var now = DateTime.Now;
        entity.ReqInvoiceStatus = ReqRequestInvoiceConst.Status.Reject;
        entity.ReqInvoiceStatusName = ReqRequestInvoiceConst.Status.Get(entity.ReqInvoiceStatus);
        entity.InvoiceStatus = ReqRequestInvoiceConst.InvoiceStatus.Canceled;
        entity.InvoiceStatusName = ReqRequestInvoiceConst.InvoiceStatus.Get(entity.InvoiceStatus);
        if (!string.IsNullOrWhiteSpace(reason)) entity.InvoiceError = reason.Trim();
        entity.RejectDTime = now;
        entity.RejectBy = user;
        entity.LogLUDTime = now;
        entity.LogLUBy = user;
        foreach (var d in entity.Details)
        {
            d.ReqInvoiceDtlStatus = ReqRequestInvoiceConst.Status.Reject;
            d.LogLUDTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> CheckPDIAsync(string reqInvoiceNo)
    {
        var key = (reqInvoiceNo ?? "").Trim();
        var entity = await db.ReqRequestInvoices.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.ReqInvoiceNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Req_RequestInvoice_CheckDB_ReqInvoiceNotFound", $"Không tìm thấy đề nghị '{key}'.", 404);

        if (entity.FlagPDI != "1") return true;
        foreach (var d in entity.Details)
        {
            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.VIN == d.VIN);
            if (car != null && car.DeliveryStatus == CarCarConst.Stage.Pending)
                return false;
        }
        return true;
    }

    public async Task<byte[]> ExportExcelAsync(ReqRequestInvoiceSearchFilter filter)
    {
        var res = await SearchAsync(new ReqRequestInvoiceSearchFilter
        {
            ReqInvoiceNo = filter.ReqInvoiceNo,
            DealerCode = filter.DealerCode,
            CustomerName = filter.CustomerName,
            DlrContractNo = filter.DlrContractNo,
            VIN = filter.VIN,
            InvoiceStatus = filter.InvoiceStatus,
            ReqInvoiceStatus = filter.ReqInvoiceStatus,
            ReqInvoiceExportType = filter.ReqInvoiceExportType,
            ReqInvoiceType = filter.ReqInvoiceType,
            PageIndex = 0,
            PageSize = 200
        });

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Req_RequestInvoice");
        string[] headers = ["STT", "ReqInvoiceNo", "DealerCode", "ReqInvoiceType", "ExportType", "DlrContractNo", "CustomerName", "MST", "InvoiceNo", "InvoiceStatus", "ReqInvoiceStatus", "TotalTPAfterVAT", "CtrCarId", "VIN"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        int r = 2, stt = 0;
        foreach (var h in res.Items)
        {
            foreach (var d in h.Details)
            {
                stt++;
                ws.Cells[r, 1].Value = stt;
                ws.Cells[r, 2].Value = h.ReqInvoiceNo;
                ws.Cells[r, 3].Value = h.DealerCode;
                ws.Cells[r, 4].Value = h.ReqInvoiceType;
                ws.Cells[r, 5].Value = h.ReqInvoiceExportType;
                ws.Cells[r, 6].Value = h.DlrContractNo;
                ws.Cells[r, 7].Value = h.CustomerName;
                ws.Cells[r, 8].Value = h.MST;
                ws.Cells[r, 9].Value = h.InvoiceNo;
                ws.Cells[r, 10].Value = h.InvoiceStatus;
                ws.Cells[r, 11].Value = h.ReqInvoiceStatus;
                ws.Cells[r, 12].Value = h.TotalTPAfterVAT;
                ws.Cells[r, 13].Value = d.CtrCarId;
                ws.Cells[r, 14].Value = d.VIN;
                r++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    public byte[] ExportTplPrdExcel()
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Template_Product");
        string[] headers = ["Idx", "ProductCode", "ProductName", "Unit", "Qty", "VAT", "UP", "FlagIsProduct", "FlagIsDiscount"];
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        ws.Cells[2, 1].Value = 1;
        ws.Cells[2, 2].Value = "PK-PHIMCACHNHIET";
        ws.Cells[2, 3].Value = "Dán phim cách nhiệt";
        ws.Cells[2, 4].Value = "Bộ";
        ws.Cells[2, 5].Value = 1;
        ws.Cells[2, 6].Value = 10;
        ws.Cells[2, 7].Value = 5000000;
        ws.Cells[2, 8].Value = "1";
        ws.Cells[2, 9].Value = "0";
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private static bool HasInvoiceDraft(ReqRequestInvoice e)
        => !string.IsNullOrWhiteSpace(e.InvoiceCode) && string.IsNullOrWhiteSpace(e.InvoiceNo);

    private async Task<List<ReqRequestInvoiceDtl>> BuildDetailsAsync(string reqInvoiceNo, List<ReqRequestInvoiceDtlInputItem> items, string user, DateTime now, bool isUpdate = false)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        var list = new List<ReqRequestInvoiceDtl>();
        foreach (var item in items)
        {
            var ctrCarId = (item.CtrCarId ?? "").Trim();
            var vin = (item.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(ctrCarId) || string.IsNullOrWhiteSpace(vin) || !seen.Add(ctrCarId))
                throw new CarDomainException(
                    isUpdate ? "ErridNDMSSales.Req_RequestInvoice_UpdateX_RequestInvoiceDtlInvalid" : "ErridNDMSSales.Req_RequestInvoice_CreateX_RequestInvoiceDtlInvalid",
                    $"Chi tiết xe CtrCarId='{ctrCarId}', VIN='{vin}' không hợp lệ hoặc trùng lặp.");

            if (item.VAT < 0 || item.VAT > 100)
                throw new CarDomainException(
                    isUpdate ? "ErridNDMSSales.Req_RequestInvoice_UpdateX_RequestInvoiceDtl_VATIsNotNumber" : "ErridNDMSSales.Req_RequestInvoice_CreateX_RequestInvoiceDtl_VATIsNotNumber",
                    $"Thuế suất VAT ({item.VAT}) không hợp lệ.");

            if (item.UPAfterVAT <= 0)
                throw new CarDomainException(
                    isUpdate ? "ErridNDMSSales.Req_RequestInvoice_UpdateX_RequestInvoiceDtl_UPAfterVATMustGreaterThanZero" : "ErridNDMSSales.Req_RequestInvoice_CreateX_RequestInvoiceDtl_UPAfterVATMustGreaterThanZero",
                    $"Giá bán sau VAT của xe '{ctrCarId}' phải lớn hơn 0.");

            var upBeforeVat = Math.Round(item.UPAfterVAT / (1m + item.VAT / 100m), 0, MidpointRounding.AwayFromZero);
            var valVat = item.UPAfterVAT - upBeforeVat;

            var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == vin);
            var carCar = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == vin);

            list.Add(new ReqRequestInvoiceDtl
            {
                ReqInvoiceNo = reqInvoiceNo,
                CtrCarId = ctrCarId,
                VIN = vin,
                BrandName = string.IsNullOrWhiteSpace(item.BrandName) ? "HYUNDAI" : item.BrandName.Trim(),
                CarType = item.CarType?.Trim() ?? carCar?.AssemblyStatus,
                UPBeforeVAT = upBeforeVat,
                VAT = item.VAT,
                ValVAT = valVat,
                UPAfterVAT = item.UPAfterVAT,
                ReqInvoiceDtlStatus = ReqRequestInvoiceConst.Status.Pending,
                ModelCode = item.ModelCode?.Trim() ?? carVin?.ModelCode ?? carCar?.ModelCode,
                ModelName = item.ModelName?.Trim(),
                SpecCode = item.SpecCode?.Trim() ?? carVin?.SpecCode ?? carCar?.SpecCode,
                SpecDescription = item.SpecDescription?.Trim() ?? carCar?.SpecDescription,
                ColorCode = item.ColorCode?.Trim() ?? carVin?.ColorCode ?? carCar?.ColorCode,
                ColorName = item.ColorName?.Trim(),
                EngineNo = item.EngineNo?.Trim() ?? carVin?.EngineNo,
                NumberOfSeats = item.NumberOfSeats?.Trim(),
                ProductionYearActual = item.ProductionYearActual?.Trim() ?? carVin?.ProductionYearActual,
                CQNo = item.CQNo?.Trim(),
                FGFormNo = item.FGFormNo?.Trim(),
                VINInfo = item.FGFormNo?.Trim() ?? item.CQNo?.Trim(),
                LogLUDTime = now,
                LogLUBy = user
            });
        }
        return list;
    }

    private static List<ReqRequestInvoicePrd> BuildProducts(string reqInvoiceNo, List<ReqRequestInvoicePrdInputItem> items, bool isUpdate, string user, DateTime now)
    {
        var list = new List<ReqRequestInvoicePrd>();
        int idx = 0;
        foreach (var item in items)
        {
            idx++;
            var pCode = (item.ProductCode ?? "").Trim();
            var pName = (item.ProductName ?? "").Trim();
            if (string.IsNullOrWhiteSpace(pCode))
                throw new CarDomainException(isUpdate ? "ErridNDMSSales.Req_RequestInvoice_UpdatePrdX_RequestInvoicePrd_ProductCodeIsNotNull" : "ErridNDMSSales.Req_RequestInvoice_CreateX_RequestInvoicePrd_ProductCodeIsNotNull", "Mã hàng hóa ProductCode không được để trống.");
            if (string.IsNullOrWhiteSpace(pName))
                throw new CarDomainException(isUpdate ? "ErridNDMSSales.Req_RequestInvoice_UpdatePrdX_RequestInvoicePrd_ProductNameIsNotNull" : "ErridNDMSSales.Req_RequestInvoice_CreateX_RequestInvoicePrd_ProductNameIsNotNull", "Tên hàng hóa ProductName không được để trống.");

            var tpBefore = Math.Round(item.Qty * item.UP, 0, MidpointRounding.AwayFromZero);
            var valVat = Math.Round(tpBefore * item.VAT / 100m, 0, MidpointRounding.AwayFromZero);
            var tpAfter = tpBefore + valVat;

            list.Add(new ReqRequestInvoicePrd
            {
                ReqInvoiceNo = reqInvoiceNo,
                Idx = item.Idx > 0 ? item.Idx : idx,
                ProductCode = pCode,
                ProductName = pName,
                Unit = string.IsNullOrWhiteSpace(item.Unit) ? "Cái" : item.Unit.Trim(),
                Qty = item.Qty,
                VAT = item.VAT,
                UP = item.UP,
                TPBeforeVAT = tpBefore,
                ValVAT = valVat,
                TPAfterVAT = tpAfter,
                FlagIsProduct = item.FlagIsProduct == "0" ? "0" : "1",
                FlagIsDiscount = item.FlagIsDiscount == "1" ? "1" : "0",
                LogLUDTime = now,
                LogLUBy = user
            });
        }
        return list;
    }

    private static void RecalculateTotals(ReqRequestInvoice entity)
    {
        entity.QtyCtrCarId = entity.Details.Count;
        var carBefore = entity.Details.Sum(x => x.UPBeforeVAT);
        var carVat = entity.Details.Sum(x => x.ValVAT);
        var carAfter = entity.Details.Sum(x => x.UPAfterVAT);

        var prdBefore = entity.Products.Sum(x => x.FlagIsDiscount == "1" ? -x.TPBeforeVAT : x.TPBeforeVAT);
        var prdVat = entity.Products.Sum(x => x.FlagIsDiscount == "1" ? -x.ValVAT : x.ValVAT);
        var prdAfter = entity.Products.Sum(x => x.FlagIsDiscount == "1" ? -x.TPAfterVAT : x.TPAfterVAT);

        entity.TotalTPBeforeVAT = carBefore + prdBefore;
        entity.TotalValVAT = carVat + prdVat;
        entity.TotalTPAfterVAT = carAfter + prdAfter;
    }
}
