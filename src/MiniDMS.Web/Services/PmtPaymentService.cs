using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc tìm kiếm Pmt_Payment — port 1:1 từ PmtPaymentController.Search (strWhereClause_Pmt_Payment).
/// </summary>
public class PmtPaymentSearchFilter
{
    public string? PaymentNo { get; set; }
    public string? DealerCode { get; set; }
    public string? PaymentType { get; set; }
    public string? PaymentStatus { get; set; }
    public string? BankPaymentNo { get; set; }
    public string? AccountingRecordNo { get; set; }
    public string? BankCodeSend { get; set; }
    public string? BankCodeReceive { get; set; }
    public string? Funds { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? GuaranteeNo { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? PaymentEndDateFrom { get; set; }
    public DateTime? PaymentEndDateTo { get; set; }
    public DateTime? ApprovedDateFrom { get; set; }
    public DateTime? ApprovedDateTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtPaymentDetailCreateItem
{
    public string CarId { get; set; } = "";
    public string? GuaranteeNo { get; set; }
    public string? GuaranteeType { get; set; }
    public string? DlrCtrNo { get; set; }
    public decimal Amount { get; set; }
}

public class PmtPaymentCreateReq
{
    public string? PaymentNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? CompanyName { get; set; }
    public string? CompanyAddress { get; set; }
    public string PaymentType { get; set; } = PmtPaymentConst.PaymentType.Payment;
    public string? GuaranteeType { get; set; }
    public string? PaymentType_TTCORTTBL { get; set; }
    public string? BankPaymentNo { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountValue { get; set; }
    public string? BankCodeSend { get; set; }
    public string? BankNameSend { get; set; }
    public string? BankAccountSend { get; set; }
    public string? BankCodeReceive { get; set; }
    public string? BankNameReceive { get; set; }
    public string BankAccountReceive { get; set; } = "";
    public string Funds { get; set; } = PmtPaymentConst.Funds.Self;
    public string? BankLending { get; set; }
    public decimal? InterestRate { get; set; }
    public decimal? LoanPeriod { get; set; }
    public int? NumberOfDaysDeferredPayment { get; set; }
    public string? Remark { get; set; }
    public List<PmtPaymentDetailCreateItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Pmt_Payment (nullable chống wipe cột khi partial PUT / MVC Edit).</summary>
public class PmtPaymentUpdateReq
{
    public string? PaymentType { get; set; }
    public string? GuaranteeType { get; set; }
    public string? PaymentType_TTCORTTBL { get; set; }
    public string? BankPaymentNo { get; set; }
    public decimal? TotalAmount { get; set; }
    public decimal? DiscountValue { get; set; }
    public string? BankCodeSend { get; set; }
    public string? BankNameSend { get; set; }
    public string? BankAccountSend { get; set; }
    public string? BankCodeReceive { get; set; }
    public string? BankNameReceive { get; set; }
    public string? BankAccountReceive { get; set; }
    public string? Funds { get; set; }
    public string? BankLending { get; set; }
    public decimal? InterestRate { get; set; }
    public decimal? LoanPeriod { get; set; }
    public int? NumberOfDaysDeferredPayment { get; set; }
    public string? CompanyName { get; set; }
    public string? CompanyAddress { get; set; }
    public string? Remark { get; set; }
    public List<PmtPaymentDetailCreateItem>? Details { get; set; }
}

public record PmtPaymentApproveReq(string? AccountingRecordNo, DateTime? PaymentEndDate, string? TCF_RemarkTranfer, string? Remark);
public record PmtPaymentConfirmReq(string AccountingRecordNo, DateTime? PaymentEndDate);
public record PmtPaymentReasonReq(string RemarkReason);
public record PmtPaymentAccountingItem(string PaymentNo, string AccountingRecordNo);
public record PmtPaymentInterestRateItem(string PaymentNo, decimal InterestRate, decimal LoanPeriod);

public interface IPmtPaymentService
{
    Task<string> GetSeqForPaymentNoAsync(string? paymentType);
    Task<string> GetSeqForUNCNoAsync(string? dealerCode);
    string BuildUNCContent(string dealerCode, string paymentType, IEnumerable<string> carIds, IEnumerable<string?> guaranteeNos);

    Task<PagedResult<PmtPayment>> SearchAsync(PmtPaymentSearchFilter filter);
    Task<PmtPayment?> GetByIdAsync(int id);
    Task<PmtPayment?> GetByPaymentNoAsync(string paymentNo);
    Task<PmtPayment?> GetByAccountingRecordNoAsync(string accountingRecordNo);
    Task<bool> CheckAccountingRecordNoExistAsync(string accountingRecordNo, string? excludePaymentNo = null);

    Task<PmtPayment> CreateDLAsync(PmtPaymentCreateReq req, string user);
    Task<PmtPayment> UpdateDLAsync(string paymentNo, PmtPaymentUpdateReq req, string user);
    Task<PmtPayment> ApproveAHQAsync(string paymentNo, PmtPaymentApproveReq req, string user);
    Task<PmtPayment> ConfirmHQAsync(string paymentNo, PmtPaymentConfirmReq req, string user);
    Task<PmtPayment> UndoConfirmHQAsync(string paymentNo, string user);
    Task<PmtPayment> RejectAsync(string paymentNo, string remarkReason, string user);
    Task<PmtPayment> CancelHQAsync(string paymentNo, string remarkReason, string user);
    Task<int> UpdateAccountingRecordNoHQAsync(List<PmtPaymentAccountingItem> items, string user);
    Task<int> UpdateInterestRateHQAsync(List<PmtPaymentInterestRateItem> items, string user);
    Task<PmtPayment> PushBankDLAsync(string paymentNo, string user);
    Task<byte[]> ExportExcelAsync(PmtPaymentSearchFilter filter);
}

/// <summary>
/// Service nghiệp vụ Pmt_Payment — port 1:1 từ PmtPaymentController.cs (48 actions) & Payment.cs (Pmt_Payment_*).
/// Tích hợp side-effect trực tiếp với Car_Car (PaymentStatus, DutyCompletePercent, TotalCompletedDate) và Pmt_Guarantee (DateEnd, AvailableGuarantee).
/// </summary>
public class PmtPaymentService(AppDbContext db, IPmtGuaranteeService guaranteeService) : IPmtPaymentService
{
    public async Task<string> GetSeqForPaymentNoAsync(string? paymentType)
    {
        var type = string.IsNullOrWhiteSpace(paymentType) ? PmtPaymentConst.PaymentType.Payment : paymentType.Trim().ToUpperInvariant();
        if (!PmtPaymentConst.PaymentType.IsValid(type)) type = PmtPaymentConst.PaymentType.Payment;
        var prefix = $"{DateTime.Today:yyMM}{type}";
        var pattern = $"{prefix}%";
        var existing = await db.PmtPayments.AsNoTracking()
            .Where(x => EF.Functions.Like(x.PaymentNo, pattern))
            .Select(x => x.PaymentNo)
            .ToListAsync();

        var maxSeq = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > maxSeq)
                maxSeq = n;
        }
        return $"{prefix}{(maxSeq + 1):D5}";
    }

    public async Task<string> GetSeqForUNCNoAsync(string? dealerCode)
    {
        var dlr = string.IsNullOrWhiteSpace(dealerCode) ? "DL" : dealerCode.Trim().ToUpperInvariant();
        var prefix = $"UNC{DateTime.Today:yyMM}{dlr}";
        var pattern = $"{prefix}%";
        var existing = await db.PmtPayments.AsNoTracking()
            .Where(x => x.BankPaymentNo != null && EF.Functions.Like(x.BankPaymentNo, pattern))
            .Select(x => x.BankPaymentNo!)
            .ToListAsync();

        var maxSeq = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > maxSeq)
                maxSeq = n;
        }
        return $"{prefix}{(maxSeq + 1):D4}";
    }

    public string BuildUNCContent(string dealerCode, string paymentType, IEnumerable<string> carIds, IEnumerable<string?> guaranteeNos)
    {
        var cars = string.Join(", ", carIds.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s.Trim().ToUpperInvariant()).Distinct());
        var grts = string.Join(", ", guaranteeNos.Where(s => !string.IsNullOrWhiteSpace(s)).Select(s => s!.Trim().ToUpperInvariant()).Distinct());
        var dlr = (dealerCode ?? "").Trim().ToUpperInvariant();
        var pt = (paymentType ?? PmtPaymentConst.PaymentType.Payment).Trim().ToUpperInvariant();
        var baseText = string.IsNullOrEmpty(grts)
            ? $"{dlr} TT {pt} xe: {cars}"
            : $"{dlr} TT {pt} BL [{grts}] xe: {cars}";
        return baseText.Length <= 500 ? baseText : baseText[..500];
    }

