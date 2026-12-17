using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public class InvoiceTempInvoiceSearchFilter
{
    public string? KeyWord { get; set; }
    public string? DealerCode { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class InvoiceTempInvoiceCreateReq
{
    public string TInvoiceCode { get; set; } = "";
    public string? NetworkID { get; set; }
    public string DealerCode { get; set; } = "";
    public string? MST { get; set; }
    public string? PaymentMethodCode { get; set; }
    public string? InvoiceType { get; set; }
    public string TInvoiceName { get; set; } = "";
    public string? FormNo { get; set; }
    public string? Sign { get; set; }
    public string? InvoiceCode { get; set; }
    public string? NNTName { get; set; }
    public string? NNTAddress { get; set; }
    public string? NNTPhone { get; set; }
    public string? NNTFax { get; set; }
    public string? NNTEmail { get; set; }
    public string? NNTWebsite { get; set; }
    public string? NNTAccNo { get; set; }
    public string? NNTBankName { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class InvoiceTempInvoiceUpdateReq
{
    public string? TInvoiceName { get; set; }
    public string? MST { get; set; }
    public string? FormNo { get; set; }
    public string? Sign { get; set; }
    public string? InvoiceCode { get; set; }
    public string? NNTName { get; set; }
    public string? NNTAddress { get; set; }
    public string? NNTPhone { get; set; }
    public string? NNTEmail { get; set; }
    public string? NNTAccNo { get; set; }
    public string? NNTBankName { get; set; }
    public string? FlagActive { get; set; }
}

public interface IInvoiceTempInvoiceService
{
    Task<PagedResult<InvoiceTempInvoice>> SearchAsync(InvoiceTempInvoiceSearchFilter filter);
    Task<List<InvoiceTempInvoice>> GetByDealerCodeAsync(string dealerCode);
    Task<InvoiceTempInvoice?> GetByIdAsync(int id);
    Task<InvoiceTempInvoice> CreateAsync(InvoiceTempInvoiceCreateReq req, string user);
    Task<InvoiceTempInvoice> UpdateAsync(int id, InvoiceTempInvoiceUpdateReq req, string user);
    Task DeleteAsync(int id);
    Task<byte[]> ExportAsync(InvoiceTempInvoiceSearchFilter filter);
}

/// <summary>
/// Quản lý mẫu hóa đơn QInvoice theo Đại lý — port 1:1 InvoiceTempInvoiceController.cs.
/// </summary>
public class InvoiceTempInvoiceService(AppDbContext db) : IInvoiceTempInvoiceService
{
    public async Task<PagedResult<InvoiceTempInvoice>> SearchAsync(InvoiceTempInvoiceSearchFilter f)
    {
        var q = db.InvoiceTempInvoices.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.TInvoiceCode, pat, "\\")
                || EF.Functions.Like(x.TInvoiceName, pat, "\\")
                || (x.Sign != null && EF.Functions.Like(x.Sign, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var fa = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == fa);
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.DealerCode).ThenBy(x => x.TInvoiceCode)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<InvoiceTempInvoice>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<List<InvoiceTempInvoice>> GetByDealerCodeAsync(string dealerCode)
    {
        var dc = (dealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc))
            throw new CarDomainException("ErridNDMSSales.InvoiceTempInvoiceGetAllActive_InvalidDealerCode", "Mã đại lý không được trống!");
        return await db.InvoiceTempInvoices.AsNoTracking()
            .Where(x => x.DealerCode == dc && x.FlagActive == "1")
            .OrderBy(x => x.TInvoiceCode).ToListAsync();
    }

    public async Task<InvoiceTempInvoice?> GetByIdAsync(int id)
        => await db.InvoiceTempInvoices.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<InvoiceTempInvoice> CreateAsync(InvoiceTempInvoiceCreateReq req, string user)
    {
        var code = (req.TInvoiceCode ?? "").Trim();
        var dc = (req.DealerCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc))
            throw new CarDomainException("ErridNDMSSales.InvoiceTempInvoiceGetAllActive_InvalidDealerCode", "Mã đại lý không được trống!");
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(req.TInvoiceName))
            throw new CarDomainException("ErridNDMSSales.OSQInvoice_Invoice_TempInvoice_Get", "Mã mẫu và tên mẫu hóa đơn không được trống.");

        if (await db.InvoiceTempInvoices.AsNoTracking().AnyAsync(x => x.TInvoiceCode == code && x.DealerCode == dc))
            throw new CarDomainException("ErridNDMSSales.OSQInvoice_Invoice_TempInvoice_Get", $"Mẫu hóa đơn '{code}' của ĐL '{dc}' đã tồn tại.", 409);

        var e = new InvoiceTempInvoice
        {
            TInvoiceCode = code,
            NetworkID = req.NetworkID?.Trim(),
            DealerCode = dc,
            MST = req.MST?.Trim(),
            PaymentMethodCode = req.PaymentMethodCode?.Trim(),
            InvoiceType = req.InvoiceType?.Trim(),
            TInvoiceName = req.TInvoiceName.Trim(),
            FormNo = req.FormNo?.Trim(),
            Sign = req.Sign?.Trim(),
            InvoiceCode = req.InvoiceCode?.Trim(),
            NNTName = req.NNTName?.Trim(),
            NNTAddress = req.NNTAddress?.Trim(),
            NNTPhone = req.NNTPhone?.Trim(),
            NNTFax = req.NNTFax?.Trim(),
            NNTEmail = req.NNTEmail?.Trim(),
            NNTWebsite = req.NNTWebsite?.Trim(),
            NNTAccNo = req.NNTAccNo?.Trim(),
            NNTBankName = req.NNTBankName?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.InvoiceTempInvoices.Add(e);
        await db.SaveChangesAsync();
        return e;
    }

    public async Task<InvoiceTempInvoice> UpdateAsync(int id, InvoiceTempInvoiceUpdateReq req, string user)
    {
        var e = await db.InvoiceTempInvoices.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("ErridNDMSSales.OSQInvoice_Invoice_TempInvoice_Get", $"Không tìm thấy mẫu hóa đơn #{id}.", 404);

        if (req.TInvoiceName != null) e.TInvoiceName = req.TInvoiceName.Trim();
        if (req.MST != null) e.MST = req.MST.Trim();
        if (req.FormNo != null) e.FormNo = req.FormNo.Trim();
        if (req.Sign != null) e.Sign = req.Sign.Trim();
        if (req.InvoiceCode != null) e.InvoiceCode = req.InvoiceCode.Trim();
        if (req.NNTName != null) e.NNTName = req.NNTName.Trim();
        if (req.NNTAddress != null) e.NNTAddress = req.NNTAddress.Trim();
        if (req.NNTPhone != null) e.NNTPhone = req.NNTPhone.Trim();
        if (req.NNTEmail != null) e.NNTEmail = req.NNTEmail.Trim();
        if (req.NNTAccNo != null) e.NNTAccNo = req.NNTAccNo.Trim();
        if (req.NNTBankName != null) e.NNTBankName = req.NNTBankName.Trim();
        if (req.FlagActive != null) e.FlagActive = req.FlagActive.Trim();
        e.LogLUDateTime = DateTime.UtcNow;
        e.LogLUBy = user;
        await db.SaveChangesAsync();
        return e;
    }

    public async Task DeleteAsync(int id)
    {
        var e = await db.InvoiceTempInvoices.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("ErridNDMSSales.OSQInvoice_Invoice_TempInvoice_Get", $"Không tìm thấy mẫu hóa đơn #{id}.", 404);
        db.InvoiceTempInvoices.Remove(e);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportAsync(InvoiceTempInvoiceSearchFilter f)
    {
        f.PageIndex = 0; f.PageSize = 5000;
        var res = await SearchAsync(f);
        return Wave15Util.ExportExcel("Invoice_TempInvoice",
            ["Mã mẫu", "Đại lý", "Tên mẫu", "MST", "Mẫu số", "Ký hiệu", "Ngân hàng", "STK", "Active"],
            res.Items,
            x => [x.TInvoiceCode, x.DealerCode, x.TInvoiceName, x.MST, x.FormNo, x.Sign, x.NNTBankName, x.NNTAccNo, x.FlagActive]);
    }
}
