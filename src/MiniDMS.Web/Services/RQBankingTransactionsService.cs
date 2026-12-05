using System.Globalization;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm RQ_BankingTransactions — port 1:1 RQBankingTransactionsController.Search.</summary>
public class RQBankingTransSearchFilter
{
    public string? KeyWord { get; set; } // LIKE RQ_BankingTransNo / DealerCode / BankCode / RefBankCode
    public string? RQ_BankingTransNo { get; set; } // ==
    public string? DealerCode { get; set; } // ==
    public string? BankCode { get; set; } // ==
    public string? RefBankCode { get; set; } // ==
    public string? BkTransStatus { get; set; } // ==
    public string? BkTransBankStatus { get; set; } // ==
    public string? CreatedDateFrom { get; set; }
    public string? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class RQBankingTransPmtInput
{
    public string? BkTransType { get; set; }
    public string? PaymentNo { get; set; }
    public string? PaymentType { get; set; }
    public string? DisbursementType { get; set; }
    public decimal TransferAmount { get; set; }
    public int LoanPeriod { get; set; }
    public decimal InterestRate { get; set; }
    public string? ReceivingUnit { get; set; }
    public string? BankAccountReceive { get; set; }
    public string? BankNameReceive { get; set; }
    public string? ProvinceName { get; set; }
    public string? DisbursementRequestDate { get; set; }
    public string? Remark { get; set; }
    public string? InvoiceNo { get; set; }
    public string? Representative { get; set; }
    public string? FlagAuthority { get; set; }
    public string? AuthorityInfo { get; set; }
    public string? PaymentBankCode { get; set; }
}

public class RQBankingTransPmtDtlInput
{
    public string CarId { get; set; } = "";
    public string? DlrCtrNo { get; set; }
    public decimal PMTPercent { get; set; }
    public decimal PMTAmount { get; set; }
    public decimal AmountActual { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? VIN { get; set; }
}

public class RQBankingTransGrtInput
{
    public string? BkTransType { get; set; }
    public string? GuaranteeType { get; set; }
    public decimal TotalAmount { get; set; }
    public int DateExpiredValue { get; set; }
    public string? GrtForm { get; set; }
    public string? GrtReceive { get; set; }
    public string? GrtReceiveAddress { get; set; }
    public string? DisbursementRequestDate { get; set; }
    public string? GrtRecPosition { get; set; }
    public string? GrtRecDepartment { get; set; }
    public string? GrtRecPersonAddress { get; set; }
}

public class RQBankingTransGrtDtlInput
{
    public string CarId { get; set; } = "";
    public string? DlrCtrNo { get; set; }
    public decimal GrtPercent { get; set; }
    public decimal GrtAmount { get; set; }
    public decimal AmountActual { get; set; }
    public string? ModelCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? VIN { get; set; }
}

public class RQBankingTransAttachFileInput
{
    public int FileIndex { get; set; }
    public string? BkTransFileType { get; set; }
    public string? BkTransFilePath { get; set; }
    public string? BkTransFileName { get; set; }
    public string? FlagDlrCtr { get; set; }
}

public class RQBankingTransCreateReq
{
    public string? RQ_BankingTransNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? MD_DealerName { get; set; }
    public string? MD_TaxCode { get; set; }
    public string BankCode { get; set; } = "";
    public string? MB_BankName { get; set; }
    public string? BizResNumber { get; set; }
    public string? Remark { get; set; }
    public List<RQBankingTransPmtInput> Pmts { get; set; } = [];
    public List<RQBankingTransPmtDtlInput> PmtDtls { get; set; } = [];
    public List<RQBankingTransGrtInput> Grts { get; set; } = [];
    public List<RQBankingTransGrtDtlInput> GrtDtls { get; set; } = [];
    public List<RQBankingTransAttachFileInput> AttachFiles { get; set; } = [];
}

public class RQBankingTransUpdateReq
{
    public string? BankCode { get; set; }
    public string? MB_BankName { get; set; }
    public string? BizResNumber { get; set; }
    public string? Remark { get; set; }
    public string? RefBankCode { get; set; }
    public string? BankRemark { get; set; }
    public List<RQBankingTransPmtInput>? Pmts { get; set; }
    public List<RQBankingTransPmtDtlInput>? PmtDtls { get; set; }
    public List<RQBankingTransGrtInput>? Grts { get; set; }
    public List<RQBankingTransGrtDtlInput>? GrtDtls { get; set; }
    public List<RQBankingTransAttachFileInput>? AttachFiles { get; set; }
}

public interface IRQBankingTransactionsService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<RQBankingTransaction>> SearchAsync(RQBankingTransSearchFilter filter);
    Task<RQBankingTransaction?> GetByIdAsync(int id);
    Task<RQBankingTransaction?> GetByNoAsync(string no);
    Task<RQBankingTransaction> CreateDLAsync(RQBankingTransCreateReq req, string user);
    Task<RQBankingTransaction> UpdateDLAsync(string no, RQBankingTransUpdateReq req, string user);
    Task<RQBankingTransaction> PushBankDLAsync(string no, string user);
    Task<RQBankingTransaction> CancelDLAsync(string no, string user);
    Task DeleteDLAsync(string no, string user);
    Task<byte[]> ExportExcelAsync(RQBankingTransSearchFilter filter);
}

public class RQBankingTransactionsService(AppDbContext db) : IRQBankingTransactionsService
{
    static RQBankingTransactionsService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    private static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"BKTR{DateTime.UtcNow:yyyyMMdd}";
        var pat = $"{prefix.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
        var count = await db.RQBankingTransactions.AsNoTracking()
            .CountAsync(x => EF.Functions.Like(x.RQ_BankingTransNo, pat, "\\"));
        return $"{prefix}{(count + 1):D4}";
    }