    public async Task<PagedResult<PmtPayment>> SearchAsync(PmtPaymentSearchFilter f)
    {
        var q = db.PmtPayments.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.PaymentNo))
        {
            var p = $"%{f.PaymentNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.PaymentNo, p));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var d = f.DealerCode.Trim();
            q = q.Where(x => EF.Functions.Like(x.DealerCode, d));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentType))
        {
            var pt = f.PaymentType.Trim();
            q = q.Where(x => EF.Functions.Like(x.PaymentType, pt));
        }
        if (!string.IsNullOrWhiteSpace(f.PaymentStatus))
        {
            var st = f.PaymentStatus.Trim();
            q = q.Where(x => EF.Functions.Like(x.PaymentStatus, st));
        }
        if (!string.IsNullOrWhiteSpace(f.BankPaymentNo))
        {
            var p = $"%{f.BankPaymentNo.Trim()}%";
            q = q.Where(x => x.BankPaymentNo != null && EF.Functions.Like(x.BankPaymentNo, p));
        }
        if (!string.IsNullOrWhiteSpace(f.AccountingRecordNo))
        {
            var p = $"%{f.AccountingRecordNo.Trim()}%";
            q = q.Where(x => x.AccountingRecordNo != null && EF.Functions.Like(x.AccountingRecordNo, p));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCodeSend))
        {
            var p = $"%{f.BankCodeSend.Trim()}%";
            q = q.Where(x => x.BankCodeSend != null && EF.Functions.Like(x.BankCodeSend, p));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCodeReceive))
        {
            var p = $"%{f.BankCodeReceive.Trim()}%";
            q = q.Where(x => x.BankCodeReceive != null && EF.Functions.Like(x.BankCodeReceive, p));
        }
        if (!string.IsNullOrWhiteSpace(f.Funds))
        {
            var fn = f.Funds.Trim();
            q = q.Where(x => x.Funds == fn);
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var p = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, p)));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var p = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.VIN != null && EF.Functions.Like(d.VIN, p)));
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeNo))
        {
            var p = $"%{f.GuaranteeNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.GuaranteeNo != null && EF.Functions.Like(d.GuaranteeNo, p)));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.PaymentEndDateFrom.HasValue)
            q = q.Where(x => x.PaymentEndDate >= f.PaymentEndDateFrom.Value.Date);
        if (f.PaymentEndDateTo.HasValue)
            q = q.Where(x => x.PaymentEndDate <= f.PaymentEndDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.ApprovedDateFrom.HasValue)
            q = q.Where(x => x.ApprovedDate >= f.ApprovedDateFrom.Value.Date);
        if (f.ApprovedDateTo.HasValue)
            q = q.Where(x => x.ApprovedDate <= f.ApprovedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var pageIndex = Math.Max(0, f.PageIndex);
        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 500);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenBy(x => x.PaymentNo)
            .Skip(pageIndex * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

        return new PagedResult<PmtPayment>(items, total, pageIndex, pageSize);
    }

    public Task<PmtPayment?> GetByIdAsync(int id)
        => db.PmtPayments.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<PmtPayment?> GetByPaymentNoAsync(string paymentNo)
    {
        var key = (paymentNo ?? "").Trim();
        return db.PmtPayments.Include(x => x.Details).FirstOrDefaultAsync(x => EF.Functions.Like(x.PaymentNo, key));
    }

    public Task<PmtPayment?> GetByAccountingRecordNoAsync(string accountingRecordNo)
    {
        var key = (accountingRecordNo ?? "").Trim();
        return db.PmtPayments.Include(x => x.Details).FirstOrDefaultAsync(x => x.AccountingRecordNo != null && EF.Functions.Like(x.AccountingRecordNo, key));
    }

    public async Task<bool> CheckAccountingRecordNoExistAsync(string accountingRecordNo, string? excludePaymentNo = null)
    {
        var key = (accountingRecordNo ?? "").Trim();
        if (string.IsNullOrEmpty(key)) return false;
        var q = db.PmtPayments.AsNoTracking().Where(x => x.AccountingRecordNo != null && EF.Functions.Like(x.AccountingRecordNo, key));
        if (!string.IsNullOrWhiteSpace(excludePaymentNo))
        {
            var ex = excludePaymentNo.Trim();
            q = q.Where(x => !EF.Functions.Like(x.PaymentNo, ex));
        }
        return await q.AnyAsync();
    }

    /// <summary>
    /// Port 1:1 PmtPaymentController.CreateDL (:815) → Biz Pmt_Payment_SaveX (Payment.cs:29942-30650).
    /// </summary>
    public async Task<PmtPayment> CreateDLAsync(PmtPaymentCreateReq req, string user)
    {
        var paymentType = (req.PaymentType ?? PmtPaymentConst.PaymentType.Payment).Trim().ToUpperInvariant();
        var paymentNo = string.IsNullOrWhiteSpace(req.PaymentNo)
            ? await GetSeqForPaymentNoAsync(paymentType)
            : req.PaymentNo.Trim().ToUpperInvariant();
        var dealerCode = (req.DealerCode ?? "").Trim().ToUpperInvariant();
        var bankAccountReceive = (req.BankAccountReceive ?? "").Trim();
        var funds = (req.Funds ?? PmtPaymentConst.Funds.Self).Trim();

        if (paymentNo.Length < PmtGuaranteeConst.MinLengthCode)
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidPaymentNo",
                $"Số phiếu thanh toán '{paymentNo}' phải có tối thiểu {PmtGuaranteeConst.MinLengthCode} ký tự.");

        if (await db.PmtPayments.AnyAsync(x => EF.Functions.Like(x.PaymentNo, paymentNo)))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentFound",
                $"Số phiếu thanh toán '{paymentNo}' đã tồn tại trong hệ thống.", 409);

        if (string.IsNullOrEmpty(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidDealerCode", "Mã đại lý (DealerCode) không được để trống.");

        ValidateMasterRules(paymentType, req.TotalAmount, req.DiscountValue, bankAccountReceive, funds, req.BankLending, req.InterestRate, req.LoanPeriod);

        var bankCodeSend = TrimOrNull(req.BankCodeSend)?.ToUpperInvariant();
        var bankCodeReceive = TrimOrNull(req.BankCodeReceive)?.ToUpperInvariant() ?? "MBB";
        var transferType = DetectTransferType(bankCodeSend, bankCodeReceive);
        var now = DateTime.Now;

        var builtDetails = await BuildAndValidateDetailsAsync(
            paymentNo, dealerCode, paymentType, TrimOrNull(req.GuaranteeType)?.ToUpperInvariant(),
            funds, req.InterestRate, req.LoanPeriod, req.Details, excludePaymentNo: null, user, now);

        var totalAmount = req.TotalAmount != 0m ? req.TotalAmount : builtDetails.Sum(d => d.Amount);
        var paymentValue = Math.Round(totalAmount - req.DiscountValue, 2);

        var remark = TrimOrNull(req.Remark) ?? BuildUNCContent(dealerCode, paymentType, builtDetails.Select(d => d.CarId), builtDetails.Select(d => d.GuaranteeNo));

        var entity = new PmtPayment
        {
            PaymentNo = paymentNo,
            DealerCode = dealerCode,
            CompanyName = TrimOrNull(req.CompanyName),
            CompanyAddress = TrimOrNull(req.CompanyAddress),
            PaymentType = paymentType,
            PaymentTypeName = PmtPaymentConst.PaymentType.Labels.TryGetValue(paymentType, out var ptName) ? ptName : paymentType,
            GuaranteeType = TrimOrNull(req.GuaranteeType)?.ToUpperInvariant(),
            PaymentType_TTCORTTBL = TrimOrNull(req.PaymentType_TTCORTTBL)?.ToUpperInvariant()
                ?? (builtDetails.Any(d => !string.IsNullOrEmpty(d.GuaranteeNo)) ? "TTBL" : "TTC"),
            BankPaymentNo = TrimOrNull(req.BankPaymentNo)?.ToUpperInvariant(),
            TotalAmount = totalAmount,
            DiscountValue = req.DiscountValue,
            PaymentValue = paymentValue,
            BankCodeSend = bankCodeSend,
            BankNameSend = TrimOrNull(req.BankNameSend),
            BankAccountSend = TrimOrNull(req.BankAccountSend),
            BankCodeReceive = bankCodeReceive,
            BankNameReceive = TrimOrNull(req.BankNameReceive),
            BankAccountReceive = bankAccountReceive,
            Funds = funds,
            BankLending = funds == PmtPaymentConst.Funds.Self ? null : TrimOrNull(req.BankLending)?.ToUpperInvariant(),
            InterestRate = funds == PmtPaymentConst.Funds.Self ? null : req.InterestRate,
            LoanPeriod = funds == PmtPaymentConst.Funds.Self ? null : req.LoanPeriod,
            NumberOfDaysDeferredPayment = req.NumberOfDaysDeferredPayment,
            PaymentStatus = CarCarConst.Stage.Pending,
            PmtBakingStatus = CarVinConst.Flag.Inactive,
            TransferType = transferType,
            Remark = remark,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = builtDetails
        };

        db.PmtPayments.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 PmtPaymentController.UpdateDL (:1394) — chỉ cho phép sửa phiếu trạng thái 'P', partial-safe không wipe cột.
    /// </summary>
    public async Task<PmtPayment> UpdateDLAsync(string paymentNo, PmtPaymentUpdateReq req, string user)
    {
        var entity = await GetByPaymentNoAsync(paymentNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentNotFound",
                $"Không tìm thấy phiếu thanh toán '{paymentNo}'.", 404);

        if (!string.Equals(entity.PaymentStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidPaymentStatus",
                $"Chỉ được sửa phiếu thanh toán ở trạng thái 'P' (Chờ duyệt), hiện tại: '{entity.PaymentStatus}'.", 409);

        var nextPaymentType = req.PaymentType != null ? req.PaymentType.Trim().ToUpperInvariant() : entity.PaymentType;
        var nextTotal = req.TotalAmount ?? entity.TotalAmount;
        var nextDiscount = req.DiscountValue ?? entity.DiscountValue;
        var nextBankAccRec = req.BankAccountReceive != null ? req.BankAccountReceive.Trim() : (entity.BankAccountReceive ?? "");
        var nextFunds = req.Funds != null ? req.Funds.Trim() : entity.Funds;
        var nextBankLending = req.BankLending != null ? TrimOrNull(req.BankLending)?.ToUpperInvariant() : entity.BankLending;
        var nextRate = req.InterestRate ?? entity.InterestRate;
        var nextPeriod = req.LoanPeriod ?? entity.LoanPeriod;

        ValidateMasterRules(nextPaymentType, nextTotal, nextDiscount, nextBankAccRec, nextFunds, nextBankLending, nextRate, nextPeriod);

        var now = DateTime.Now;
        entity.PaymentType = nextPaymentType;
        entity.PaymentTypeName = PmtPaymentConst.PaymentType.Labels.TryGetValue(nextPaymentType, out var ptName) ? ptName : nextPaymentType;
        if (req.GuaranteeType != null) entity.GuaranteeType = TrimOrNull(req.GuaranteeType)?.ToUpperInvariant();
        if (req.PaymentType_TTCORTTBL != null) entity.PaymentType_TTCORTTBL = TrimOrNull(req.PaymentType_TTCORTTBL)?.ToUpperInvariant();
        if (req.BankPaymentNo != null) entity.BankPaymentNo = TrimOrNull(req.BankPaymentNo)?.ToUpperInvariant();
        if (req.CompanyName != null) entity.CompanyName = TrimOrNull(req.CompanyName);
        if (req.CompanyAddress != null) entity.CompanyAddress = TrimOrNull(req.CompanyAddress);
        if (req.BankCodeSend != null) entity.BankCodeSend = TrimOrNull(req.BankCodeSend)?.ToUpperInvariant();
        if (req.BankNameSend != null) entity.BankNameSend = TrimOrNull(req.BankNameSend);
        if (req.BankAccountSend != null) entity.BankAccountSend = TrimOrNull(req.BankAccountSend);
        if (req.BankCodeReceive != null) entity.BankCodeReceive = TrimOrNull(req.BankCodeReceive)?.ToUpperInvariant();
        if (req.BankNameReceive != null) entity.BankNameReceive = TrimOrNull(req.BankNameReceive);
        entity.BankAccountReceive = nextBankAccRec;
        entity.Funds = nextFunds;
        entity.BankLending = nextFunds == PmtPaymentConst.Funds.Self ? null : nextBankLending;
        entity.InterestRate = nextFunds == PmtPaymentConst.Funds.Self ? null : nextRate;
        entity.LoanPeriod = nextFunds == PmtPaymentConst.Funds.Self ? null : nextPeriod;
        if (req.NumberOfDaysDeferredPayment.HasValue) entity.NumberOfDaysDeferredPayment = req.NumberOfDaysDeferredPayment;
        if (req.Remark != null) entity.Remark = TrimOrNull(req.Remark);

        entity.TotalAmount = nextTotal;
        entity.DiscountValue = nextDiscount;
        entity.PaymentValue = Math.Round(nextTotal - nextDiscount, 2);
        entity.TransferType = DetectTransferType(entity.BankCodeSend, entity.BankCodeReceive);
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        if (req.Details != null)
        {
            var newDetails = await BuildAndValidateDetailsAsync(
                entity.PaymentNo, entity.DealerCode, entity.PaymentType, entity.GuaranteeType,
                entity.Funds, entity.InterestRate, entity.LoanPeriod, req.Details, excludePaymentNo: entity.PaymentNo, user, now);

            db.PmtPaymentDetails.RemoveRange(entity.Details);
            entity.Details = newDetails;
        }
        else
        {
            // Đồng bộ lãi suất/kỳ hạn xuống các chi tiết hiện có nếu Funds đổi
            foreach (var d in entity.Details)
            {
                d.InterestRate = entity.InterestRate;
                d.LoanPeriod = entity.LoanPeriod;
                d.LogLUDateTime = now;
                d.LogLUBy = user;
            }
        }

        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 PmtPaymentController.ApproveAHQ (:1985) → Biz Pmt_Payment_ApproveX (Payment.cs:32795-32950).
    /// Chuyển P → A (Đã duyệt tiền về).
    /// </summary>
    public async Task<PmtPayment> ApproveAHQAsync(string paymentNo, PmtPaymentApproveReq req, string user)
    {
        var entity = await GetByPaymentNoAsync(paymentNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentNotFound", $"Không tìm thấy phiếu thanh toán '{paymentNo}'.", 404);

        if (!string.Equals(entity.PaymentStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentStatusNotMatched",
                $"Chỉ được duyệt (ApproveA) phiếu ở trạng thái 'P', hiện tại: '{entity.PaymentStatus}'.", 409);

        var now = DateTime.Now;
        entity.PaymentStatus = CarCarConst.Stage.Approved;
        entity.ApprovedDate = now;
        entity.ApprovedBy = user;
        entity.PaymentEndDate = req.PaymentEndDate?.Date ?? DateTime.Today;
        if (!string.IsNullOrWhiteSpace(req.AccountingRecordNo))
            entity.AccountingRecordNo = req.AccountingRecordNo.Trim().ToUpperInvariant();
        if (!string.IsNullOrWhiteSpace(req.TCF_RemarkTranfer))
            entity.TCF_RemarkTranfer = req.TCF_RemarkTranfer.Trim();
        if (!string.IsNullOrWhiteSpace(req.Remark))
            entity.Remark = req.Remark.Trim();
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 PmtPaymentController.ConfirmAccountingRecordNoHQ (:2901) → Biz Pmt_Payment_ConfirmX (Payment.cs:31712-31837).
    /// Chuyển A → F, ghi nhận AccountingRecordNo + đồng bộ Car_Car (PaymentStatus, DutyCompletePercent) + Pmt_Guarantee (DateEnd, AvailableGuarantee)!
    /// </summary>
    public async Task<PmtPayment> ConfirmHQAsync(string paymentNo, PmtPaymentConfirmReq req, string user)
    {
        var entity = await GetByPaymentNoAsync(paymentNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentNotFound", $"Không tìm thấy phiếu thanh toán '{paymentNo}'.", 404);

        if (!string.Equals(entity.PaymentStatus, CarCarConst.Stage.Approved, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentStatusNotMatched",
                $"Chỉ được xác nhận chứng từ KT cho phiếu ở trạng thái 'A', hiện tại: '{entity.PaymentStatus}'.", 409);

        var accNo = (req.AccountingRecordNo ?? "").Trim().ToUpperInvariant();
        if (accNo.Length < PmtGuaranteeConst.MinLengthCode)
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Confirm_InvalidAccountingRecordNo",
                $"Số chứng từ kế toán (AccountingRecordNo) phải có tối thiểu {PmtGuaranteeConst.MinLengthCode} ký tự.");

        var now = DateTime.Now;
        entity.PaymentStatus = CarCarConst.Stage.Finished;
        entity.AccountingRecordNo = accNo;
        entity.PaymentEndDate = req.PaymentEndDate?.Date ?? entity.PaymentEndDate ?? DateTime.Today;
        entity.ConfirmDate = now;
        entity.ConfirmBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();

        // Side-effect 1 (Payment.cs:31795): cập nhật Car_Car.PaymentStatus & DutyCompletePercent
        await RecalculateCarPaymentStatusAsync(entity.Details.Select(d => d.CarId), entity.PaymentEndDate, user);

        // Side-effect 2 (Payment.cs:31805): cập nhật Pmt_Guarantee.DateEnd & AvailableGuarantee
        var grtNos = entity.Details.Where(d => !string.IsNullOrEmpty(d.GuaranteeNo)).Select(d => d.GuaranteeNo!).ToList();
        if (grtNos.Count > 0)
            await guaranteeService.RecalculateSettlementAsync(grtNos, user);

        return (await GetByPaymentNoAsync(entity.PaymentNo))!;
    }

    /// <summary>
    /// Port 1:1 PmtPaymentController.UndoConfirmHQ (:3238) → Biz Pmt_Payment_UndoConfirmX (Payment.cs:33359-33449).
    /// Hủy xác nhận F → A và tính lại Car_Car + Pmt_Guarantee!
    /// </summary>
    public async Task<PmtPayment> UndoConfirmHQAsync(string paymentNo, string user)
    {
        var entity = await GetByPaymentNoAsync(paymentNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentNotFound", $"Không tìm thấy phiếu thanh toán '{paymentNo}'.", 404);

        if (!string.Equals(entity.PaymentStatus, CarCarConst.Stage.Finished, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentStatusNotMatched",
                $"Chỉ được hủy xác nhận (UndoConfirm) phiếu ở trạng thái 'F', hiện tại: '{entity.PaymentStatus}'.", 409);

        entity.PaymentStatus = CarCarConst.Stage.Approved;
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();

        await RecalculateCarPaymentStatusAsync(entity.Details.Select(d => d.CarId), null, user);

        var grtNos = entity.Details.Where(d => !string.IsNullOrEmpty(d.GuaranteeNo)).Select(d => d.GuaranteeNo!).ToList();
        if (grtNos.Count > 0)
            await guaranteeService.RecalculateSettlementAsync(grtNos, user);

        return (await GetByPaymentNoAsync(entity.PaymentNo))!;
    }

    public async Task<PmtPayment> RejectAsync(string paymentNo, string remarkReason, string user)
    {
        if (string.IsNullOrWhiteSpace(remarkReason))
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Reject_RemarkReasonIsEmpty", "Bắt buộc nhập lý do từ chối phiếu thanh toán.");

        var entity = await GetByPaymentNoAsync(paymentNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentNotFound", $"Không tìm thấy phiếu thanh toán '{paymentNo}'.", 404);

        if (!string.Equals(entity.PaymentStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentStatusNotMatched",
                $"Chỉ được từ chối phiếu ở trạng thái 'P', hiện tại: '{entity.PaymentStatus}'.", 409);

        var now = DateTime.Now;
        entity.PaymentStatus = CarCarConst.Stage.Rejected;
        entity.RemarkReason = remarkReason.Trim();
        entity.ApprovedDate = now;
        entity.ApprovedBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtPayment> CancelHQAsync(string paymentNo, string remarkReason, string user)
    {
        if (string.IsNullOrWhiteSpace(remarkReason))
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Cancel_RemarkReasonIsEmpty", "Bắt buộc nhập lý do hủy phiếu thanh toán.");

        var entity = await GetByPaymentNoAsync(paymentNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentNotFound", $"Không tìm thấy phiếu thanh toán '{paymentNo}'.", 404);

        if (!string.Equals(entity.PaymentStatus, CarCarConst.Stage.Approved, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentPaymentStatusNotMatched",
                $"Chỉ được hủy (CancelHQ) phiếu ở trạng thái 'A', hiện tại: '{entity.PaymentStatus}'.", 409);

        var now = DateTime.Now;
        entity.PaymentStatus = CarCarConst.Stage.Cancel;
        entity.RemarkReason = remarkReason.Trim();
        entity.ConfirmDate = now;
        entity.ConfirmBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>Port 1:1 Pmt_Payment_UpdateFinacialX (Payment.cs:30850-31012).</summary>
    public async Task<int> UpdateAccountingRecordNoHQAsync(List<PmtPaymentAccountingItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_UpdateFinancial_TableBlank", "Danh sách cập nhật số chứng từ kế toán không được rỗng.");

        var updates = new List<(PmtPayment Entity, string AccNo)>();
        foreach (var item in items)
        {
            var entity = await GetByPaymentNoAsync(item.PaymentNo)
                ?? throw new CarDomainException("ErridNDMSSales.Pmt_Payment_CheckDB_PaymentNotFound", $"Không tìm thấy phiếu '{item.PaymentNo}'.", 404);

            if (!string.Equals(entity.PaymentStatus, CarCarConst.Stage.Finished, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_CheckDB_InvalidPaymentStatusNotMatch",
                    $"Chỉ được sửa số chứng từ KT cho phiếu trạng thái 'F', phiếu '{entity.PaymentNo}' đang ở '{entity.PaymentStatus}'.", 409);

            var acc = (item.AccountingRecordNo ?? "").Trim().ToUpperInvariant();
            if (acc.Length < PmtGuaranteeConst.MinLengthCode)
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Confirm_InvalidAccountingRecordNo",
                    $"Số chứng từ kế toán của '{entity.PaymentNo}' phải có tối thiểu {PmtGuaranteeConst.MinLengthCode} ký tự.");

            updates.Add((entity, acc));
        }

        var now = DateTime.Now;
        foreach (var (entity, acc) in updates)
        {
            entity.NewAccountingRecordNo = acc;
            entity.AccountingRecordNo = acc;
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return updates.Count;
    }

    /// <summary>Port 1:1 Pmt_Payment_UpdateInterestRate_LoanPeriodX (Payment.cs:31140-31345) — cập nhật cả Master lẫn Detail!</summary>
    public async Task<int> UpdateInterestRateHQAsync(List<PmtPaymentInterestRateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_UpdateInterestRate_LoanPeriod_TableBlank",
                "Danh sách cập nhật lãi suất/kỳ hạn không được rỗng.");

        var updates = new List<(PmtPayment Entity, decimal Rate, decimal Period)>();
        foreach (var item in items)
        {
            var entity = await GetByPaymentNoAsync(item.PaymentNo)
                ?? throw new CarDomainException("ErridNDMSSales.Pmt_Payment_CheckDB_PaymentNotFound", $"Không tìm thấy phiếu '{item.PaymentNo}'.", 404);

            if (item.InterestRate < 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_UpdateInterestRate_LoanPeriod_InvalidInterestRate",
                    $"Lãi suất của phiếu '{entity.PaymentNo}' không được âm.");
            if (item.LoanPeriod < 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_UpdateInterestRate_LoanPeriod_InvalidLoanPeriod",
                    $"Kỳ hạn vay của phiếu '{entity.PaymentNo}' không được âm.");

            updates.Add((entity, item.InterestRate, item.LoanPeriod));
        }

        var now = DateTime.Now;
        foreach (var (entity, rate, period) in updates)
        {
            entity.InterestRate = rate;
            entity.LoanPeriod = period;
            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
            foreach (var d in entity.Details)
            {
                d.InterestRate = rate;
                d.LoanPeriod = period;
                d.LogLUDateTime = now;
                d.LogLUBy = user;
            }
        }
        await db.SaveChangesAsync();
        return updates.Count;
    }

    /// <summary>Port 1:1 PmtPaymentController.PushBankDL (:7149) — đẩy lệnh thanh toán sang ngân hàng MBBank/Ebank.</summary>
    public async Task<PmtPayment> PushBankDLAsync(string paymentNo, string user)
    {
        var entity = await GetByPaymentNoAsync(paymentNo)
            ?? throw new CarDomainException("ErridNDMSSales.PmtPayment_PushBankDL_PaymentNoNotFound",
                $"Không tìm thấy phiếu thanh toán '{paymentNo}'.", 404);

        if (entity.PaymentStatus is not (CarCarConst.Stage.Pending or CarCarConst.Stage.Approved))
            throw new CarDomainException("ErridNDMSSales.PmtPayment_PushBankDL_PaymentStatusInvalid",
                $"Chỉ được đẩy EBank MBBank với phiếu trạng thái 'P' hoặc 'A', hiện tại: '{entity.PaymentStatus}'.", 409);

        if (string.IsNullOrWhiteSpace(entity.BankCodeSend))
            throw new CarDomainException("ErridNDMSSales.PmtPayment_PushBankDL_BankCodeSendIsNullOrEmpty",
                "Thiếu mã ngân hàng gửi (BankCodeSend) để đẩy giao dịch EBank.");

        if (string.IsNullOrWhiteSpace(entity.BankAccountSend))
            throw new CarDomainException("ErridNDMSSales.PmtPayment_PushBankDL_BankAccountSendIsNullOrEmpty",
                "Thiếu số tài khoản gửi (BankAccountSend) để đẩy giao dịch EBank.");

        var now = DateTime.Now;
        entity.PmtBakingStatus = CarVinConst.Flag.Active;
        entity.FlagDMS_TCF = CarVinConst.Flag.Active;
        entity.StatusMapTCF = "PUSHED";
        entity.TCF_MaGiaoDich = $"MB-{now:yyyyMMddHHmmss}-{entity.Id}";
        entity.TCF_RemarkTranfer ??= entity.Remark;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<byte[]> ExportExcelAsync(PmtPaymentSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 500;
        var data = await SearchAsync(filter);

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_Payment");
        var headers = new[]
        {
            "STT", "Số thanh toán", "Đại lý", "Loại TT", "Phân loại", "Số UNC",
            "Tổng tiền", "Chiết khấu", "Thực thanh toán", "Nguồn tiền",
            "NH gửi", "STK gửi", "NH nhận", "STK nhận", "NH cho vay",
            "Lãi suất %", "Kỳ hạn (tháng)", "Loại chuyển tiền", "EBank",
            "Trạng thái", "Số chứng từ KT", "Ngày tạo", "Ngày duyệt", "Ngày tiền về", "Ghi chú"
        };
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        for (int i = 0; i < data.Items.Count; i++)
        {
            var p = data.Items[i];
            int r = i + 2;
            ws.Cells[r, 1].Value = i + 1;
            ws.Cells[r, 2].Value = p.PaymentNo;
            ws.Cells[r, 3].Value = p.DealerCode;
            ws.Cells[r, 4].Value = p.PaymentType;
            ws.Cells[r, 5].Value = p.PaymentType_TTCORTTBL ?? "";
            ws.Cells[r, 6].Value = p.BankPaymentNo ?? "";
            ws.Cells[r, 7].Value = p.TotalAmount;
            ws.Cells[r, 8].Value = p.DiscountValue;
            ws.Cells[r, 9].Value = p.PaymentValue;
            ws.Cells[r, 10].Value = PmtPaymentConst.Funds.Labels.TryGetValue(p.Funds, out var fl) ? fl : p.Funds;
            ws.Cells[r, 11].Value = p.BankCodeSend ?? "";
            ws.Cells[r, 12].Value = p.BankAccountSend ?? "";
            ws.Cells[r, 13].Value = p.BankCodeReceive ?? "";
            ws.Cells[r, 14].Value = p.BankAccountReceive ?? "";
            ws.Cells[r, 15].Value = p.BankLending ?? "";
            ws.Cells[r, 16].Value = p.InterestRate;
            ws.Cells[r, 17].Value = p.LoanPeriod;
            ws.Cells[r, 18].Value = p.TransferType ?? "";
            ws.Cells[r, 19].Value = p.PmtBakingStatus;
            ws.Cells[r, 20].Value = PmtPaymentConst.StatusLabels.Get(p.PaymentStatus);
            ws.Cells[r, 21].Value = p.AccountingRecordNo ?? "";
            ws.Cells[r, 22].Value = p.CreatedDate.ToString("yyyy-MM-dd HH:mm:ss");
            ws.Cells[r, 23].Value = p.ApprovedDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
            ws.Cells[r, 24].Value = p.PaymentEndDate?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 25].Value = p.Remark ?? "";
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    // ── Helpers & Side-Effects ──

    private static void ValidateMasterRules(
        string paymentType, decimal totalAmount, decimal discountValue, string bankAccountReceive,
        string funds, string? bankLending, decimal? interestRate, decimal? loanPeriod)
    {
        if (!PmtPaymentConst.PaymentType.IsValid(paymentType))
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidPaymentType",
                $"Loại thanh toán '{paymentType}' không hợp lệ (chỉ nhận PMT, PMC, PMA).");

        var isNormal = PmtPaymentConst.PaymentType.IsNormal(paymentType);
        if (isNormal && totalAmount <= 0m)
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidTotalAmount", "Tổng số tiền thanh toán phải lớn hơn 0.");
        if (!isNormal && totalAmount >= 0m)
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidTotalAmount", "Phiếu điều chỉnh (PMA) phải có số tiền âm (< 0).");

        if (discountValue < 0m || (isNormal && discountValue > totalAmount))
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidTotalAmount",
                $"Giá trị chiết khấu ({discountValue:N0}) không hợp lệ so với tổng tiền ({totalAmount:N0}).");

        if (string.IsNullOrWhiteSpace(bankAccountReceive))
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidBankAccountReceive",
                "Số tài khoản ngân hàng nhận (BankAccountReceive) bắt buộc nhập.");

        if (!PmtPaymentConst.Funds.IsValid(funds))
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_FundsInValid",
                $"Nguồn tiền '{funds}' không hợp lệ (chỉ nhận 0, 1, 2, 3).");

        if (PmtPaymentConst.Funds.RequiresLoanInfo(funds))
        {
            if (string.IsNullOrWhiteSpace(bankLending))
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_BankLendingEmpty",
                    "Khi nguồn tiền là Vốn vay (0) hoặc Trả chậm (2), bắt buộc nhập Ngân hàng cho vay.");
            if (!interestRate.HasValue || interestRate.Value < 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidInterestRate",
                    "Khi nguồn tiền là Vốn vay (0) hoặc Trả chậm (2), bắt buộc nhập Lãi suất >= 0.");
            if (!loanPeriod.HasValue || loanPeriod.Value <= 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidLoanPeriod",
                    "Khi nguồn tiền là Vốn vay (0) hoặc Trả chậm (2), bắt buộc nhập Kỳ hạn vay > 0 tháng.");
        }
    }

    private async Task<List<PmtPaymentDetail>> BuildAndValidateDetailsAsync(
        string paymentNo, string dealerCode, string paymentType, string? masterGuaranteeType,
        string funds, decimal? interestRate, decimal? loanPeriod,
        List<PmtPaymentDetailCreateItem> items, string? excludePaymentNo, string user, DateTime now)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_TableDetailBeBlank",
                "Danh sách xe chi tiết thanh toán không được để trống.");

        var isNormal = PmtPaymentConst.PaymentType.IsNormal(paymentType);
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var result = new List<PmtPaymentDetail>();
        string? firstLegal = null;

        foreach (var item in items)
        {
            var carId = (item.CarId ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(carId))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", "Mã xe (CarId) trong chi tiết không được trống.");

            if (!seen.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_DuplicateKeyDetail",
                    $"Trùng mã xe '{carId}' trong chi tiết thanh toán.");

            if (isNormal && item.Amount <= 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidDetailAmount",
                    $"Số tiền thanh toán của xe '{carId}' phải lớn hơn 0.");
            if (!isNormal && item.Amount == 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidDetailAmount",
                    $"Số tiền điều chỉnh của xe '{carId}' không được bằng 0.");

            var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, carId))
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{carId}'.", 404);

            if (car.FlagActive != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive", $"Mã xe '{carId}' đã bị hủy.");

            if (!string.Equals(car.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDealerAccessDeny",
                    $"Mã xe '{carId}' thuộc đại lý '{car.DealerCode}', không khớp đại lý thanh toán '{dealerCode}'.");

            if (isNormal && !string.Equals(car.PaymentStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidPaymentStatus",
                    $"Mã xe '{carId}' đã hoàn tất thanh toán (PaymentStatus='{car.PaymentStatus}').");

            if (firstLegal == null) firstLegal = car.FlagisHTC;
            else if (!string.Equals(firstLegal, car.FlagisHTC, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidFlagisHTC",
                    "Các xe trong cùng một phiếu thanh toán phải cùng pháp nhân (HTC/HTV).");

            var grtNo = TrimOrNull(item.GuaranteeNo)?.ToUpperInvariant();
            PmtGuarantee? grt = null;
            if (!string.IsNullOrEmpty(masterGuaranteeType) && string.IsNullOrEmpty(grtNo))
                throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidGuaranteeNo",
                    $"Xe '{carId}' bắt buộc chọn số bảo lãnh khi phiếu thanh toán có GuaranteeType='{masterGuaranteeType}'.");

            if (!string.IsNullOrEmpty(grtNo))
            {
                grt = await db.PmtGuarantees.AsNoTracking().FirstOrDefaultAsync(g => EF.Functions.Like(g.GuaranteeNo, grtNo))
                    ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound",
                        $"Không tìm thấy thư bảo lãnh '{grtNo}'.", 404);

                if (!string.Equals(grt.GuaranteeStatus, CarCarConst.Stage.Approved, StringComparison.OrdinalIgnoreCase))
                    throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched",
                        $"Bảo lãnh '{grtNo}' chưa được duyệt (trạng thái '{grt.GuaranteeStatus}'), không thể thanh toán theo bảo lãnh.", 409);

                if (!string.IsNullOrEmpty(masterGuaranteeType) && !grt.GuaranteeType.Contains(masterGuaranteeType, StringComparison.OrdinalIgnoreCase))
                    throw new CarDomainException("ErridNDMSSales.Pmt_Payment_Save_InvalidGuaranteeType",
                        $"Loại bảo lãnh '{grt.GuaranteeType}' của '{grtNo}' không khớp '{masterGuaranteeType}'.");
            }

            // Guard myPmt_Payment_CheckTotalValue (Payment.cs:26641-26743):
            // 1) Tổng tất cả thanh toán active (P/A/F) của xe không vượt quá UnitPriceActual
            var activePaidQ = db.PmtPaymentDetails.AsNoTracking()
                .Where(pd => EF.Functions.Like(pd.CarId, car.CarId)
                    && pd.Payment != null && (pd.Payment.PaymentStatus == "P" || pd.Payment.PaymentStatus == "A" || pd.Payment.PaymentStatus == "F"));
            if (!string.IsNullOrEmpty(excludePaymentNo))
                activePaidQ = activePaidQ.Where(pd => !EF.Functions.Like(pd.PaymentNo, excludePaymentNo));

            var existingActivePaid = (await activePaidQ.Select(pd => pd.Amount).ToListAsync()).Sum();
            if (isNormal && existingActivePaid + item.Amount - car.UnitPriceActual > 0.001m)
                throw new CarDomainException("ErridNDMSSales.CmApp_Pmt_Payment_DtlPositive_AccumulateOverDeposit",
                    $"Xe '{car.CarId}': tổng thanh toán tích lũy ({existingActivePaid + item.Amount:N0}) vượt giá xe thực tế ({car.UnitPriceActual:N0}).");

            // 2) Nếu là thanh toán cọc (GuaranteeNo == null): Tổng cọc active + Tổng bảo lãnh active <= UnitPriceActual
            if (isNormal && string.IsNullOrEmpty(grtNo))
            {
                var existingDeposit = (await activePaidQ.Where(pd => pd.GuaranteeNo == null).Select(pd => pd.Amount).ToListAsync()).Sum();
                var activeGrtValue = (await db.PmtGuaranteeDetails.AsNoTracking()
                    .Where(gd => EF.Functions.Like(gd.CarId, car.CarId)
                        && (gd.GuaranteeDetailStatus == "P" || gd.GuaranteeDetailStatus == "A" || gd.GuaranteeDetailStatus == "F"))
                    .Select(gd => gd.GuaranteeValue)
                    .ToListAsync()).Sum();
                if (existingDeposit + item.Amount + activeGrtValue - car.UnitPriceActual > 0.001m)
                    throw new CarDomainException("ErridNDMSSales.CmApp_Pmt_Payment_DtlPositive_AccumulateOverDeposit",
                        $"Xe '{car.CarId}': tổng cọc ({existingDeposit + item.Amount:N0}) + bảo lãnh ({activeGrtValue:N0}) vượt giá xe ({car.UnitPriceActual:N0}).");
            }

            CarVin? vin = string.IsNullOrEmpty(car.VIN)
                ? null
                : await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);

            var accumTotal = existingActivePaid + item.Amount;
            var pctCurr = car.UnitPriceActual > 0 ? Math.Round(item.Amount / car.UnitPriceActual * 100m, 2) : 0m;
            var pctAccum = car.UnitPriceActual > 0 ? Math.Round(accumTotal / car.UnitPriceActual * 100m, 2) : 0m;

            result.Add(new PmtPaymentDetail
            {
                PaymentNo = paymentNo,
                CarId = car.CarId,
                VIN = car.VIN,
                GuaranteeType = grt?.GuaranteeType ?? TrimOrNull(item.GuaranteeType)?.ToUpperInvariant(),
                GuaranteeNo = grt?.GuaranteeNo,
                BankGuaranteeNo = grt?.BankGuaranteeNo,
                PMGBankCode = grt?.BankCode,
                DlrCtrNo = TrimOrNull(item.DlrCtrNo) ?? car.DlrCtrNo,
                SOCode = car.SOCode,
                ModelCode = car.ModelCode,
                SpecCode = car.SpecCode,
                SpecDescription = car.SpecDescription,
                ColorCode = car.ColorCode,
                VINColorCode = vin?.ColorCode,
                Amount = item.Amount,
                UnitPriceActual = car.UnitPriceActual,
                PMT_Percent_Current = pctCurr,
                PMT_Percent_Accum = pctAccum,
                PMPDAmountTotal = accumTotal,
                InterestRate = funds == PmtPaymentConst.Funds.Self ? null : interestRate,
                LoanPeriod = funds == PmtPaymentConst.Funds.Self ? null : loanPeriod,
                FlagisHTC = car.FlagisHTC,
                FlagHasDeliveryOrder = car.DeliveryStatus is CarCarConst.Stage.Pending or CarCarConst.Stage.Approved or CarCarConst.Stage.Finished
                    ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        return result;
    }

    /// <summary>
    /// Port 1:1 myPayment_UpdateCarPaymentStatus (Payment.cs:32427-32500):
    /// Chỉ xét các thanh toán trạng thái 'F' → cập nhật Car_Car.PaymentStatus ('F' nếu đủ UnitPriceActual, ngược lại 'P'),
    /// DutyCompletePercent và TotalCompletedDate!
    /// </summary>
    private async Task RecalculateCarPaymentStatusAsync(IEnumerable<string> carIds, DateTime? completedDate, string user)
    {
        var keys = carIds.Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim().ToUpperInvariant()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (keys.Count == 0) return;

        var now = DateTime.Now;
        foreach (var carId in keys)
        {
            var car = await db.CarCars.FirstOrDefaultAsync(c => EF.Functions.Like(c.CarId, carId));
            if (car == null) continue;

            var finishedSum = (await db.PmtPaymentDetails.AsNoTracking()
                .Where(pd => EF.Functions.Like(pd.CarId, car.CarId)
                    && pd.Payment != null && pd.Payment.PaymentStatus == CarCarConst.Stage.Finished)
                .Select(pd => pd.Amount)
                .ToListAsync()).Sum();

            car.DutyCompletePercent = car.UnitPriceActual > 0m
                ? Math.Clamp(Math.Round(finishedSum / car.UnitPriceActual * 100m, 2), 0m, 100m)
                : 0m;

            if (car.UnitPriceActual > 0m && Math.Abs(car.UnitPriceActual - finishedSum) < 0.01m)
            {
                car.PaymentStatus = CarCarConst.Stage.Finished;
                car.TotalCompletedDate = completedDate ?? now.Date;
                if (string.IsNullOrWhiteSpace(car.DeliveryStatus) || car.DeliveryStatus == CarCarConst.Stage.Null)
                    car.DeliveryStatus = CarCarConst.Stage.Pending;
            }
            else
            {
                car.PaymentStatus = CarCarConst.Stage.Pending;
                car.TotalCompletedDate = null;
            }
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
    }

    /// <summary>Xác định TransferType (Payment.cs:30280-30284): cùng hệ thống MB → INHOUSE, khác ngân hàng nhận → IPBS.</summary>
    private static string? DetectTransferType(string? bankCodeSend, string? bankCodeReceive)
    {
        if (string.IsNullOrWhiteSpace(bankCodeSend)) return null;
        var sendIsMb = bankCodeSend.StartsWith("MB", StringComparison.OrdinalIgnoreCase);
        var recvIsMb = !string.IsNullOrWhiteSpace(bankCodeReceive) && bankCodeReceive.StartsWith("MB", StringComparison.OrdinalIgnoreCase);
        if (sendIsMb)
            return recvIsMb ? PmtPaymentConst.TransferType.InHouse : PmtPaymentConst.TransferType.Ipbs;
        return PmtPaymentConst.TransferType.Ipbs;
    }

    private static string? TrimOrNull(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
