using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm VAT_TCGInvoice — port 1:1 VATTCGInvoiceController.Search.</summary>
public class VatTcgInvoiceSearchFilter
{
    public string? TCGInvoiceCode { get; set; }       // LIKE
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? TCGInvoiceDateFrom { get; set; }
    public DateTime? TCGInvoiceDateTo { get; set; }
    public string? TCGInvoiceNo { get; set; }         // LIKE
    public string? VIN { get; set; }                  // LIKE on Details
    public string? VatTCGStatus { get; set; }         // IN
    public string? OS_HDDT_InvoiceCode { get; set; }  // LIKE
    public string? SourceInvoiceCode { get; set; }    // =
    public string? FormInvoice { get; set; }          // HDG (isnull) / HDDT (isnotnull)
    public string? InvoiceIDCode { get; set; }        // =
    public string? InvoiceAdjType { get; set; }       // =
    public string? FlagisHTC { get; set; }            // =
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class VatTcgInvoiceDtlInput
{
    public string VIN { get; set; } = "";
    public string? ModelCode { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? EngineNo { get; set; }
    public decimal TCGUnitPrice { get; set; }
    public decimal TCGVAT { get; set; } = 10m;
    public decimal DiffPrice { get; set; }
    public string? ProductionYear { get; set; }
}

public class VatTcgInvoiceCreateReq
{
    public string? TCGInvoiceCode { get; set; }
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;
    public string FlagNotCheckDocReq { get; set; } = CarVinConst.Flag.Inactive;
    public string? InvoiceIDCode { get; set; }
    public string? InvoiceIDType { get; set; } = VatTcgInvoiceConst.InvoiceIdType.TCG;
    public string? SourceInvoiceCode { get; set; } = VatTcgInvoiceConst.SourceCode.InvoiceRoot;
    public string? SourceInvoiceName { get; set; }
    public string? InvoiceAdjType { get; set; } = VatTcgInvoiceConst.AdjType.Normal;
    public string? RefNo { get; set; }
    public string? Adj_DeleteReason { get; set; }
    public decimal VAT { get; set; } = 10m;
    public string? DonViBan { get; set; }
    public string? DonViBan_MaSoThue { get; set; }
    public string? MuaHang_Ten { get; set; }
    public string? MuaHang_DonVi { get; set; }
    public string? MuaHang_MST { get; set; }
    public List<VatTcgInvoiceDtlInput> Details { get; set; } = [];
}

public class VatTcgIssueReq
{
    public string? TCGInvoiceNo { get; set; }
    public DateTime? TCGInvoiceDate { get; set; }
    public string? OS_HDDT_InvoiceCode { get; set; }
}

public interface IVatTcgInvoiceService
{
    Task<PagedResult<VatTcgInvoice>> SearchAsync(VatTcgInvoiceSearchFilter filter);
    Task<VatTcgInvoice?> GetByIdAsync(int id);
    Task<VatTcgInvoice?> GetByCodeAsync(string code);
    Task<string> GetSeqAsync();
    Task<VatTcgInvoice> CreateHQAsync(VatTcgInvoiceCreateReq req, string user);
    Task<VatTcgInvoice> IssueHQAsync(string code, VatTcgIssueReq? req, string user);
    Task<VatTcgInvoice> RetrieveHQAsync(string code, string? reason, string user);
    Task<VatTcgInvoice> DeleteDetailHQAsync(string code, string vin, string user);
    Task DeleteHQAsync(string code, string user);
    Task<byte[]> ExportExcelAsync(VatTcgInvoiceSearchFilter filter);
}

public class VatTcgInvoiceService(AppDbContext db) : IVatTcgInvoiceService
{
    static VatTcgInvoiceService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
    private static string EscapeLike(string s) => s.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public async Task<PagedResult<VatTcgInvoice>> SearchAsync(VatTcgInvoiceSearchFilter f)
    {
        var q = db.VatTcgInvoices.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.TCGInvoiceCode))
        {
            var pat = $"%{EscapeLike(f.TCGInvoiceCode.Trim())}%";
            q = q.Where(x => EF.Functions.Like(x.TCGInvoiceCode, pat, "\\"));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.TCGInvoiceDateFrom.HasValue)
            q = q.Where(x => x.TCGInvoiceDate.HasValue && x.TCGInvoiceDate.Value >= f.TCGInvoiceDateFrom.Value.Date);
        if (f.TCGInvoiceDateTo.HasValue)
            q = q.Where(x => x.TCGInvoiceDate.HasValue && x.TCGInvoiceDate.Value <= f.TCGInvoiceDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.TCGInvoiceNo))
        {
            var pat = $"%{EscapeLike(f.TCGInvoiceNo.Trim())}%";
            q = q.Where(x => x.TCGInvoiceNo != null && EF.Functions.Like(x.TCGInvoiceNo, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{EscapeLike(f.VIN.Trim())}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.VatTCGStatus))
        {
            var sts = f.VatTCGStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => sts.Contains(x.VatTCGStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.OS_HDDT_InvoiceCode))
        {
            var pat = $"%{EscapeLike(f.OS_HDDT_InvoiceCode.Trim())}%";
            q = q.Where(x => x.OS_HDDT_InvoiceCode != null && EF.Functions.Like(x.OS_HDDT_InvoiceCode, pat, "\\"));
        }
        if (!string.IsNullOrWhiteSpace(f.SourceInvoiceCode))
        {
            var k = f.SourceInvoiceCode.Trim();
            q = q.Where(x => x.SourceInvoiceCode == k);
        }
        if (string.Equals(f.FormInvoice, "HDG", StringComparison.OrdinalIgnoreCase))
            q = q.Where(x => string.IsNullOrEmpty(x.OS_HDDT_InvoiceCode));
        else if (string.Equals(f.FormInvoice, "HDDT", StringComparison.OrdinalIgnoreCase))
            q = q.Where(x => !string.IsNullOrEmpty(x.OS_HDDT_InvoiceCode));
        if (!string.IsNullOrWhiteSpace(f.InvoiceIDCode))
        {
            var k = f.InvoiceIDCode.Trim();
            q = q.Where(x => x.InvoiceIDCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.InvoiceAdjType))
        {
            var k = f.InvoiceAdjType.Trim();
            q = q.Where(x => x.InvoiceAdjType == k);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
        {
            var k = f.FlagisHTC.Trim();
            q = q.Where(x => x.FlagisHTC == k);
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<VatTcgInvoice>(items, total, idx, size);
    }

    public Task<VatTcgInvoice?> GetByIdAsync(int id)
        => db.VatTcgInvoices.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<VatTcgInvoice?> GetByCodeAsync(string code)
    {
        var k = (code ?? "").Trim();
        return db.VatTcgInvoices.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.TCGInvoiceCode == k);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}TCG";
        var existing = await db.VatTcgInvoices.AsNoTracking()
            .Where(x => x.TCGInvoiceCode.StartsWith(prefix))
            .Select(x => x.TCGInvoiceCode).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<VatTcgInvoice> CreateHQAsync(VatTcgInvoiceCreateReq req, string user)
    {
        var flagHtc = (req.FlagisHTC ?? "").Trim();
        if (flagHtc != CarVinConst.FlagIsHtc.HTC && flagHtc != CarVinConst.FlagIsHtc.HTV)
            throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_InvalidFlagisHTC", "FlagisHTC phải là 1 (HTC) hoặc 2 (HTV).");

        var adjType = string.IsNullOrWhiteSpace(req.InvoiceAdjType) ? VatTcgInvoiceConst.AdjType.Normal : req.InvoiceAdjType.Trim().ToUpperInvariant();
        if (adjType != VatTcgInvoiceConst.AdjType.Normal
            && adjType != VatTcgInvoiceConst.AdjType.AdjIncrease
            && adjType != VatTcgInvoiceConst.AdjType.AdjDecrease)
            throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_InvalidInvoiceAdjType", "InvoiceAdjType phải là NORMAL, ADJINCREASE hoặc ADJDESCREASE.");

        var sourceCode = string.IsNullOrWhiteSpace(req.SourceInvoiceCode) ? VatTcgInvoiceConst.SourceCode.InvoiceRoot : req.SourceInvoiceCode.Trim().ToUpperInvariant();
        if (sourceCode != VatTcgInvoiceConst.SourceCode.InvoiceRoot
            && sourceCode != VatTcgInvoiceConst.SourceCode.InvoiceReplace
            && sourceCode != VatTcgInvoiceConst.SourceCode.InvoiceAdj)
            throw new CarDomainException("ErridNDMSSales.VATTCGInvoice_ImportForTCGInvImportHQ_InvalidSourceInvoiceCode", "SourceInvoiceCode phải là INVOICEROOT, INVOICEREPLACE hoặc INVOICEADJ.");

        var invIdType = string.IsNullOrWhiteSpace(req.InvoiceIDType) ? VatTcgInvoiceConst.InvoiceIdType.TCG : req.InvoiceIDType.Trim().ToUpperInvariant();
        if (invIdType != VatTcgInvoiceConst.InvoiceIdType.TCG && invIdType != VatTcgInvoiceConst.InvoiceIdType.HTC)
            throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_InvalidInvoiceIDType", "InvoiceIDType phải là TCG hoặc HTC.");

        if ((sourceCode == VatTcgInvoiceConst.SourceCode.InvoiceReplace || sourceCode == VatTcgInvoiceConst.SourceCode.InvoiceAdj
            || adjType == VatTcgInvoiceConst.AdjType.AdjIncrease || adjType == VatTcgInvoiceConst.AdjType.AdjDecrease)
            && string.IsNullOrWhiteSpace(req.RefNo))
            throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_InvalidRefNo", "Hóa đơn thay thế/điều chỉnh phải có RefNo gốc.");

        var code = string.IsNullOrWhiteSpace(req.TCGInvoiceCode) ? await GetSeqAsync() : req.TCGInvoiceCode.Trim();
        if (code.Length < 3)
            throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_InvalidTCGInvoiceCode", "Mã tham chiếu hóa đơn không hợp lệ.");
        if (await db.VatTcgInvoices.AnyAsync(x => x.TCGInvoiceCode == code))
            throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_ExistTCGInvoice", $"Hóa đơn '{code}' đã tồn tại.", 409);
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_TableDetailBeBlank", "Danh sách xe hóa đơn không được trống.");

        if (sourceCode == VatTcgInvoiceConst.SourceCode.InvoiceReplace)
        {
            var alreadyReplaced = await db.VatTcgInvoices.AnyAsync(x =>
                x.RefNo == req.RefNo
                && x.SourceInvoiceCode == VatTcgInvoiceConst.SourceCode.InvoiceReplace
                && x.VatTCGStatus != VatTcgInvoiceConst.Status.Cancel);
            if (alreadyReplaced)
                throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoice_CheckOneRootOneReplace", $"Hóa đơn gốc '{req.RefNo}' đã có hóa đơn thay thế.", 409);
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var master = new VatTcgInvoice
            {
                TCGInvoiceCode = code,
                FlagisHTC = flagHtc,
                FlagNotCheckDocReq = req.FlagNotCheckDocReq == CarVinConst.Flag.Active ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive,
                InvoiceIDCode = req.InvoiceIDCode?.Trim(),
                InvoiceIDType = invIdType,
                SourceInvoiceCode = sourceCode,
                SourceInvoiceName = req.SourceInvoiceName?.Trim(),
                InvoiceAdjType = adjType,
                RefNo = req.RefNo?.Trim(),
                Adj_DeleteReason = req.Adj_DeleteReason?.Trim(),
                VAT = req.VAT,
                VatTCGStatus = VatTcgInvoiceConst.Status.Pending,
                DonViBan = req.DonViBan?.Trim(),
                DonViBan_MaSoThue = req.DonViBan_MaSoThue?.Trim(),
                MuaHang_Ten = req.MuaHang_Ten?.Trim(),
                MuaHang_DonVi = req.MuaHang_DonVi?.Trim(),
                MuaHang_MST = req.MuaHang_MST?.Trim(),
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };

            if (sourceCode == VatTcgInvoiceConst.SourceCode.InvoiceReplace && !string.IsNullOrWhiteSpace(master.RefNo))
            {
                var rootInv = await db.VatTcgInvoices.Include(x => x.Details)
                    .FirstOrDefaultAsync(x => x.TCGInvoiceCode == master.RefNo || x.TCGInvoiceNo == master.RefNo);
                if (rootInv == null)
                    throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_RefNoNotFound", $"Hóa đơn gốc '{master.RefNo}' không tồn tại trong hệ thống, không thể lập hóa đơn thay thế.", 404);
                if (rootInv.VatTCGStatus != VatTcgInvoiceConst.Status.Approved && rootInv.VatTCGStatus != VatTcgInvoiceConst.Status.Finished)
                    throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_RootInvalidStatus", $"Hóa đơn gốc '{master.RefNo}' đang ở trạng thái '{rootInv.VatTCGStatus}', chỉ thay thế được hóa đơn đã duyệt/phát hành (A) hoặc hoàn tất.", 409);
                {
                    rootInv.VatTCGStatus = VatTcgInvoiceConst.Status.Cancel;
                    rootInv.LogLUDateTime = now;
                    rootInv.LogLUBy = user;
                    foreach (var rd in rootInv.Details) rd.TCGStatusDetail = VatTcgInvoiceConst.Status.Cancel;
                }
            }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var d in req.Details)
            {
                var vin = (d.VIN ?? "").Trim();
                if (string.IsNullOrWhiteSpace(vin) || !seen.Add(vin))
                    throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_DuplicateKeyDetail", $"VIN '{vin}' trống hoặc bị trùng.");
                var isAdj = sourceCode == VatTcgInvoiceConst.SourceCode.InvoiceAdj || adjType != VatTcgInvoiceConst.AdjType.Normal;
                if (d.TCGUnitPrice < 0 && !isAdj)
                    throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoice_UpdTInvoicePrice_InvalidTInvoicePrice", "Giá xe hóa đơn không được âm.");

                var pendingOther = await db.VatTcgInvoiceDetails.AsNoTracking().AnyAsync(x => x.VIN == vin && x.TCGStatusDetail == VatTcgInvoiceConst.Status.Pending);
                if (pendingOther)
                    throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoice_VINExist2InvoicePending", $"VIN '{vin}' đang nằm trên một hóa đơn khác ở trạng thái P.", 409);

                if (sourceCode == VatTcgInvoiceConst.SourceCode.InvoiceRoot)
                {
                    var activeRootDtl = await db.VatTcgInvoiceDetails.AsNoTracking().AnyAsync(x =>
                        x.VIN == vin
                        && (x.TCGStatusDetail == VatTcgInvoiceConst.Status.Pending
                            || x.TCGStatusDetail == VatTcgInvoiceConst.Status.Approved
                            || x.TCGStatusDetail == VatTcgInvoiceConst.Status.Finished));
                    if (activeRootDtl)
                        throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_ExistTCGInvoice", $"VIN '{vin}' đã thuộc một hóa đơn gốc hiệu lực khác.", 409);
                }

                var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
                if (carVin != null)
                {
                    if (string.Equals(carVin.ModelCode, "HR-CKD", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(carVin.ModelCode, "TM HEV-CKD", StringComparison.OrdinalIgnoreCase))
                        throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_InvalidDetail_VIN_InvalidModelCode", $"Model '{carVin.ModelCode}' không được lập hóa đơn TCG.", 409);

                    var carRef = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.VIN == vin && c.AssemblyStatus != null);
                    var pdiRef = carRef == null ? await db.PdiVins.AsNoTracking().FirstOrDefaultAsync(p => p.VIN == vin && p.AssemblyStatus != null) : null;
                    var assembly = carRef?.AssemblyStatus ?? pdiRef?.AssemblyStatus
                        ?? (!string.IsNullOrWhiteSpace(carVin.ModelCode) && carVin.ModelCode.Contains("CKD", StringComparison.OrdinalIgnoreCase) ? "CKD"
                        : (!string.IsNullOrWhiteSpace(carVin.ModelCode) && carVin.ModelCode.Contains("CBU", StringComparison.OrdinalIgnoreCase) ? "CBU" : null));

                    if (string.Equals(assembly, "CKD", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(carVin.InvoiceNoFactory))
                        throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_InvalidDetail_SpecCKD_InvoiceNoFactoryNotNull", $"Xe CKD '{vin}' phải có số hóa đơn nhà máy (InvoiceNoFactory).", 409);
                    if (string.Equals(assembly, "CBU", StringComparison.OrdinalIgnoreCase) && !carVin.CustomsClearanceDate.HasValue)
                        throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceCreate_InvalidDetail_VIN_CustomsClearanceDateNotNull", $"Xe CBU '{vin}' phải có ngày thông quan hải quan (CustomsClearanceDate).", 409);
                }

                var baseAmt = isAdj && d.DiffPrice != 0 ? d.DiffPrice : d.TCGUnitPrice;
                var vatRate = d.TCGVAT >= 0 ? d.TCGVAT : req.VAT;
                var vatAmt = Math.Round(baseAmt * (vatRate / 100m), 0);

                master.Details.Add(new VatTcgInvoiceDetail
                {
                    TCGInvoiceCode = code,
                    VIN = vin,
                    ModelCode = d.ModelCode?.Trim(),
                    SpecCode = d.SpecCode?.Trim(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    EngineNo = d.EngineNo?.Trim(),
                    ProductionYear = d.ProductionYear?.Trim(),
                    TCGUnitPrice = d.TCGUnitPrice,
                    TCGVAT = vatRate,
                    DonGia = baseAmt,
                    TienThueGTGT = vatAmt,
                    TongTienGTGT = vatAmt,
                    DiffPrice = d.DiffPrice,
                    THANHTIEN = baseAmt,
                    FlagisHTC = flagHtc,
                    FlagNotCheckDocReq = master.FlagNotCheckDocReq,
                    TCGStatusDetail = VatTcgInvoiceConst.Status.Pending
                });
            }

            master.CongTien_Hang = master.Details.Sum(x => x.THANHTIEN);
            master.CongTien_ThueGTGT = master.Details.Sum(x => x.TienThueGTGT);
            master.CongTien_TT = master.CongTien_Hang + master.CongTien_ThueGTGT;

            db.VatTcgInvoices.Add(master);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    /// <summary>Số hóa đơn tuần tự theo ký hiệu (InvoiceIDCode) + năm: max trong DB + 1, định dạng 7 chữ số.</summary>
    private async Task<string> NextInvoiceNoAsync(string? series, int year)
    {
        var s = series?.Trim();
        var nos = await db.VatTcgInvoices.AsNoTracking()
            .Where(x => x.InvoiceIDCode == s && x.TCGInvoiceNo != null && x.TCGInvoiceDate.HasValue && x.TCGInvoiceDate.Value.Year == year)
            .Select(x => x.TCGInvoiceNo!)
            .ToListAsync();
        long max = 0;
        foreach (var n in nos)
            if (long.TryParse(n, out var v) && v > max) max = v;
        return (max + 1).ToString("D7");
    }

    private static string ComputeLookupCode(string? series, string invoiceNo, DateTime invoiceDate, string refCode, decimal total)
    {
        var raw = $"{series}|{invoiceNo}|{invoiceDate:yyyyMMdd}|{refCode}|{total:0.##}";
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(raw)))[..34];
    }

    public async Task<VatTcgInvoice> IssueHQAsync(string code, VatTcgIssueReq? req, string user)
    {
        var k = (code ?? "").Trim();
        var master = await db.VatTcgInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.TCGInvoiceCode == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceNotFound", $"Không tìm thấy hóa đơn '{k}'.", 404);
        if (master.VatTCGStatus != VatTcgInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceNotFound", $"Hóa đơn '{k}' phải ở trạng thái P mới được phát hành (hiện tại: {master.VatTCGStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            var invDate = req?.TCGInvoiceDate ?? DateTime.Today;
            var invNo = string.IsNullOrWhiteSpace(req?.TCGInvoiceNo)
                ? await NextInvoiceNoAsync(master.InvoiceIDCode, invDate.Year)
                : req!.TCGInvoiceNo!.Trim();
            master.VatTCGStatus = VatTcgInvoiceConst.Status.Approved;
            master.TCGInvoiceNo = invNo;
            master.TCGInvoiceDate = invDate;
            // Mã tra cứu: ưu tiên mã CQT trả về; nếu CQT offline thì sinh mã SHA-256 xác định (deterministic)
            master.OS_HDDT_InvoiceCode = !string.IsNullOrWhiteSpace(req?.OS_HDDT_InvoiceCode)
                ? req!.OS_HDDT_InvoiceCode!.Trim()
                : ComputeLookupCode(master.InvoiceIDCode, invNo, invDate, master.TCGInvoiceCode, master.CongTien_TT);
            master.ApprovedBy = user;
            master.ApprovedDate = now;
            master.LogLUDateTime = now;
            master.LogLUBy = user;

            foreach (var d in master.Details)
            {
                d.TCGStatusDetail = VatTcgInvoiceConst.Status.Approved;
                d.TCGInvoiceNo = invNo;
                d.TCGInvoiceDate = invDate;
                d.ApprovedBy = user;
                d.ApprovedDate = now;
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<VatTcgInvoice> RetrieveHQAsync(string code, string? reason, string user)
    {
        var k = (code ?? "").Trim();
        var master = await db.VatTcgInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.TCGInvoiceCode == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceNotFound", $"Không tìm thấy hóa đơn '{k}'.", 404);
        if (master.VatTCGStatus != VatTcgInvoiceConst.Status.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceNotFound", $"Chỉ hóa đơn đã phát hành (A) mới được thu hồi (hiện tại: {master.VatTCGStatus}).", 409);

        var detailVins = master.Details.Select(d => d.VIN).Where(v => !string.IsNullOrWhiteSpace(v)).ToList();
        if (detailVins.Count > 0)
        {
            var hasHtcInv = await db.VatHtcInvoiceDetails.AsNoTracking().AnyAsync(v =>
                detailVins.Contains(v.VIN)
                && (v.HTCStatusDetail == VatHtcInvoiceConst.Status.Pending
                    || v.HTCStatusDetail == VatHtcInvoiceConst.Status.Finished
                    || v.HTCStatusDetail == "A"));
            if (hasHtcInv)
                throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceApprove_ExistHTCInvoice", "VIN trên hóa đơn TCG đã phát sinh hóa đơn HTC xuất cho đại lý, không được thu hồi.", 409);
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            master.VatTCGStatus = VatTcgInvoiceConst.Status.Cancel;
            if (!string.IsNullOrWhiteSpace(reason)) master.Adj_DeleteReason = reason.Trim();
            master.LogLUDateTime = now;
            master.LogLUBy = user;
            foreach (var d in master.Details) d.TCGStatusDetail = VatTcgInvoiceConst.Status.Cancel;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<VatTcgInvoice> DeleteDetailHQAsync(string code, string vin, string user)
    {
        var k = (code ?? "").Trim();
        var master = await db.VatTcgInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.TCGInvoiceCode == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceNotFound", $"Không tìm thấy hóa đơn '{k}'.", 404);
        if (master.VatTCGStatus != VatTcgInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceDtlNotFound", "Chỉ hóa đơn trạng thái P mới được xóa dòng chi tiết.", 409);
        var dtl = master.Details.FirstOrDefault(d => d.VIN == vin.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceDtlNotFound", $"Không tìm thấy VIN '{vin}' trên hóa đơn.", 404);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            master.Details.Remove(dtl);
            db.VatTcgInvoiceDetails.Remove(dtl);
            master.CongTien_Hang = master.Details.Sum(x => x.THANHTIEN);
            master.CongTien_ThueGTGT = master.Details.Sum(x => x.TienThueGTGT);
            master.CongTien_TT = master.CongTien_Hang + master.CongTien_ThueGTGT;
            master.LogLUDateTime = DateTime.UtcNow;
            master.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return master;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteHQAsync(string code, string user)
    {
        var k = (code ?? "").Trim();
        var master = await db.VatTcgInvoices.Include(x => x.Details).FirstOrDefaultAsync(x => x.TCGInvoiceCode == k)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceNotFound", $"Không tìm thấy hóa đơn '{k}'.", 404);
        if (master.VatTCGStatus != VatTcgInvoiceConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_VAT_TCGInvoiceNotFound", $"Chỉ hóa đơn trạng thái P mới được xóa (hiện tại: {master.VatTCGStatus}).", 409);
        if (string.Equals(master.SourceInvoiceCode, VatTcgInvoiceConst.SourceCode.InvoiceReplace, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.VAT_TCGInvoiceDelete_NotDelInvoiceReplace", $"Không được xóa hóa đơn thay thế '{k}'.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.VatTcgInvoices.Remove(master);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<byte[]> ExportExcelAsync(VatTcgInvoiceSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("VAT_TCGInvoice");
        string[] headers = ["Mã tham chiếu", "Số HĐ", "Pháp nhân", "Loại ĐC", "Tiền hàng", "Thuế GTGT", "Tổng TT", "Trạng thái", "Ngày tạo"];
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int r = 2;
        foreach (var x in res.Items)
        {
            ws.Cells[r, 1].Value = x.TCGInvoiceCode;
            ws.Cells[r, 2].Value = x.TCGInvoiceNo;
            ws.Cells[r, 3].Value = x.FlagisHTC;
            ws.Cells[r, 4].Value = x.InvoiceAdjType;
            ws.Cells[r, 5].Value = x.CongTien_Hang;
            ws.Cells[r, 6].Value = x.CongTien_ThueGTGT;
            ws.Cells[r, 7].Value = x.CongTien_TT;
            ws.Cells[r, 8].Value = x.VatTCGStatus;
            ws.Cells[r, 9].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