    private IQueryable<RQBankingTransaction> BuildQuery(RQBankingTransSearchFilter f)
    {
        var q = db.RQBankingTransactions.AsNoTracking()
            .Include(x => x.Pmts)
            .Include(x => x.PmtDtls)
            .Include(x => x.Grts)
            .Include(x => x.GrtDtls)
            .Include(x => x.AttachFiles)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.RQ_BankingTransNo, pat, "\\")
                || EF.Functions.Like(x.DealerCode, pat, "\\")
                || EF.Functions.Like(x.BankCode, pat, "\\")
                || (x.RefBankCode != null && EF.Functions.Like(x.RefBankCode, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.RQ_BankingTransNo)) { var rno = f.RQ_BankingTransNo.Trim(); q = q.Where(x => x.RQ_BankingTransNo == rno); }
        if (!string.IsNullOrWhiteSpace(f.DealerCode)) { var dc = f.DealerCode.Trim(); q = q.Where(x => x.DealerCode == dc); }
        if (!string.IsNullOrWhiteSpace(f.BankCode)) { var bc = f.BankCode.Trim(); q = q.Where(x => x.BankCode == bc); }
        if (!string.IsNullOrWhiteSpace(f.RefBankCode)) { var rbc = f.RefBankCode.Trim(); q = q.Where(x => x.RefBankCode == rbc); }
        if (!string.IsNullOrWhiteSpace(f.BkTransStatus)) { var st = f.BkTransStatus.Trim(); q = q.Where(x => x.BkTransStatus == st); }
        if (!string.IsNullOrWhiteSpace(f.BkTransBankStatus)) { var bst = f.BkTransBankStatus.Trim(); q = q.Where(x => x.BkTransBankStatus == bst); }
        if (!string.IsNullOrWhiteSpace(f.CreatedDateFrom) && DateTime.TryParse(f.CreatedDateFrom.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var df))
            q = q.Where(x => x.CreatedDate >= df.Date);
        if (!string.IsNullOrWhiteSpace(f.CreatedDateTo) && DateTime.TryParse(f.CreatedDateTo.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            q = q.Where(x => x.CreatedDate < dt.Date.AddDays(1));
        return q;
    }

    public async Task<PagedResult<RQBankingTransaction>> SearchAsync(RQBankingTransSearchFilter f)
    {
        var q = BuildQuery(f);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize)
            .Take(f.PageSize)
            .ToListAsync();
        return new PagedResult<RQBankingTransaction>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<RQBankingTransaction?> GetByIdAsync(int id)
        => await db.RQBankingTransactions.AsNoTracking()
            .Include(x => x.Pmts).Include(x => x.PmtDtls)
            .Include(x => x.Grts).Include(x => x.GrtDtls)
            .Include(x => x.AttachFiles)
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<RQBankingTransaction?> GetByNoAsync(string no)
    {
        var k = no.Trim();
        return await db.RQBankingTransactions.AsNoTracking()
            .Include(x => x.Pmts).Include(x => x.PmtDtls)
            .Include(x => x.Grts).Include(x => x.GrtDtls)
            .Include(x => x.AttachFiles)
            .FirstOrDefaultAsync(x => x.RQ_BankingTransNo == k);
    }

    public async Task<RQBankingTransaction> CreateDLAsync(RQBankingTransCreateReq req, string user)
    {
        var dc = (req.DealerCode ?? "").Trim();
        var bc = (req.BankCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(dc))
            throw new CarDomainException("ErridNDMSSales.RQBankingTransactionsCreateDL_DealerCodeIsNullOrEmpty", "Mã đại lý (DealerCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(bc))
            throw new CarDomainException("ErridNDMSSales.RQBankingTransactionsCreateDL_BankCodeIsNullOrEmpty", "Mã ngân hàng (BankCode) không được rỗng.");

        var no = string.IsNullOrWhiteSpace(req.RQ_BankingTransNo) ? await GetSeqAsync() : req.RQ_BankingTransNo.Trim();
        if (await db.RQBankingTransactions.AsNoTracking().AnyAsync(x => x.RQ_BankingTransNo == no))
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_CheckDB_BankingTransNoExist", $"Số đề nghị '{no}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var e = new RQBankingTransaction
            {
                RQ_BankingTransNo = no,
                DealerCode = dc,
                MD_DealerName = req.MD_DealerName?.Trim(),
                MD_TaxCode = req.MD_TaxCode?.Trim(),
                BankCode = bc,
                MB_BankName = req.MB_BankName?.Trim(),
                BizResNumber = req.BizResNumber?.Trim(),
                Remark = req.Remark?.Trim(),
                BkTransStatus = RQBankingTransConst.BkTransStatus.Pending,
                BkTransBankStatus = RQBankingTransConst.BkTransBankStatus.Pending,
                CreatedDate = now,
                CreatedBy = user,
                LogLUDateTime = now,
                LogLUBy = user,
                Pmts = (req.Pmts ?? []).Select(p => new RQBankingTransPmt
                {
                    RQ_BankingTransNo = no,
                    BkTransType = p.BkTransType?.Trim(),
                    PaymentNo = p.PaymentNo?.Trim(),
                    PaymentType = p.PaymentType?.Trim(),
                    DisbursementType = p.DisbursementType?.Trim(),
                    TransferAmount = p.TransferAmount,
                    LoanPeriod = p.LoanPeriod,
                    InterestRate = p.InterestRate,
                    ReceivingUnit = p.ReceivingUnit?.Trim(),
                    BankAccountReceive = p.BankAccountReceive?.Trim(),
                    BankNameReceive = p.BankNameReceive?.Trim(),
                    ProvinceName = p.ProvinceName?.Trim(),
                    DisbursementRequestDate = p.DisbursementRequestDate?.Trim(),
                    Remark = p.Remark?.Trim(),
                    InvoiceNo = p.InvoiceNo?.Trim(),
                    Representative = p.Representative?.Trim(),
                    FlagAuthority = p.FlagAuthority?.Trim(),
                    AuthorityInfo = p.AuthorityInfo?.Trim(),
                    PaymentBankCode = p.PaymentBankCode?.Trim()
                }).ToList(),
                PmtDtls = (req.PmtDtls ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).Select(d => new RQBankingTransPmtDtl
                {
                    RQ_BankingTransNo = no,
                    CarId = d.CarId.Trim(),
                    DlrCtrNo = d.DlrCtrNo?.Trim(),
                    PMTPercent = d.PMTPercent,
                    PMTAmount = d.PMTAmount,
                    AmountActual = d.AmountActual,
                    ModelCode = d.ModelCode?.Trim(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    VIN = d.VIN?.Trim()
                }).ToList(),
                Grts = (req.Grts ?? []).Select(g => new RQBankingTransGrt
                {
                    RQ_BankingTransNo = no,
                    BkTransType = g.BkTransType?.Trim(),
                    GuaranteeType = g.GuaranteeType?.Trim(),
                    TotalAmount = g.TotalAmount,
                    DateExpiredValue = g.DateExpiredValue,
                    GrtForm = g.GrtForm?.Trim(),
                    GrtReceive = g.GrtReceive?.Trim(),
                    GrtReceiveAddress = g.GrtReceiveAddress?.Trim(),
                    DisbursementRequestDate = g.DisbursementRequestDate?.Trim(),
                    GrtRecPosition = g.GrtRecPosition?.Trim(),
                    GrtRecDepartment = g.GrtRecDepartment?.Trim(),
                    GrtRecPersonAddress = g.GrtRecPersonAddress?.Trim()
                }).ToList(),
                GrtDtls = (req.GrtDtls ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).Select(d => new RQBankingTransGrtDtl
                {
                    RQ_BankingTransNo = no,
                    CarId = d.CarId.Trim(),
                    DlrCtrNo = d.DlrCtrNo?.Trim(),
                    GrtPercent = d.GrtPercent,
                    GrtAmount = d.GrtAmount,
                    AmountActual = d.AmountActual,
                    ModelCode = d.ModelCode?.Trim(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    VIN = d.VIN?.Trim()
                }).ToList(),
                AttachFiles = (req.AttachFiles ?? [])
                    .Where(a => !string.IsNullOrWhiteSpace(a.BkTransFileName) || !string.IsNullOrWhiteSpace(a.BkTransFilePath))
                    .Select((a, idx) => new RQBankingTransAttachFile
                    {
                        RQ_BankingTransNo = no,
                        FileIndex = a.FileIndex > 0 ? a.FileIndex : idx + 1,
                        BkTransFileType = a.BkTransFileType?.Trim(),
                        BkTransFilePath = a.BkTransFilePath?.Trim(),
                        BkTransFileName = a.BkTransFileName?.Trim(),
                        FlagDlrCtr = a.FlagDlrCtr?.Trim() ?? "0"
                    }).ToList()
            };
            db.RQBankingTransactions.Add(e);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RQBankingTransaction> UpdateDLAsync(string no, RQBankingTransUpdateReq req, string user)
    {
        var k = (no ?? "").Trim();
        var e = await db.RQBankingTransactions
            .Include(x => x.Pmts).Include(x => x.PmtDtls)
            .Include(x => x.Grts).Include(x => x.GrtDtls)
            .Include(x => x.AttachFiles)
            .FirstOrDefaultAsync(x => x.RQ_BankingTransNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_CheckDB_BankingTransNoNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (e.BkTransStatus != RQBankingTransConst.BkTransStatus.Pending && e.BkTransStatus != RQBankingTransConst.BkTransStatus.Approve)
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_Save_InvalidBkTransStatus", $"Chỉ được sửa đề nghị ở trạng thái P/A (hiện tại: {e.BkTransStatus}).");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (!string.IsNullOrWhiteSpace(req.BankCode)) e.BankCode = req.BankCode.Trim();
            if (req.MB_BankName != null) e.MB_BankName = req.MB_BankName.Trim();
            if (req.BizResNumber != null) e.BizResNumber = req.BizResNumber.Trim();
            if (req.Remark != null) e.Remark = req.Remark.Trim();
            if (req.RefBankCode != null) e.RefBankCode = req.RefBankCode.Trim();
            if (req.BankRemark != null) e.BankRemark = req.BankRemark.Trim();

            if (req.Pmts != null)
            {
                db.RQBankingTransPmts.RemoveRange(e.Pmts);
                e.Pmts = req.Pmts.Select(p => new RQBankingTransPmt
                {
                    RQBankingTransactionId = e.Id,
                    RQ_BankingTransNo = e.RQ_BankingTransNo,
                    BkTransType = p.BkTransType?.Trim(),
                    PaymentNo = p.PaymentNo?.Trim(),
                    PaymentType = p.PaymentType?.Trim(),
                    DisbursementType = p.DisbursementType?.Trim(),
                    TransferAmount = p.TransferAmount,
                    LoanPeriod = p.LoanPeriod,
                    InterestRate = p.InterestRate,
                    ReceivingUnit = p.ReceivingUnit?.Trim(),
                    BankAccountReceive = p.BankAccountReceive?.Trim(),
                    BankNameReceive = p.BankNameReceive?.Trim(),
                    ProvinceName = p.ProvinceName?.Trim(),
                    DisbursementRequestDate = p.DisbursementRequestDate?.Trim(),
                    Remark = p.Remark?.Trim(),
                    InvoiceNo = p.InvoiceNo?.Trim(),
                    Representative = p.Representative?.Trim(),
                    FlagAuthority = p.FlagAuthority?.Trim(),
                    AuthorityInfo = p.AuthorityInfo?.Trim(),
                    PaymentBankCode = p.PaymentBankCode?.Trim()
                }).ToList();
            }
            if (req.PmtDtls != null)
            {
                db.RQBankingTransPmtDtls.RemoveRange(e.PmtDtls);
                e.PmtDtls = req.PmtDtls.Where(d => !string.IsNullOrWhiteSpace(d.CarId)).Select(d => new RQBankingTransPmtDtl
                {
                    RQBankingTransactionId = e.Id,
                    RQ_BankingTransNo = e.RQ_BankingTransNo,
                    CarId = d.CarId.Trim(),
                    DlrCtrNo = d.DlrCtrNo?.Trim(),
                    PMTPercent = d.PMTPercent,
                    PMTAmount = d.PMTAmount,
                    AmountActual = d.AmountActual,
                    ModelCode = d.ModelCode?.Trim(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    VIN = d.VIN?.Trim()
                }).ToList();
            }
            if (req.AttachFiles != null)
            {
                db.RQBankingTransAttachFiles.RemoveRange(e.AttachFiles);
                e.AttachFiles = req.AttachFiles
                    .Where(a => !string.IsNullOrWhiteSpace(a.BkTransFileName) || !string.IsNullOrWhiteSpace(a.BkTransFilePath))
                    .Select((a, idx) => new RQBankingTransAttachFile
                    {
                        RQBankingTransactionId = e.Id,
                        RQ_BankingTransNo = e.RQ_BankingTransNo,
                        FileIndex = a.FileIndex > 0 ? a.FileIndex : idx + 1,
                        BkTransFileType = a.BkTransFileType?.Trim(),
                        BkTransFilePath = a.BkTransFilePath?.Trim(),
                        BkTransFileName = a.BkTransFileName?.Trim(),
                        FlagDlrCtr = a.FlagDlrCtr?.Trim() ?? "0"
                    }).ToList();
            }
            if (req.Grts != null)
            {
                db.RQBankingTransGrts.RemoveRange(e.Grts);
                e.Grts = req.Grts.Select(g => new RQBankingTransGrt
                {
                    RQBankingTransactionId = e.Id,
                    RQ_BankingTransNo = e.RQ_BankingTransNo,
                    BkTransType = g.BkTransType?.Trim(),
                    GuaranteeType = g.GuaranteeType?.Trim(),
                    TotalAmount = g.TotalAmount,
                    DateExpiredValue = g.DateExpiredValue,
                    GrtForm = g.GrtForm?.Trim(),
                    GrtReceive = g.GrtReceive?.Trim(),
                    GrtReceiveAddress = g.GrtReceiveAddress?.Trim(),
                    DisbursementRequestDate = g.DisbursementRequestDate?.Trim(),
                    GrtRecPosition = g.GrtRecPosition?.Trim(),
                    GrtRecDepartment = g.GrtRecDepartment?.Trim(),
                    GrtRecPersonAddress = g.GrtRecPersonAddress?.Trim()
                }).ToList();
            }
            if (req.GrtDtls != null)
            {
                db.RQBankingTransGrtDtls.RemoveRange(e.GrtDtls);
                e.GrtDtls = req.GrtDtls.Where(d => !string.IsNullOrWhiteSpace(d.CarId)).Select(d => new RQBankingTransGrtDtl
                {
                    RQBankingTransactionId = e.Id,
                    RQ_BankingTransNo = e.RQ_BankingTransNo,
                    CarId = d.CarId.Trim(),
                    DlrCtrNo = d.DlrCtrNo?.Trim(),
                    GrtPercent = d.GrtPercent,
                    GrtAmount = d.GrtAmount,
                    AmountActual = d.AmountActual,
                    ModelCode = d.ModelCode?.Trim(),
                    SpecDescription = d.SpecDescription?.Trim(),
                    VIN = d.VIN?.Trim()
                }).ToList();
            }
            if (req.AttachFiles != null)
            {
                db.RQBankingTransAttachFiles.RemoveRange(e.AttachFiles);
                e.AttachFiles = req.AttachFiles
                    .Where(a => !string.IsNullOrWhiteSpace(a.BkTransFileName) || !string.IsNullOrWhiteSpace(a.BkTransFilePath))
                    .Select((a, idx) => new RQBankingTransAttachFile
                    {
                        RQBankingTransactionId = e.Id,
                        RQ_BankingTransNo = e.RQ_BankingTransNo,
                        FileIndex = a.FileIndex > 0 ? a.FileIndex : idx + 1,
                        BkTransFileType = a.BkTransFileType?.Trim(),
                        BkTransFilePath = a.BkTransFilePath?.Trim(),
                        BkTransFileName = a.BkTransFileName?.Trim(),
                        FlagDlrCtr = a.FlagDlrCtr?.Trim() ?? "0"
                    }).ToList();
            }

            e.LogLUDateTime = DateTime.UtcNow;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RQBankingTransaction> PushBankDLAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.RQBankingTransactionsPushBankDL_RQ_BankingTransNoIsNullOrEmpty", "Số đề nghị không được rỗng.");
        var e = await db.RQBankingTransactions.FirstOrDefaultAsync(x => x.RQ_BankingTransNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_CheckDB_BankingTransNoNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (e.BkTransStatus != RQBankingTransConst.BkTransStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_PushBank_StatusInvalid", $"Chỉ gửi ngân hàng khi trạng thái là P (hiện tại: {e.BkTransStatus}).");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.BkTransStatus = RQBankingTransConst.BkTransStatus.Approve;
            e.BkTransBankStatus = RQBankingTransConst.BkTransBankStatus.Pending1;
            e.RefBankCode ??= $"BANK-{e.RQ_BankingTransNo}";
            e.ApprovedDate = now;
            e.ApprovedBy = user;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<RQBankingTransaction> CancelDLAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.RQBankingTransactionsCancelDL_RQ_BankingTransNoIsNullOrEmpty", "Số đề nghị không được rỗng.");
        var e = await db.RQBankingTransactions.FirstOrDefaultAsync(x => x.RQ_BankingTransNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_CheckDB_BankingTransNoNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (e.BkTransStatus != RQBankingTransConst.BkTransStatus.Pending && e.BkTransStatus != RQBankingTransConst.BkTransStatus.Approve)
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_CheckDB_StatusNotMatched", $"Không thể hủy đề nghị ở trạng thái '{e.BkTransStatus}'.", 409);
        if (e.BkTransBankStatus is RQBankingTransConst.BkTransBankStatus.Approve1
            or RQBankingTransConst.BkTransBankStatus.Approve2
            or "A3")
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_CheckDB_StatusNotMatched", $"Không thể hủy đề nghị khi trạng thái ngân hàng đã duyệt ({e.BkTransBankStatus}).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.BkTransStatus = RQBankingTransConst.BkTransStatus.Cancel;
            e.BkTransBankStatus = RQBankingTransConst.BkTransBankStatus.Cancel;
            e.CancelDate = now;
            e.CancelBy = user;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return e;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteDLAsync(string no, string user)
    {
        var k = (no ?? "").Trim();
        if (string.IsNullOrWhiteSpace(k))
            throw new CarDomainException("ErridNDMSSales.RQBankingTransactionsDeleteDL_RQ_BankingTransNoIsNullOrEmpty", "Số đề nghị không được rỗng.");
        var e = await db.RQBankingTransactions.FirstOrDefaultAsync(x => x.RQ_BankingTransNo == k);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_CheckDB_BankingTransNoNotFound", $"Không tìm thấy đề nghị '{k}'.", 404);
        if (e.BkTransStatus != RQBankingTransConst.BkTransStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.RQ_BankingTransactions_CheckDB_StatusNotMatched", $"Chỉ được xóa đề nghị ở trạng thái P (hiện tại: {e.BkTransStatus}).");

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.RQBankingTransactions.Remove(e);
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

    public async Task<byte[]> ExportExcelAsync(RQBankingTransSearchFilter filter)
    {
        var list = (await SearchAsync(new RQBankingTransSearchFilter
        {
            KeyWord = filter.KeyWord,
            RQ_BankingTransNo = filter.RQ_BankingTransNo,
            DealerCode = filter.DealerCode,
            BankCode = filter.BankCode,
            RefBankCode = filter.RefBankCode,
            BkTransStatus = filter.BkTransStatus,
            BkTransBankStatus = filter.BkTransBankStatus,
            CreatedDateFrom = filter.CreatedDateFrom,
            CreatedDateTo = filter.CreatedDateTo,
            PageIndex = 0,
            PageSize = 5000
        })).Items;

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("RQ_BankingTransactions");
        string[] hdr = ["STT", "RQ_BankingTransNo", "DealerCode", "BankCode", "BkTransStatus", "BkTransBankStatus", "RefBankCode", "CreatedDate", "CreatedBy", "Remark"];
        for (int i = 0; i < hdr.Length; i++) ws.Cells[1, i + 1].Value = hdr[i];
        int r = 2;
        foreach (var x in list)
        {
            ws.Cells[r, 1].Value = r - 1;
            ws.Cells[r, 2].Value = x.RQ_BankingTransNo;
            ws.Cells[r, 3].Value = x.DealerCode;
            ws.Cells[r, 4].Value = x.BankCode;
            ws.Cells[r, 5].Value = x.BkTransStatus;
            ws.Cells[r, 6].Value = x.BkTransBankStatus;
            ws.Cells[r, 7].Value = x.RefBankCode;
            ws.Cells[r, 8].Value = x.CreatedDate.ToString("yyyy-MM-dd HH:mm");
            ws.Cells[r, 9].Value = x.CreatedBy;
            ws.Cells[r, 10].Value = x.Remark;
            r++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
