using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm VAT_HTCInvoice — port 1:1 VATHTCInvoiceController.Search.</summary>
public class VatHtcInvoiceSearchFilter
{
    public string? HTCInvoiceCode { get; set; }
    public string? DealerCode { get; set; }
    public string? HTCInvoiceNo { get; set; }
    public string? SourceInvoiceCode { get; set; }
    public string? VatHTCStatus { get; set; }
    public string? FlagisHTC { get; set; }
    public string? InvoiceAdjType { get; set; }
    public string? ModelCode { get; set; }
    public string? VIN { get; set; }
    public DateTime? HTCInvoiceDateFrom { get; set; }
    public DateTime? HTCInvoiceDateTo { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class VatHtcInvoiceDetailInputItem
{
    public string VIN { get; set; } = "";
    public string? BankCode { get; set; }
    public decimal HTCUnitPrice { get; set; }
    public decimal HTCVAT { get; set; } = 10m;
    public decimal DiffPrice { get; set; }
    public string? BrandName { get; set; } = "HYUNDAI";
    public string? CarType { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? EngineNo { get; set; }
    public string? OSO_SOCode { get; set; }
    public string? InvoiceNoFactory { get; set; }
}

public class VatHtcInvoiceCreateReq
{
    public string? HTCInvoiceCode { get; set; }
    public string DealerCode { get; set; } = "";
    public string InvoiceIDType { get; set; } = "HTC";
    public string? InvoiceIDCode { get; set; }
    public string? TInvoiceCode { get; set; }
    public decimal VAT { get; set; } = 10m;
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string SourceInvoiceCode { get; set; } = VatHtcInvoiceConst.SourceCode.InvoiceRoot;
    public string InvoiceAdjType { get; set; } = VatHtcInvoiceConst.AdjType.Normal;
    public string? RefNo { get; set; }
    public string FlagisHTC { get; set; } = VatHtcInvoiceConst.FlagHtc.HTC;
    public string FlagNotCheckDocReq { get; set; } = "0";
    public string? Buyer_Name { get; set; }
    public string? Buyer_Company { get; set; }
    public string? Buyer_Address { get; set; }
    public string? Buyer_AccountNo { get; set; }
    public string? Buyer_Payment { get; set; } = "CK";
    public string? Buyer_Tax { get; set; }
    public string? Adj_DeleteReason { get; set; }
    public string? BeforeAdj_DeleteRemark { get; set; }
    public string? AfterAdj_DeleteRemark { get; set; }
    public List<VatHtcInvoiceDetailInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần VAT_HTCInvoice (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class VatHtcInvoiceUpdateReq
{
    public string? InvoiceIDCode { get; set; }
    public string? TInvoiceCode { get; set; }
    public decimal? VAT { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string? Buyer_Name { get; set; }
    public string? Buyer_Company { get; set; }
    public string? Buyer_Address { get; set; }
    public string? Buyer_AccountNo { get; set; }
    public string? Buyer_Payment { get; set; }
    public string? Buyer_Tax { get; set; }
    public string? Adj_DeleteReason { get; set; }
    public string? BeforeAdj_DeleteRemark { get; set; }
    public string? AfterAdj_DeleteRemark { get; set; }
    public string? FlagNotCheckDocReq { get; set; }
    public List<VatHtcInvoiceDetailInputItem>? Details { get; set; }
}

public class VatHtcInvoiceIssueReq
{
    public string? HTCInvoiceNo { get; set; }
    public DateTime? HTCInvoiceDate { get; set; }
    public string? InvoiceIDCode { get; set; }
    public string? OS_HDDT_InvoiceCode { get; set; }
}

public interface IVatHtcInvoiceService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<VatHtcInvoice>> SearchAsync(VatHtcInvoiceSearchFilter filter);
    Task<VatHtcInvoice?> GetByIdAsync(int id);
    Task<VatHtcInvoice?> GetByCodeAsync(string htcInvoiceCode);
    Task<VatHtcInvoice> CreateHQAsync(VatHtcInvoiceCreateReq req, string user);
    Task<VatHtcInvoice> UpdateHQAsync(string htcInvoiceCode, VatHtcInvoiceUpdateReq req, string user);
    Task<VatHtcInvoice> IssueHQAsync(string htcInvoiceCode, VatHtcInvoiceIssueReq req, string user);
    Task<VatHtcInvoice> RetrieveHQAsync(string htcInvoiceCode, string? reason, string user);
    Task DeleteHQAsync(string htcInvoiceCode, string user);
    Task<byte[]> ExportExcelAsync(VatHtcInvoiceSearchFilter filter);
}

public class VatHtcInvoiceService(AppDbContext db) : IVatHtcInvoiceService
{
    static VatHtcInvoiceService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}HTCIV";
        var existing = await db.VatHtcInvoices.AsNoTracking()
            .Where(x => EF.Functions.Like(x.HTCInvoiceCode, $"{prefix}%"))
            .Select(x => x.HTCInvoiceCode).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<VatHtcInvoice>> SearchAsync(VatHtcInvoiceSearchFilter f)
    {
        var q = db.VatHtcInvoices.AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.DeviceDetails)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.HTCInvoiceCode))
            q = q.Where(x => EF.Functions.Like(x.HTCInvoiceCode, $"%{f.HTCInvoiceCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dls = f.DealerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (dls.Length > 0) q = q.Where(x => dls.Contains(x.DealerCode));
        }
        if (!string.IsNullOrWhiteSpace(f.HTCInvoiceNo))
            q = q.Where(x => x.HTCInvoiceNo != null && EF.Functions.Like(x.HTCInvoiceNo, $"%{f.HTCInvoiceNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.SourceInvoiceCode))
            q = q.Where(x => EF.Functions.Like(x.SourceInvoiceCode, f.SourceInvoiceCode.Trim()));
        if (!string.IsNullOrWhiteSpace(f.VatHTCStatus))
        {
            var sts = f.VatHTCStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => sts.Contains(x.VatHTCStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
            q = q.Where(x => x.FlagisHTC == f.FlagisHTC.Trim());
        if (!string.IsNullOrWhiteSpace(f.InvoiceAdjType))
        {
            var adj = f.InvoiceAdjType.Trim();
            q = q.Where(x => x.InvoiceAdjType == adj);
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var models = f.ModelCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (models.Length > 0) q = q.Where(x => x.Details.Any(d => d.ModelCode != null && models.Contains(d.ModelCode)));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, $"%{f.VIN.Trim()}%")));
        if (f.HTCInvoiceDateFrom.HasValue)
            q = q.Where(x => x.HTCInvoiceDate >= f.HTCInvoiceDateFrom.Value.Date);
        if (f.HTCInvoiceDateTo.HasValue)
            q = q.Where(x => x.HTCInvoiceDate <= f.HTCInvoiceDateTo.Value.Date);
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate < f.CreatedDateTo.Value.Date.AddDays(1));

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<VatHtcInvoice>(items, total, idx, size);
    }

    public Task<VatHtcInvoice?> GetByIdAsync(int id)
        => db.VatHtcInvoices.Include(x => x.Details).Include(x => x.DeviceDetails).FirstOrDefaultAsync(x => x.Id == id);

    public Task<VatHtcInvoice?> GetByCodeAsync(string htcInvoiceCode)
    {
        var key = (htcInvoiceCode ?? "").Trim();
        return db.VatHtcInvoices.Include(x => x.Details).Include(x => x.DeviceDetails)
            .FirstOrDefaultAsync(x => EF.Functions.Like(x.HTCInvoiceCode, key));
    }

    public async Task<VatHtcInvoice> CreateHQAsync(VatHtcInvoiceCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.HTCInvoiceCode) ? await GetSeqAsync() : req.HTCInvoiceCode.Trim().ToUpperInvariant();
        if (code.Length < 5)
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidHTCInvoiceCode", $"Mã hóa đơn HTC '{code}' phải >= 5 ký tự.");
        if (!string.Equals(req.InvoiceIDType, "HTC", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidInvoiceIDType", $"Loại mẫu hóa đơn phải là HTC (nhận '{req.InvoiceIDType}').");
        if (string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidDealerCode", "Mã đại lý (DealerCode) không được trống.");

        var adjType = (req.InvoiceAdjType ?? VatHtcInvoiceConst.AdjType.Normal).Trim().ToUpperInvariant();
        if (adjType is not (VatHtcInvoiceConst.AdjType.Normal or VatHtcInvoiceConst.AdjType.AdjIncrease or VatHtcInvoiceConst.AdjType.AdjDecrease))
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidInvoiceAdjType", $"Kiểu điều chỉnh '{req.InvoiceAdjType}' không hợp lệ.");

        var srcCode = (req.SourceInvoiceCode ?? VatHtcInvoiceConst.SourceCode.InvoiceRoot).Trim().ToUpperInvariant();
        VatHtcInvoice? rootInv = null;
        if (srcCode is VatHtcInvoiceConst.SourceCode.InvoiceAdj or VatHtcInvoiceConst.SourceCode.InvoiceReplace)
        {
            if (string.IsNullOrWhiteSpace(req.RefNo))
                throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidRefNo", "Hóa đơn điều chỉnh/thay thế bắt buộc có mã hóa đơn gốc (RefNo).");
            rootInv = await GetByCodeAsync(req.RefNo);
            if (rootInv == null)
                throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidRefNo", $"Hóa đơn gốc '{req.RefNo}' không tồn tại trong hệ thống.", 404);
            if (rootInv.VatHTCStatus != VatHtcInvoiceConst.Status.Finished && rootInv.VatHTCStatus != "A")
                throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidRefNo", $"Hóa đơn gốc '{req.RefNo}' đang ở trạng thái '{rootInv.VatHTCStatus}', chỉ được điều chỉnh/thay thế khi hóa đơn gốc đã duyệt/phát hành (A) hoặc hoàn tất (F).");
        }

        var flagHtc = (req.FlagisHTC ?? VatHtcInvoiceConst.FlagHtc.HTC).Trim();
        if (flagHtc is not (VatHtcInvoiceConst.FlagHtc.HTC or VatHtcInvoiceConst.FlagHtc.HTCLD))
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidFlagisHTC", $"FlagisHTC '{req.FlagisHTC}' không hợp lệ (chỉ nhận 1 hoặc 2).");

        if (await db.VatHtcInvoices.AnyAsync(x => EF.Functions.Like(x.HTCInvoiceCode, code)))
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_ExistHTCInvoice", $"Mã hóa đơn '{code}' đã tồn tại.", 409);

        var details = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_TableDetailBeBlank", "Danh sách xe (VAT_HTCInvoiceDetail) không được trống.");

        var now = DateTime.UtcNow;
        var dealerCode = req.DealerCode.Trim().ToUpperInvariant();
        var entity = new VatHtcInvoice
        {
            HTCInvoiceCode = code,
            DealerCode = dealerCode,
            CreatedDate = now,
            CreatedBy = user,
            VatHTCStatus = VatHtcInvoiceConst.Status.Pending,
            InvoiceIDCode = req.InvoiceIDCode?.Trim() ?? "1C26THT",
            InvoiceIDType = "HTC",
            VAT = req.VAT,
            BankCode = req.BankCode?.Trim(),
            BankName = req.BankName?.Trim(),
            Buyer_Name = req.Buyer_Name?.Trim(),
            Buyer_Company = req.Buyer_Company?.Trim(),
            Buyer_Address = req.Buyer_Address?.Trim(),
            Buyer_AccountNo = req.Buyer_AccountNo?.Trim(),
            Buyer_Payment = string.IsNullOrWhiteSpace(req.Buyer_Payment) ? "CK" : req.Buyer_Payment.Trim(),
            Buyer_Tax = req.Buyer_Tax?.Trim(),
            SourceInvoiceCode = srcCode,
            SourceInvoiceName = VatHtcInvoiceConst.SourceCode.Get(srcCode),
            InvoiceAdjType = adjType,
            RefNo = req.RefNo?.Trim().ToUpperInvariant(),
            FlagView = srcCode == VatHtcInvoiceConst.SourceCode.InvoiceRoot ? "1" : (rootInv?.FlagView ?? "1"),
            TInvoiceCode = req.TInvoiceCode?.Trim() ?? "01GTKT0/001",
            Adj_DeleteReason = req.Adj_DeleteReason?.Trim(),
            BeforeAdj_DeleteRemark = req.BeforeAdj_DeleteRemark?.Trim(),
            AfterAdj_DeleteRemark = req.AfterAdj_DeleteRemark?.Trim(),
            FlagisHTC = flagHtc,
            FlagNotCheckDocReq = req.FlagNotCheckDocReq == "1" ? "1" : "0",
            Root_HTCInvoiceNo = rootInv?.HTCInvoiceNo,
            Root_HTCInvoiceDate = rootInv?.HTCInvoiceDate,
            Root_InvoiceIDCode = rootInv?.InvoiceIDCode,
            Root_OS_HDDT_InvoiceCode = rootInv?.OS_HDDT_InvoiceCode,
            LogLUDateTime = now,
            LogLUBy = user
        };

        await PopulateDetailsAndRecalcAsync(entity, details, srcCode == VatHtcInvoiceConst.SourceCode.InvoiceRoot, now, user);

        // Hóa đơn thay thế: hủy hóa đơn gốc (đang ở A hoặc F) cùng các dòng chi tiết
        if (srcCode == VatHtcInvoiceConst.SourceCode.InvoiceReplace && rootInv != null)
        {
            rootInv.VatHTCStatus = VatHtcInvoiceConst.Status.Cancel;
            rootInv.LogLUDateTime = now;
            rootInv.LogLUBy = user;
            foreach (var rd in rootInv.Details)
            {
                rd.HTCStatusDetail = VatHtcInvoiceConst.Status.Cancel;
                rd.LogLUDateTime = now;
                rd.LogLUBy = user;
            }
        }
        db.VatHtcInvoices.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<VatHtcInvoice> UpdateHQAsync(string htcInvoiceCode, VatHtcInvoiceUpdateReq req, string user)
    {
        var entity = await GetByCodeAsync(htcInvoiceCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_HTCInvoiceNotFound", $"Không tìm thấy hóa đơn '{htcInvoiceCode}'.", 404);
        if (entity.VatHTCStatus != VatHtcInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoice_Update_HQ", "Chỉ được sửa hóa đơn ở trạng thái Chờ phát hành (P).");

        if (req.InvoiceIDCode != null) entity.InvoiceIDCode = req.InvoiceIDCode.Trim();
        if (req.TInvoiceCode != null) entity.TInvoiceCode = req.TInvoiceCode.Trim();
        if (req.VAT.HasValue) entity.VAT = req.VAT.Value;
        if (req.BankCode != null) entity.BankCode = req.BankCode.Trim();
        if (req.BankName != null) entity.BankName = req.BankName.Trim();
        if (req.Buyer_Name != null) entity.Buyer_Name = req.Buyer_Name.Trim();
        if (req.Buyer_Company != null) entity.Buyer_Company = req.Buyer_Company.Trim();
        if (req.Buyer_Address != null) entity.Buyer_Address = req.Buyer_Address.Trim();
        if (req.Buyer_AccountNo != null) entity.Buyer_AccountNo = req.Buyer_AccountNo.Trim();
        if (req.Buyer_Payment != null) entity.Buyer_Payment = req.Buyer_Payment.Trim();
        if (req.Buyer_Tax != null) entity.Buyer_Tax = req.Buyer_Tax.Trim();
        if (req.Adj_DeleteReason != null) entity.Adj_DeleteReason = req.Adj_DeleteReason.Trim();
        if (req.BeforeAdj_DeleteRemark != null) entity.BeforeAdj_DeleteRemark = req.BeforeAdj_DeleteRemark.Trim();
        if (req.AfterAdj_DeleteRemark != null) entity.AfterAdj_DeleteRemark = req.AfterAdj_DeleteRemark.Trim();
        if (req.FlagNotCheckDocReq != null) entity.FlagNotCheckDocReq = req.FlagNotCheckDocReq.Trim() == "1" ? "1" : "0";

        var now = DateTime.UtcNow;
        if (req.Details != null)
        {
            var valid = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
            if (valid.Count == 0)
                throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_TableDetailBeBlank", "Danh sách xe không được trống.");
            db.VatHtcInvoiceDetails.RemoveRange(entity.Details);
            entity.Details.Clear();
            await PopulateDetailsAndRecalcAsync(entity, valid, entity.SourceInvoiceCode == VatHtcInvoiceConst.SourceCode.InvoiceRoot, now, user);
        }

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<VatHtcInvoice> IssueHQAsync(string htcInvoiceCode, VatHtcInvoiceIssueReq req, string user)
    {
        var entity = await GetByCodeAsync(htcInvoiceCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_HTCInvoiceNotFound", $"Không tìm thấy hóa đơn '{htcInvoiceCode}'.", 404);
        if (entity.VatHTCStatus != VatHtcInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoice_Approve_HQ", "Chỉ phát hành được hóa đơn ở trạng thái P.");

        var now = DateTime.UtcNow;
        entity.VatHTCStatus = VatHtcInvoiceConst.Status.Finished;
        entity.HTCInvoiceDate = req.HTCInvoiceDate ?? DateTime.Today;
        if (!string.IsNullOrWhiteSpace(req.InvoiceIDCode)) entity.InvoiceIDCode = req.InvoiceIDCode.Trim();

        // Số hóa đơn tuần tự theo ký hiệu + năm (max trong DB + 1, 7 chữ số)
        if (string.IsNullOrWhiteSpace(req.HTCInvoiceNo))
        {
            var series = entity.InvoiceIDCode;
            var year = entity.HTCInvoiceDate.Value.Year;
            var nos = await db.VatHtcInvoices.AsNoTracking()
                .Where(x => x.InvoiceIDCode == series && x.HTCInvoiceNo != null && x.HTCInvoiceDate.HasValue && x.HTCInvoiceDate.Value.Year == year)
                .Select(x => x.HTCInvoiceNo!)
                .ToListAsync();
            long max = 0;
            foreach (var n in nos)
                if (long.TryParse(n, out var v) && v > max) max = v;
            entity.HTCInvoiceNo = (max + 1).ToString("D7");
        }
        else
        {
            entity.HTCInvoiceNo = req.HTCInvoiceNo.Trim();
        }

        // Mã tra cứu: ưu tiên mã CQT trả về; nếu CQT offline thì sinh mã SHA-256 xác định (deterministic)
        if (string.IsNullOrWhiteSpace(req.OS_HDDT_InvoiceCode))
        {
            var raw = $"{entity.InvoiceIDCode}|{entity.HTCInvoiceNo}|{entity.HTCInvoiceDate:yyyyMMdd}|{entity.HTCInvoiceCode}|{entity.CongTien_TT:0.##}";
            entity.OS_HDDT_InvoiceCode = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(raw)))[..34];
        }
        else
        {
            entity.OS_HDDT_InvoiceCode = req.OS_HDDT_InvoiceCode.Trim();
        }
        entity.ApprovedDate = now;
        entity.ApprovedBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.HTCStatusDetail = VatHtcInvoiceConst.Status.Finished;
            d.ApprovedDate = now;
            d.ApprovedBy = user;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<VatHtcInvoice> RetrieveHQAsync(string htcInvoiceCode, string? reason, string user)
    {
        var entity = await GetByCodeAsync(htcInvoiceCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_HTCInvoiceNotFound", $"Không tìm thấy hóa đơn '{htcInvoiceCode}'.", 404);
        if (entity.VatHTCStatus != VatHtcInvoiceConst.Status.Finished)
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceApprove_InvalidFlagUnapprove", "Chỉ hủy/thu hồi được hóa đơn đã phát hành (F).");

        var now = DateTime.UtcNow;
        entity.VatHTCStatus = VatHtcInvoiceConst.Status.Cancel;
        if (!string.IsNullOrWhiteSpace(reason)) entity.Adj_DeleteReason = reason.Trim();
        entity.ApprovedDate = now;
        entity.ApprovedBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.HTCStatusDetail = VatHtcInvoiceConst.Status.Cancel;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteHQAsync(string htcInvoiceCode, string user)
    {
        var entity = await GetByCodeAsync(htcInvoiceCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_HTCInvoiceNotFound", $"Không tìm thấy hóa đơn '{htcInvoiceCode}'.", 404);
        if (entity.VatHTCStatus != VatHtcInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoice_Del_HQ", "Chỉ xóa được hóa đơn ở trạng thái P.");
        if (entity.SourceInvoiceCode == VatHtcInvoiceConst.SourceCode.InvoiceReplace)
            throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceDelete_NotDelInvoiceReplace", "Không được xóa hóa đơn thay thế (INVOICEREPLACE).");

        db.VatHtcInvoices.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(VatHtcInvoiceSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("VAT_HTCInvoice");
        var headers = new[] { "HTCInvoiceCode", "DealerCode", "SourceInvoiceCode", "HTCInvoiceNo", "HTCInvoiceDate", "VatHTCStatus", "VIN", "HTCUnitPrice", "VAT(%)", "CongTien_TT" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }
        int row = 2;
        foreach (var inv in data.Items)
        {
            foreach (var d in inv.Details)
            {
                ws.Cells[row, 1].Value = inv.HTCInvoiceCode;
                ws.Cells[row, 2].Value = inv.DealerCode;
                ws.Cells[row, 3].Value = inv.SourceInvoiceCode;
                ws.Cells[row, 4].Value = inv.HTCInvoiceNo;
                ws.Cells[row, 5].Value = inv.HTCInvoiceDate?.ToString("yyyy-MM-dd");
                ws.Cells[row, 6].Value = VatHtcInvoiceConst.Status.Get(inv.VatHTCStatus);
                ws.Cells[row, 7].Value = d.VIN;
                ws.Cells[row, 8].Value = d.HTCUnitPrice;
                ws.Cells[row, 9].Value = inv.VAT;
                ws.Cells[row, 10].Value = inv.CongTien_TT;
                row++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private async Task PopulateDetailsAndRecalcAsync(VatHtcInvoice entity, List<VatHtcInvoiceDetailInputItem> items, bool checkRootUniqueness, DateTime now, string user)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            var vin = item.VIN.Trim().ToUpperInvariant();
            if (!seen.Add(vin))
                throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_DuplicateKeyDetail", $"Trùng VIN '{vin}' trong chi tiết hóa đơn.");

            var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(x => EF.Functions.Like(x.VIN, vin));
            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x => x.VIN != null && EF.Functions.Like(x.VIN, vin));

            if (checkRootUniqueness)
            {
                if (carVin != null && car == null)
                    throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_VINUnMap", $"VIN '{vin}' chưa ghép đơn hàng (Car_Car).");
                if (car != null && !string.Equals(car.DealerCode, entity.DealerCode, StringComparison.OrdinalIgnoreCase))
                    throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_InvalidDealerCode", $"VIN '{vin}' thuộc đại lý '{car.DealerCode}', không khớp '{entity.DealerCode}'.");

                var activeExists = await db.VatHtcInvoiceDetails.AsNoTracking()
                    .AnyAsync(d => EF.Functions.Like(d.VIN, vin) && d.HTCInvoiceCode != entity.HTCInvoiceCode && (d.HTCStatusDetail == "P" || d.HTCStatusDetail == "F" || d.HTCStatusDetail == "A"));
                if (activeExists)
                    throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_ExistHTCInvoice", $"VIN '{vin}' đã có hóa đơn HTC hiệu lực.", 409);

                // Guard liên bảng theo FlagNotCheckDocReq (khớp Biz InvoiceHTC.cs)
                if (entity.FlagNotCheckDocReq != "1")
                {
                    var hasDocReq = await db.CarDocReqDetails.AsNoTracking()
                        .AnyAsync(d => d.VIN == vin && (d.DRDtlStatus == "A1" || d.DRDtlStatus == "A2" || d.DRDtlStatus == "F"));
                    if (!hasDocReq)
                        throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_CarDocReqNotExist", $"VIN '{vin}' chưa có Đề nghị giấy tờ (Car_DocReqDtl) ở trạng thái A1/A2/F.");
                }
                else
                {
                    var hasDlvOrder = await (
                        from d in db.CarDeliveryOrderDetails.AsNoTracking()
                        join h in db.CarDeliveryOrders.AsNoTracking() on d.CarDeliveryOrderId equals h.Id
                        where (d.DeliveryVIN == vin || (car != null && d.CarId == car.CarId))
                           && (h.DeliveryOrderStatus == "A2" || h.DeliveryOrderStatus == "F")
                           && (d.ConfirmStatus == "A" || d.ConfirmStatus == "F")
                        select d.Id
                    ).AnyAsync();
                    if (!hasDlvOrder)
                        throw new CarDomainException("ErridNDMSSales.VAT_HTCInvoiceCreate_Car_DeliveryOrderNotExist", $"VIN '{vin}' chưa có Lệnh xuất xe (Car_DeliveryOrder A2 + ConfirmStatus A/F).");
                }
            }

            var unitPrice = item.HTCUnitPrice > 0 ? item.HTCUnitPrice : (car?.UnitPriceActual ?? 515_000_000m);
            var vatRate = item.HTCVAT > 0 ? item.HTCVAT : entity.VAT;
            var priceNew = entity.SourceInvoiceCode == VatHtcInvoiceConst.SourceCode.InvoiceAdj ? item.DiffPrice : unitPrice;
            var beforeVat = Math.Round(priceNew / (1m + vatRate / 100m), 0);
            var vatAmt = priceNew - beforeVat;

            entity.Details.Add(new VatHtcInvoiceDetail
            {
                HTCInvoiceCode = entity.HTCInvoiceCode,
                VIN = vin,
                BankCode = item.BankCode?.Trim() ?? entity.BankCode,
                HTCUnitPrice = unitPrice,
                HTCVAT = vatRate,
                DiffPrice = item.DiffPrice,
                DonGia = beforeVat,
                TienThueGTGT = vatAmt,
                UnitPriceNew = priceNew,
                BrandName = item.BrandName?.Trim() ?? "HYUNDAI",
                CarType = item.CarType?.Trim(),
                CustomsClearanceDate = carVin?.CustomsClearanceDate,
                InvoiceNoFactory = item.InvoiceNoFactory?.Trim(),
                ProductionMonth = carVin?.ProductionMonth,
                HTCStatusDetail = entity.VatHTCStatus,
                ModelCode = item.ModelCode?.Trim() ?? carVin?.ModelCode ?? car?.ModelCode,
                SpecCode = item.SpecCode?.Trim() ?? carVin?.SpecCode ?? car?.SpecCode,
                ActualSpec = carVin?.ActualSpec ?? item.SpecCode?.Trim(),
                SpecDescription = item.SpecDescription?.Trim() ?? car?.SpecDescription,
                EngineNo = item.EngineNo?.Trim() ?? carVin?.EngineNo,
                OSO_SOCode = item.OSO_SOCode?.Trim() ?? car?.SOCode,
                TInvoicePrice = carVin?.TInvoicePrice ?? 0m,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        entity.CongTien_Hang = entity.Details.Sum(d => d.DonGia);
        entity.CongTien_ThueGTGT = entity.Details.Sum(d => d.TienThueGTGT);
        entity.CongTien_TT = entity.Details.Sum(d => d.UnitPriceNew);
    }
}
