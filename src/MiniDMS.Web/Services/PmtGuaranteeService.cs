using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc tìm kiếm Pmt_Guarantee — port 1:1 từ PmtGuaranteeController.Search (strWhereClause_Pmt_Guarantee).
/// Bao gồm fix Run#3 cho FlagDateEnd ('1'=Đã tất toán, '2'=Chưa tất toán, rỗng/'0'=Tất cả).
/// </summary>
public class PmtGuaranteeSearchFilter
{
    public string? GuaranteeNo { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public string? DealerCode { get; set; }
    public string? BankCode { get; set; }
    public string? GuaranteeType { get; set; }
    public string? GuaranteeStatus { get; set; }
    /// <summary>'1'=Đã tất toán (DateEnd != null), '2'=Chưa tất toán (DateEnd == null), rỗng/'0'=Tất cả.</summary>
    public string? FlagDateEnd { get; set; }
    public string? FlagisHTC { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? SOCode { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? DateOpenFrom { get; set; }
    public DateTime? DateOpenTo { get; set; }
    public DateTime? DateExpiredFrom { get; set; }
    public DateTime? DateExpiredTo { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtGuaranteeDetailCreateItem
{
    public string CarId { get; set; } = "";
    public decimal GuaranteeValue { get; set; }
    public int NumberOfDaysDeferredPayment { get; set; }
    public DateTime? DateExpired { get; set; }
}

public class PmtGuaranteeCreateReq
{
    public string? GuaranteeNo { get; set; }
    public string BankGuaranteeNo { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string BankCode { get; set; } = "";
    public string? BankName { get; set; }
    public string GuaranteeType { get; set; } = PmtGuaranteeConst.GuaranteeType.BL;
    public DateTime DateOpen { get; set; } = DateTime.Today;
    public DateTime DateExpired { get; set; } = DateTime.Today.AddDays(30);
    public int Term { get; set; } = 30;
    public int TermActual { get; set; } = 30;
    public decimal TotalAmount { get; set; }
    public decimal? Fee { get; set; }
    public string? TypeFee { get; set; }
    public int NumberOfDaysDeferredPayment { get; set; }
    public string? BankCodeMonitor { get; set; }
    public string? FlagisHTC { get; set; }
    public string? AttachFile { get; set; }
    public string? Remark { get; set; }
    public List<PmtGuaranteeDetailCreateItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Pmt_Guarantee (nullable để không wipe cột khi partial PUT / MVC Edit).</summary>
public class PmtGuaranteeUpdateReq
{
    public string? BankGuaranteeNo { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string? GuaranteeType { get; set; }
    public DateTime? DateOpen { get; set; }
    public DateTime? DateExpired { get; set; }
    public DateTime? DateEnd { get; set; }
    public DateTime? DateEnd_Discount { get; set; }
    public DateTime? DateRecieveGrtRoot { get; set; }
    public int? Term { get; set; }
    public int? TermActual { get; set; }
    public int? NumberOfDaysDeferredPayment { get; set; }
    public DateTime? DiscountPmtDate { get; set; }
    public decimal? DiscountPmtValue { get; set; }
    public decimal? Fee { get; set; }
    public string? TypeFee { get; set; }
    public string? BankCodeMonitor { get; set; }
    public string? PMGBankCodeMonitor { get; set; }
    public string? FlagisHTC { get; set; }
    public string? AttachFile { get; set; }
    public string? Remark { get; set; }
}

public record PmtGuaranteeApproveReq(int Term, int TermActual, string? BankCodeMonitor);
public record PmtGuaranteeRejectReq(string RemarkReject);
public record PmtGuaranteeCancelDtlReq(string CarId, string RemarkCancel);
public record PmtGuaranteeUpdDateExpiredReq(string CarId, DateTime DateExpiredNew);
public record PmtGuaranteeUpdDateEndReq(string CarId, DateTime DateEndNew);
public record PmtGuaranteeUpdValueReq(string CarId, decimal GuaranteeValueNew);
public record PmtGuaranteeUpdDiscountReq(DateTime DiscountPmtDate, decimal DiscountPmtValue);
public record PmtGuaranteeUpdRootDateReq(DateTime DateRecieveGrtRoot, string? BankGuaranteeNo);
public record PmtGuaranteeUpdDeferredDaysReq(int NumberOfDaysDeferredPayment, decimal? Fee, string? TypeFee);
public record PmtGuaranteeAttachFileReq(string GrtFileName, string? FileUrl, string? GrtFilePath, long FileSizeInBytes, string? FileType, string? GrtFileRemark);

public interface IPmtGuaranteeService
{
    Task<string> GetSeqForGuaranteeNoAsync();
    Task<PagedResult<PmtGuarantee>> SearchAsync(PmtGuaranteeSearchFilter filter);
    Task<PmtGuarantee?> GetByIdAsync(int id);
    Task<PmtGuarantee?> GetByGuaranteeNoAsync(string guaranteeNo);
    Task<bool> CheckBankGuaranteeNoExistAsync(string bankGuaranteeNo, string? excludeGuaranteeNo = null);

    Task<PmtGuarantee> CreateDLAsync(PmtGuaranteeCreateReq req, string user);
    Task<PmtGuarantee> UpdateHQAsync(string guaranteeNo, PmtGuaranteeUpdateReq req, string user);
    Task<PmtGuarantee> ApproveHQAsync(string guaranteeNo, PmtGuaranteeApproveReq req, string user);
    Task<PmtGuarantee> RejectAsync(string guaranteeNo, string remarkReject, string user);
    Task<PmtGuarantee> RejectGrtAHQAsync(string guaranteeNo, string remarkReject, string user);
    Task<PmtGuarantee> CancelDtlHQAsync(string guaranteeNo, PmtGuaranteeCancelDtlReq req, string user);
    Task<PmtGuarantee> UpdDateExpiredHQAsync(string guaranteeNo, PmtGuaranteeUpdDateExpiredReq req, string user);
    Task<PmtGuarantee> UpdDateEndHQAsync(string guaranteeNo, PmtGuaranteeUpdDateEndReq req, string user);
    Task<PmtGuarantee> UpdGuaranteeValueHQAsync(string guaranteeNo, PmtGuaranteeUpdValueReq req, string user);
    Task<PmtGuarantee> UpdDiscountPmtValueHQAsync(string guaranteeNo, PmtGuaranteeUpdDiscountReq req, string user);
    Task<PmtGuarantee> UpdDateRecieveGrtRootHQAsync(string guaranteeNo, PmtGuaranteeUpdRootDateReq req, string user);
    Task<PmtGuarantee> UpdBankCodeMonitorHQAsync(string guaranteeNo, string bankCodeMonitor, string user);
    Task<PmtGuarantee> UpdNumberOfDaysDeferredPaymentHQAsync(string guaranteeNo, PmtGuaranteeUpdDeferredDaysReq req, string user);
    Task<PmtGuaranteeAttachFile> SaveAttachFileAsync(string guaranteeNo, PmtGuaranteeAttachFileReq req, string user);
    Task<byte[]> ExportExcelAsync(PmtGuaranteeSearchFilter filter);

    /// <summary>Đồng bộ tất toán & số dư bảo lãnh khi Pmt_Payment xác nhận F hoặc hủy xác nhận A.</summary>
    Task RecalculateSettlementAsync(IEnumerable<string> guaranteeNos, string user);
}

/// <summary>
/// Service nghiệp vụ Pmt_Guarantee — port 1:1 từ PmtGuaranteeController.cs (44 actions) & Payment.cs (Pmt_Guarantee_*).
/// </summary>
public class PmtGuaranteeService(AppDbContext db) : IPmtGuaranteeService
{
    public async Task<string> GetSeqForGuaranteeNoAsync()
    {
        var prefix = $"{DateTime.Today:yyMM}GRT";
        var pattern = $"{prefix}%";
        var existing = await db.PmtGuarantees.AsNoTracking()
            .Where(x => EF.Functions.Like(x.GuaranteeNo, pattern))
            .Select(x => x.GuaranteeNo)
            .ToListAsync();

        var maxSeq = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > maxSeq)
                maxSeq = n;
        }
        return $"{prefix}{(maxSeq + 1):D5}";
    }

    public async Task<PagedResult<PmtGuarantee>> SearchAsync(PmtGuaranteeSearchFilter f)
    {
        var q = db.PmtGuarantees.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.GuaranteeNo))
        {
            var p = $"%{f.GuaranteeNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.GuaranteeNo, p));
        }
        if (!string.IsNullOrWhiteSpace(f.BankGuaranteeNo))
        {
            var p = $"%{f.BankGuaranteeNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.BankGuaranteeNo, p));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var d = f.DealerCode.Trim();
            q = q.Where(x => EF.Functions.Like(x.DealerCode, d));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var p = $"%{f.BankCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.BankCode, p));
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeType))
        {
            var gt = f.GuaranteeType.Trim();
            q = q.Where(x => EF.Functions.Like(x.GuaranteeType, gt));
        }
        if (!string.IsNullOrWhiteSpace(f.GuaranteeStatus))
        {
            var st = f.GuaranteeStatus.Trim();
            q = q.Where(x => EF.Functions.Like(x.GuaranteeStatus, st));
        }
        // Fix nguồn Run#3 (_audit/PmtGuarantee.md): FlagDateEnd '1'=Đã tất toán (DateEnd != null), '2'=Chưa tất toán (DateEnd == null)
        if (f.FlagDateEnd == "1")
            q = q.Where(x => x.DateEnd != null);
        else if (f.FlagDateEnd == "2")
            q = q.Where(x => x.DateEnd == null);

        if (!string.IsNullOrWhiteSpace(f.FlagisHTC))
        {
            var h = f.FlagisHTC.Trim();
            q = q.Where(x => x.FlagisHTC == h);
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
        if (!string.IsNullOrWhiteSpace(f.SOCode))
        {
            var p = $"%{f.SOCode.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.SOCode != null && EF.Functions.Like(d.SOCode, p)));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.DateOpenFrom.HasValue)
            q = q.Where(x => x.DateOpen >= f.DateOpenFrom.Value.Date);
        if (f.DateOpenTo.HasValue)
            q = q.Where(x => x.DateOpen <= f.DateOpenTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.DateExpiredFrom.HasValue)
            q = q.Where(x => x.DateExpired >= f.DateExpiredFrom.Value.Date);
        if (f.DateExpiredTo.HasValue)
            q = q.Where(x => x.DateExpired <= f.DateExpiredTo.Value.Date.AddDays(1).AddTicks(-1));

        var total = await q.CountAsync();
        var pageIndex = Math.Max(0, f.PageIndex);
        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 500);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenBy(x => x.GuaranteeNo)
            .Skip(pageIndex * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

        return new PagedResult<PmtGuarantee>(items, total, pageIndex, pageSize);
    }

    public Task<PmtGuarantee?> GetByIdAsync(int id)
        => db.PmtGuarantees.Include(x => x.Details).Include(x => x.AttachFiles).FirstOrDefaultAsync(x => x.Id == id);

    public Task<PmtGuarantee?> GetByGuaranteeNoAsync(string guaranteeNo)
    {
        var key = (guaranteeNo ?? "").Trim();
        return db.PmtGuarantees.Include(x => x.Details).Include(x => x.AttachFiles)
            .FirstOrDefaultAsync(x => EF.Functions.Like(x.GuaranteeNo, key));
    }

    public async Task<bool> CheckBankGuaranteeNoExistAsync(string bankGuaranteeNo, string? excludeGuaranteeNo = null)
    {
        var key = (bankGuaranteeNo ?? "").Trim();
        if (string.IsNullOrEmpty(key)) return false;
        var q = db.PmtGuarantees.AsNoTracking().Where(x => EF.Functions.Like(x.BankGuaranteeNo, key));
        if (!string.IsNullOrWhiteSpace(excludeGuaranteeNo))
        {
            var ex = excludeGuaranteeNo.Trim();
            q = q.Where(x => !EF.Functions.Like(x.GuaranteeNo, ex));
        }
        return await q.AnyAsync();
    }

    /// <summary>
    /// Port 1:1 PmtGuaranteeController.CreateDL (:3739) → Biz Pmt_Guarantee_CreateX (Payment.cs:3489-4150).
    /// </summary>
    public async Task<PmtGuarantee> CreateDLAsync(PmtGuaranteeCreateReq req, string user)
    {
        var guaranteeNo = string.IsNullOrWhiteSpace(req.GuaranteeNo)
            ? await GetSeqForGuaranteeNoAsync()
            : req.GuaranteeNo.Trim().ToUpperInvariant();
        var bankGrtNo = (req.BankGuaranteeNo ?? "").Trim().ToUpperInvariant();
        var dealerCode = (req.DealerCode ?? "").Trim().ToUpperInvariant();
        var bankCode = (req.BankCode ?? "").Trim().ToUpperInvariant();
        var grtType = (req.GuaranteeType ?? "").Trim().ToUpperInvariant();

        // 1. Master guards (Payment.cs:3560-3685)
        if (guaranteeNo.Length < PmtGuaranteeConst.MinLengthCode)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidGuaranteeNo",
                $"Số bảo lãnh '{guaranteeNo}' phải có tối thiểu {PmtGuaranteeConst.MinLengthCode} ký tự.");

        if (await db.PmtGuarantees.AnyAsync(x => EF.Functions.Like(x.GuaranteeNo, guaranteeNo)))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeFound",
                $"Số bảo lãnh '{guaranteeNo}' đã tồn tại trong hệ thống.", 409);

        if (string.IsNullOrEmpty(bankGrtNo))
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidBankGuaranteeNo",
                "Số bảo lãnh ngân hàng (BankGuaranteeNo) không được để trống.");

        if (await CheckBankGuaranteeNoExistAsync(bankGrtNo))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentBankGuaranteeNoFound",
                $"Số bảo lãnh ngân hàng '{bankGrtNo}' đã tồn tại.", 409);

        if (string.IsNullOrEmpty(dealerCode))
            throw new CarDomainException("ErridNDMSSales.PmtGuarantee_CreateDL_DealerCodeIsEmpty", "Mã đại lý (DealerCode) không được để trống.");

        if (string.IsNullOrEmpty(bankCode))
            throw new CarDomainException("ErridNDMSSales.PmtGuarantee_CreateDL_BankCodeIsEmpty", "Mã ngân hàng (BankCode) không được để trống.");

        if (req.TotalAmount <= 0m)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidTotalAmount", "Tổng giá trị bảo lãnh phải lớn hơn 0.");

        if (req.TermActual <= 0 || req.Term <= 0 || req.DateExpired.Date <= req.DateOpen.Date)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidGuaranteeDays",
                "Số ngày bảo lãnh phải lớn hơn 0 (kỳ hạn > 0 và ngày hết hạn phải sau ngày mở bảo lãnh).");

        // Đại lý phải có hợp đồng đại lý hợp lệ trong hệ thống
        if (!await db.CtDealerContracts.AsNoTracking().AnyAsync(c => c.DealerCode == dealerCode))
            throw new CarDomainException("ErridNDMSSales.PmtGuarantee_CreateDL_DealerContractNotFound",
                $"Đại lý '{dealerCode}' chưa có hợp đồng đại lý hợp lệ, không thể lập thư bảo lãnh.");

        if (req.Term < PmtGuaranteeConst.WarningPeriod)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidTerm",
                $"Kỳ hạn chiết khấu (Term) phải >= {PmtGuaranteeConst.WarningPeriod} ngày.");

        if (req.TermActual < PmtGuaranteeConst.WarningPeriod)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidTermActual",
                $"Kỳ hạn thực tế (TermActual) phải >= {PmtGuaranteeConst.WarningPeriod} ngày.");

        if (req.DateExpired.Date < req.DateOpen.Date.AddDays(req.TermActual))
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidDateExpired",
                $"Ngày hết hạn ({req.DateExpired:yyyy-MM-dd}) phải >= Ngày mở + Kỳ hạn thực tế ({req.DateOpen.AddDays(req.TermActual):yyyy-MM-dd}).");

        if (!PmtGuaranteeConst.GuaranteeType.IsValid(grtType))
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidGuaranteeType",
                $"Loại bảo lãnh '{grtType}' không hợp lệ (chỉ nhận BL, LCTC, LCUP, EPLC).");

        ValidateFee(req.Fee, req.TypeFee, isCreate: true);

        // 2. Detail guards (Payment.cs:3738-4100)
        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_TableDetailBeBlank",
                "Danh sách xe chi tiết bảo lãnh không được để trống.");

        var now = DateTime.Now;
        var seenCars = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var builtDetails = new List<PmtGuaranteeDetail>();
        decimal sumValue = 0m;
        string? firstLegal = null;

        foreach (var item in req.Details)
        {
            var carId = (item.CarId ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(carId))
                throw new CarDomainException("ErridNDMSSales.PmtGuarantee_CreateDL_Detail_CarIdIsEmpty", "Mã xe (CarId) trong chi tiết không được trống.");

            if (!seenCars.Add(carId))
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_DuplicateKeyDetail",
                    $"Trùng mã xe '{carId}' trong chi tiết bảo lãnh.");

            var car = await db.CarCars.FirstOrDefaultAsync(x => EF.Functions.Like(x.CarId, carId))
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarCarIdNotFound", $"Không tìm thấy mã xe '{carId}'.", 404);

            if (car.FlagActive != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidFlagActive", $"Mã xe '{carId}' đã bị hủy.");

            if (!string.Equals(car.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarDealerAccessDeny",
                    $"Mã xe '{carId}' thuộc đại lý '{car.DealerCode}', không khớp đại lý bảo lãnh '{dealerCode}'.");

            if (!string.Equals(car.PaymentStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_CarInvalidPaymentStatus",
                    $"Mã xe '{carId}' đã hoàn tất thanh toán (PaymentStatus='{car.PaymentStatus}').");

            if (firstLegal == null) firstLegal = car.FlagisHTC;
            else if (!string.Equals(firstLegal, car.FlagisHTC, StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_LegalInvalid",
                    "Các xe trong cùng một thư bảo lãnh phải thuộc cùng một pháp nhân (HTC/HTV).");

            if (item.GuaranteeValue <= 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidGuaranteeValue",
                    $"Giá trị bảo lãnh của xe '{carId}' phải lớn hơn 0.");

            if (item.GuaranteeValue > car.UnitPriceActual)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_OverUnitPriceActual",
                    $"Giá trị bảo lãnh ({item.GuaranteeValue:N0}) của xe '{carId}' vượt quá giá bán thực tế ({car.UnitPriceActual:N0}).");

            var deferredDays = item.NumberOfDaysDeferredPayment != 0 ? item.NumberOfDaysDeferredPayment : req.NumberOfDaysDeferredPayment;
            if (deferredDays < 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidNumberOfDaysDeferredPayment",
                    $"Số ngày trả chậm của xe '{carId}' không được âm.");

            // Guard Payment.cs:4033: 1 CarId không được thuộc 2 bảo lãnh active ('P','A','A1','A2','F')
            var activeStatuses = new[] { "P", "A", "A1", "A2", "F" };
            var dupGrt = await db.PmtGuaranteeDetails.AsNoTracking()
                .AnyAsync(d => EF.Functions.Like(d.CarId, carId) && activeStatuses.Contains(d.GuaranteeDetailStatus));
            if (dupGrt)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_CarIdBelongToAnotherGuarantee",
                    $"Mã xe '{carId}' đã thuộc một thư bảo lãnh đang hoạt động khác.", 409);

            // Guard Payment.cs:4057: Tổng thanh toán cọc active (P/A/F) + GuaranteeValue <= UnitPriceActual
            var paidDepositActive = (await db.PmtPaymentDetails.AsNoTracking()
                .Where(pd => EF.Functions.Like(pd.CarId, carId) && pd.GuaranteeNo == null
                    && pd.Payment != null && (pd.Payment.PaymentStatus == "P" || pd.Payment.PaymentStatus == "A" || pd.Payment.PaymentStatus == "F"))
                .Select(pd => pd.Amount)
                .ToListAsync()).Sum();
            if (paidDepositActive + item.GuaranteeValue - car.UnitPriceActual > 0.001m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_OverDuty",
                    $"Xe '{carId}': tổng cọc ({paidDepositActive:N0}) + bảo lãnh ({item.GuaranteeValue:N0}) vượt giá xe ({car.UnitPriceActual:N0}).");

            sumValue = Math.Round(sumValue + item.GuaranteeValue, 2);

            // Chính sách chiết khấu mặc định (Payment.cs:3930-3937): SOCode kết thúc KCK hoặc CKTT → '0', ngược lại '1'
            var so = (car.SOCode ?? "").Trim();
            var flagDtlDiscount = (so.EndsWith("KCK", StringComparison.OrdinalIgnoreCase) || so.EndsWith("CKTT", StringComparison.OrdinalIgnoreCase))
                ? CarVinConst.Flag.Inactive
                : CarVinConst.Flag.Active;

            CarVin? vin = string.IsNullOrEmpty(car.VIN)
                ? null
                : await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);

            var dtlExp = (item.DateExpired ?? req.DateExpired).Date;
            builtDetails.Add(new PmtGuaranteeDetail
            {
                GuaranteeNo = guaranteeNo,
                CarId = car.CarId,
                VIN = car.VIN,
                ModelCode = car.ModelCode,
                SpecCode = car.SpecCode,
                SpecDescription = car.SpecDescription,
                ColorCode = car.ColorCode,
                VINColorCode = vin?.ColorCode,
                SOCode = car.SOCode,
                DlrCtrNo = car.DlrCtrNo,
                FlagDealerContractDMS40 = car.FlagDealerContractDMS40,
                UnitPriceActual = car.UnitPriceActual,
                GuaranteeValue = item.GuaranteeValue,
                GuaranteeValueOrg = item.GuaranteeValue,
                GuaranteePercent = car.UnitPriceActual > 0 ? Math.Round(item.GuaranteeValue / car.UnitPriceActual * 100m, 2) : 0m,
                PMPDAmount_SumForGuarantee = 0m,
                PMPDGuaranteeRemain = item.GuaranteeValue,
                DateExpired = dtlExp,
                DateWarning = dtlExp.AddDays(-PmtGuaranteeConst.WarningPeriod),
                FlagDtlDiscount = flagDtlDiscount,
                FlagisHTC = car.FlagisHTC,
                GuaranteeDetailStatus = CarCarConst.Stage.Pending,
                NumberOfDaysDeferredPayment = deferredDays,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        // Guard Payment.cs:3943: TotalAmount phải khớp tổng chi tiết
        if (Math.Abs(req.TotalAmount - sumValue) > 0.01m)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_CheckSumAmountFailed",
                $"Tổng giá trị bảo lãnh ({req.TotalAmount:N0}) không khớp tổng chi tiết xe ({sumValue:N0}).");

        await EnsureWithinBankCreditLimitAsync(dealerCode, bankCode, sumValue, guaranteeNo);

        var entity = new PmtGuarantee
        {
            GuaranteeNo = guaranteeNo,
            BankGuaranteeNo = bankGrtNo,
            DealerCode = dealerCode,
            BankCode = bankCode,
            BankName = TrimOrNull(req.BankName),
            GuaranteeType = grtType,
            BankCodeMonitor = TrimOrNull(req.BankCodeMonitor),
            FlagisHTC = string.IsNullOrWhiteSpace(req.FlagisHTC) ? (firstLegal ?? CarVinConst.FlagIsHtc.HTC) : req.FlagisHTC.Trim(),
            DateOpen = req.DateOpen.Date,
            DateExpired = req.DateExpired.Date,
            Term = req.Term,
            TermActual = req.TermActual,
            TermWarning = req.TermActual - PmtGuaranteeConst.WarningPeriod,
            NumberOfDaysDeferredPayment = req.NumberOfDaysDeferredPayment,
            TotalAmount = sumValue,
            AllocatedAmount = 0m,
            AvailableGuarantee = sumValue,
            Fee = req.Fee,
            TypeFee = TrimOrNull(req.TypeFee)?.ToUpperInvariant(),
            GuaranteeStatus = CarCarConst.Stage.Pending,
            AttachFile = TrimOrNull(req.AttachFile),
            Remark = TrimOrNull(req.Remark),
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = builtDetails
        };

        db.PmtGuarantees.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>Cập nhật thông tin bảo lãnh (HQ) — partial-safe, không wipe cột bỏ sót.</summary>
    public async Task<PmtGuarantee> UpdateHQAsync(string guaranteeNo, PmtGuaranteeUpdateReq req, string user)
    {
        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound",
                $"Không tìm thấy thư bảo lãnh '{guaranteeNo}'.", 404);

        if (entity.GuaranteeStatus is CarCarConst.Stage.Rejected or CarCarConst.Stage.Cancel)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched",
                $"Bảo lãnh '{entity.GuaranteeNo}' đang ở trạng thái '{entity.GuaranteeStatus}', không thể cập nhật.", 409);

        if (req.BankGuaranteeNo != null)
        {
            var bgn = req.BankGuaranteeNo.Trim().ToUpperInvariant();
            if (string.IsNullOrEmpty(bgn))
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidBankGuaranteeNo", "Số BL ngân hàng không được rỗng.");
            if (await CheckBankGuaranteeNoExistAsync(bgn, entity.GuaranteeNo))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentBankGuaranteeNoFound", $"Số BL ngân hàng '{bgn}' đã tồn tại.", 409);
            entity.BankGuaranteeNo = bgn;
        }
        if (req.BankCode != null) entity.BankCode = req.BankCode.Trim().ToUpperInvariant();
        if (req.BankName != null) entity.BankName = TrimOrNull(req.BankName);
        if (req.GuaranteeType != null)
        {
            var gt = req.GuaranteeType.Trim().ToUpperInvariant();
            if (!PmtGuaranteeConst.GuaranteeType.IsValid(gt))
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidGuaranteeType", $"Loại bảo lãnh '{gt}' không hợp lệ.");
            entity.GuaranteeType = gt;
        }

        var nextOpen = req.DateOpen?.Date ?? entity.DateOpen;
        var nextExp = req.DateExpired?.Date ?? entity.DateExpired;
        if (nextExp < nextOpen)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidDateExpired",
                $"Ngày hết hạn ({nextExp:yyyy-MM-dd}) không được nhỏ hơn ngày mở ({nextOpen:yyyy-MM-dd}).");
        entity.DateOpen = nextOpen;
        entity.DateExpired = nextExp;

        if (req.DateEnd.HasValue) entity.DateEnd = req.DateEnd.Value.Date;
        if (req.DateEnd_Discount.HasValue) entity.DateEnd_Discount = req.DateEnd_Discount.Value.Date;
        if (req.DateRecieveGrtRoot.HasValue) entity.DateRecieveGrtRoot = req.DateRecieveGrtRoot.Value.Date;

        if (req.Term.HasValue)
        {
            if (req.Term.Value < PmtGuaranteeConst.WarningPeriod)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidTerm", $"Term phải >= {PmtGuaranteeConst.WarningPeriod}.");
            entity.Term = req.Term.Value;
        }
        if (req.TermActual.HasValue)
        {
            if (req.TermActual.Value < PmtGuaranteeConst.WarningPeriod)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidTermActual", $"TermActual phải >= {PmtGuaranteeConst.WarningPeriod}.");
            entity.TermActual = req.TermActual.Value;
            entity.TermWarning = entity.TermActual - PmtGuaranteeConst.WarningPeriod;
        }
        if (req.NumberOfDaysDeferredPayment.HasValue)
        {
            if (req.NumberOfDaysDeferredPayment.Value < 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_UpdateNumberOfDaysDeferredPayment_InvalidNumberOfDaysDeferredPayment", "Số ngày trả chậm không được âm.");
            entity.NumberOfDaysDeferredPayment = req.NumberOfDaysDeferredPayment.Value;
        }
        if (req.DiscountPmtDate.HasValue) entity.DiscountPmtDate = req.DiscountPmtDate.Value.Date;
        if (req.DiscountPmtValue.HasValue)
        {
            if (req.DiscountPmtValue.Value < 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Update_InvalidDiscountPmtValue", "Giá trị chiết khấu không được âm.");
            entity.DiscountPmtValue = req.DiscountPmtValue.Value;
        }
        if (req.Fee.HasValue || req.TypeFee != null)
        {
            var nextFee = req.Fee ?? entity.Fee;
            var nextType = req.TypeFee != null ? TrimOrNull(req.TypeFee)?.ToUpperInvariant() : entity.TypeFee;
            ValidateFee(nextFee, nextType, isCreate: false);
            entity.Fee = nextFee;
            entity.TypeFee = nextType;
        }
        if (req.BankCodeMonitor != null) entity.BankCodeMonitor = TrimOrNull(req.BankCodeMonitor);
        if (req.PMGBankCodeMonitor != null) entity.PMGBankCodeMonitor = TrimOrNull(req.PMGBankCodeMonitor);
        if (req.FlagisHTC != null) entity.FlagisHTC = req.FlagisHTC.Trim();
        if (req.AttachFile != null) entity.AttachFile = TrimOrNull(req.AttachFile);
        if (req.Remark != null) entity.Remark = TrimOrNull(req.Remark);

        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 PmtGuaranteeController.ApproveHQ (:6720) → Biz Pmt_Guarantee_ApproveX (Payment.cs:4992-5248).
    /// Chuyển P → A, cập nhật DateStart cho chi tiết và đồng bộ GrtEndDate/DateStart/DateEnd lên Car_Car!
    /// </summary>
    public async Task<PmtGuarantee> ApproveHQAsync(string guaranteeNo, PmtGuaranteeApproveReq req, string user)
    {
        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound",
                $"Không tìm thấy thư bảo lãnh '{guaranteeNo}'.", 404);

        if (!string.Equals(entity.GuaranteeStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched",
                $"Chỉ được duyệt bảo lãnh ở trạng thái 'P', hiện tại: '{entity.GuaranteeStatus}'.", 409);

        if (req.Term < PmtGuaranteeConst.WarningPeriod)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Approve_InvalidTerm",
                $"Kỳ hạn (Term) phải >= {PmtGuaranteeConst.WarningPeriod} ngày.");

        if (req.TermActual < PmtGuaranteeConst.WarningPeriod)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Approve_InvalidTermActual",
                $"Kỳ hạn thực tế (TermActual) phải >= {PmtGuaranteeConst.WarningPeriod} ngày.");

        var monitor = TrimOrNull(req.BankCodeMonitor) ?? entity.BankCodeMonitor;
        var isInternalBank = string.Equals(entity.BankCode, "TCGBANK", StringComparison.OrdinalIgnoreCase)
            || string.Equals(entity.BankCode, "DEALER", StringComparison.OrdinalIgnoreCase);
        if (!isInternalBank && string.IsNullOrWhiteSpace(monitor))
            throw new CarDomainException("ErridNDMSSales.PmtGuarantee_ApproveHQ_BankCodeMonitorRequiredForNonTCGDealer",
                $"Phải chọn Ngân hàng giám sát (BankCodeMonitor) khi BankCode='{entity.BankCode}' khác TCGBANK/DEALER.");

        await EnsureWithinBankCreditLimitAsync(entity.DealerCode, entity.BankCode, entity.TotalAmount, entity.GuaranteeNo);

        var now = DateTime.Now;
        var today = DateTime.Today;

        entity.GuaranteeStatus = CarCarConst.Stage.Approved;
        entity.ApprovedDate = now;
        entity.ApprovedBy = user;
        entity.Term = req.Term;
        entity.TermActual = req.TermActual;
        entity.TermWarning = req.TermActual - PmtGuaranteeConst.WarningPeriod;
        entity.BankCodeMonitor = monitor;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        var carIds = entity.Details.Select(d => d.CarId).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var cars = await db.CarCars.Where(c => carIds.Contains(c.CarId)).ToListAsync();
        var carMap = cars.ToDictionary(c => c.CarId, StringComparer.OrdinalIgnoreCase);

        foreach (var d in entity.Details)
        {
            d.GuaranteeDetailStatus = CarCarConst.Stage.Approved;
            d.DateStart ??= today;
            d.DateStartUpdateDTime = now;
            d.LogLUDateTime = now;
            d.LogLUBy = user;

            // Side-effect liên kết Car_Car (Wave 1)
            if (carMap.TryGetValue(d.CarId, out var car))
            {
                car.GrtEndDate = d.DateExpired;
                car.TermActual = req.TermActual;
                car.DateStart = d.DateStart;
                car.DateEnd = d.DateExpired;
                car.LogLUDateTime = now;
                car.LogLUBy = user;
            }
        }

        // Gộp 2 lần ghi DB (duyệt + tính lại quyết toán) vào 1 transaction để tránh dữ liệu nửa vời
        var ownTx = db.Database.CurrentTransaction == null;
        var tx = ownTx ? await db.Database.BeginTransactionAsync() : null;
        try
        {
            await db.SaveChangesAsync();
            await RecalculateSettlementAsync([entity.GuaranteeNo], user);
            if (tx != null) await tx.CommitAsync();
        }
        catch
        {
            if (tx != null) await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
        finally
        {
            if (tx != null) await tx.DisposeAsync();
        }
        return (await GetByGuaranteeNoAsync(entity.GuaranteeNo))!;
    }

    /// <summary>Từ chối bảo lãnh đang chờ duyệt (P → R).</summary>
    public async Task<PmtGuarantee> RejectAsync(string guaranteeNo, string remarkReject, string user)
    {
        if (string.IsNullOrWhiteSpace(remarkReject))
            throw new CarDomainException("ErridNDMSSales.PmtGuarantee_RejectHQ_RemarkRejectNullOrEmpty", "Bắt buộc nhập lý do từ chối bảo lãnh.");

        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound",
                $"Không tìm thấy thư bảo lãnh '{guaranteeNo}'.", 404);

        if (!string.Equals(entity.GuaranteeStatus, CarCarConst.Stage.Pending, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched",
                $"Chỉ được từ chối bảo lãnh ở trạng thái 'P', hiện tại: '{entity.GuaranteeStatus}'.", 409);

        var now = DateTime.Now;
        entity.GuaranteeStatus = CarCarConst.Stage.Rejected;
        entity.RemarkReject = remarkReject.Trim();
        entity.ApprovedDate = now;
        entity.ApprovedBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.GuaranteeDetailStatus = CarCarConst.Stage.Rejected;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 PmtGuaranteeController.RejectGrtAHQ (:8831) → Biz Pmt_Guarantee_Reject_ARX (Payment.cs:6292-6480).
    /// Từ chối bảo lãnh đã duyệt (A → R): CHẶN nếu đã có thanh toán active (P/A/F) tích lũy khác 0!
    /// </summary>
    public async Task<PmtGuarantee> RejectGrtAHQAsync(string guaranteeNo, string remarkReject, string user)
    {
        if (string.IsNullOrWhiteSpace(remarkReject))
            throw new CarDomainException("ErridNDMSSales.PmtGuarantee_RejectGrtAHQ_RemarkRejectNullOrEmpty", "Bắt buộc nhập lý do từ chối bảo lãnh đã duyệt.");

        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound",
                $"Không tìm thấy thư bảo lãnh '{guaranteeNo}'.", 404);

        if (!string.Equals(entity.GuaranteeStatus, CarCarConst.Stage.Approved, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched",
                $"Chỉ được từ chối RejectGrtA khi bảo lãnh ở trạng thái 'A', hiện tại: '{entity.GuaranteeStatus}'.", 409);

        // Guard Payment.cs:6420: không cho hủy/từ chối nếu tích lũy thanh toán (P/A/F) != 0
        var accumPaid = (await db.PmtPaymentDetails.AsNoTracking()
            .Where(pd => pd.GuaranteeNo != null && EF.Functions.Like(pd.GuaranteeNo, entity.GuaranteeNo)
                && pd.Payment != null && (pd.Payment.PaymentStatus == "P" || pd.Payment.PaymentStatus == "A" || pd.Payment.PaymentStatus == "F"))
            .Select(pd => pd.Amount)
            .ToListAsync()).Sum();

        if (accumPaid != 0m)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Reject_AR_AccumulatePaymentNotZero",
                $"Không thể từ chối bảo lãnh '{entity.GuaranteeNo}' vì đã có thanh toán liên quan ({accumPaid:N0} ₫).", 409);

        var now = DateTime.Now;
        entity.GuaranteeStatus = CarCarConst.Stage.Rejected;
        entity.RemarkReject = remarkReject.Trim();
        entity.ApprovedDate = now;
        entity.ApprovedBy = user;
        entity.AvailableGuarantee = 0m;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        var rejCarIds = entity.Details.Select(d => d.CarId).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        var rejCars = await db.CarCars.Where(c => rejCarIds.Contains(c.CarId)).ToListAsync();
        foreach (var d in entity.Details)
        {
            d.GuaranteeDetailStatus = CarCarConst.Stage.Rejected;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        // Trả lại ngay thông tin bảo lãnh đã ghi lên Car_Car lúc duyệt (chỉ xe còn trỏ đúng bảo lãnh này)
        foreach (var car in rejCars)
        {
            var dtl = entity.Details.FirstOrDefault(x => string.Equals(x.CarId, car.CarId, StringComparison.OrdinalIgnoreCase));
            if (dtl == null || car.DateEnd != dtl.DateExpired) continue;
            car.TermActual = null;
            car.DateStart = null;
            car.DateEnd = null;
            car.GrtEndDate = car.DepositDutyEndDate;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return entity;
    }

    /// <summary>
    /// Port 1:1 PmtGuaranteeController.CancelDtlHQ (:7701) → Biz Pmt_GuaranteeDetail_CancelX (Payment.cs:17321-17500).
    /// </summary>
    public async Task<PmtGuarantee> CancelDtlHQAsync(string guaranteeNo, PmtGuaranteeCancelDtlReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.RemarkCancel))
            throw new CarDomainException("ErridNDMSSales.Pmt_GuaranteeDetail_Cancel_RemarkCancelIsNotNull", "Bắt buộc nhập lý do hủy chi tiết bảo lãnh.");

        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound",
                $"Không tìm thấy thư bảo lãnh '{guaranteeNo}'.", 404);

        var carId = (req.CarId ?? "").Trim();
        var dtl = entity.Details.FirstOrDefault(d => string.Equals(d.CarId, carId, StringComparison.OrdinalIgnoreCase))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailNotFound",
                $"Không tìm thấy chi tiết xe '{carId}' trong bảo lãnh '{entity.GuaranteeNo}'.", 404);

        if (!string.Equals(dtl.GuaranteeDetailStatus, CarCarConst.Stage.Approved, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailStatusNotMatched",
                $"Chỉ được hủy chi tiết bảo lãnh ở trạng thái 'A', hiện tại: '{dtl.GuaranteeDetailStatus}'.", 409);

        // Guard Payment.cs:17465: tích lũy thanh toán liên quan của xe trong BL phải == 0
        var accumPaid = (await db.PmtPaymentDetails.AsNoTracking()
            .Where(pd => pd.GuaranteeNo != null && EF.Functions.Like(pd.GuaranteeNo, entity.GuaranteeNo)
                && EF.Functions.Like(pd.CarId, dtl.CarId)
                && pd.Payment != null && (pd.Payment.PaymentStatus == "P" || pd.Payment.PaymentStatus == "A" || pd.Payment.PaymentStatus == "F"))
            .Select(pd => pd.Amount)
            .ToListAsync()).Sum();

        if (accumPaid != 0m)
            throw new CarDomainException("ErridNDMSSales.Pmt_GuaranteeDetail_Cancel_AccumulatePaymentNotZero",
                $"Không thể hủy chi tiết xe '{dtl.CarId}' vì đã có thanh toán liên quan ({accumPaid:N0} ₫).", 409);

        var now = DateTime.Now;
        dtl.GuaranteeDetailStatus = CarCarConst.Stage.Cancel;
        dtl.RemarkCancel = req.RemarkCancel.Trim();
        dtl.CancelDTime = now;
        dtl.CancelBy = user;
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        // Cập nhật lại tổng giá trị active và hủy master nếu không còn chi tiết nào active
        var activeDtls = entity.Details.Where(d => d.GuaranteeDetailStatus is CarCarConst.Stage.Approved or CarCarConst.Stage.Finished or CarCarConst.Stage.Pending).ToList();
        entity.TotalAmount = activeDtls.Sum(d => d.GuaranteeValue);
        entity.AvailableGuarantee = Math.Max(0m, entity.TotalAmount - entity.AllocatedAmount);
        if (activeDtls.Count == 0)
            entity.GuaranteeStatus = CarCarConst.Stage.Cancel;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        await RecalculateSettlementAsync([entity.GuaranteeNo], user);
        return (await GetByGuaranteeNoAsync(entity.GuaranteeNo))!;
    }

    public async Task<PmtGuarantee> UpdDateExpiredHQAsync(string guaranteeNo, PmtGuaranteeUpdDateExpiredReq req, string user)
    {
        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", $"Không tìm thấy bảo lãnh '{guaranteeNo}'.", 404);

        if (entity.GuaranteeStatus != CarCarConst.Stage.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched",
                $"Bảo lãnh '{guaranteeNo}' đang ở trạng thái '{entity.GuaranteeStatus}', phải ở trạng thái 'A'.", 409);

        var dtl = entity.Details.FirstOrDefault(d => string.Equals(d.CarId, (req.CarId ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailNotFound", $"Không tìm thấy xe '{req.CarId}' trong bảo lãnh.", 404);

        if (dtl.GuaranteeDetailStatus != CarCarConst.Stage.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailStatusNotMatched",
                $"Chi tiết xe '{dtl.CarId}' đang ở trạng thái '{dtl.GuaranteeDetailStatus}', phải ở trạng thái 'A'.", 409);

        if (dtl.DateEnd.HasValue)
            throw new CarDomainException("ErridNDMSSales.Pmt_GuaranteeDetail_UpdateDateExpired_DateEndNotEmpty",
                $"Xe '{dtl.CarId}' đã tất toán ({dtl.DateEnd:yyyy-MM-dd}), không thể gia hạn ngày hết hạn.");

        if (req.DateExpiredNew.Date < entity.DateOpen.Date
            || (dtl.DateStart.HasValue && dtl.DateStart.Value.Date >= req.DateExpiredNew.Date))
            throw new CarDomainException("ErridNDMSSales.Pmt_GuaranteeDetail_UpdateDateExpired_InvalidDateExpired",
                $"Ngày hết hạn mới ({req.DateExpiredNew:yyyy-MM-dd}) phải lớn hơn ngày bắt đầu hiệu lực và >= ngày mở ({entity.DateOpen:yyyy-MM-dd}).");

        var now = DateTime.Now;
        dtl.DateExpired = req.DateExpiredNew.Date;
        dtl.DateWarning = dtl.DateExpired.AddDays(-PmtGuaranteeConst.WarningPeriod);
        dtl.FlagGrtExt = CarVinConst.Flag.Active;
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        if (dtl.DateExpired > entity.DateExpired)
            entity.DateExpired = dtl.DateExpired;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        // Side-effect Car_Car
        var car = await db.CarCars.FirstOrDefaultAsync(c => EF.Functions.Like(c.CarId, dtl.CarId));
        if (car != null)
        {
            car.GrtEndDate = dtl.DateExpired;
            car.DateEnd = dtl.DateExpired;
            car.LogLUDateTime = now;
            car.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtGuarantee> UpdDateEndHQAsync(string guaranteeNo, PmtGuaranteeUpdDateEndReq req, string user)
    {
        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", $"Không tìm thấy bảo lãnh '{guaranteeNo}'.", 404);

        if (entity.GuaranteeStatus != CarCarConst.Stage.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched",
                $"Bảo lãnh '{guaranteeNo}' đang ở trạng thái '{entity.GuaranteeStatus}', phải ở trạng thái 'A'.", 409);

        var dtl = entity.Details.FirstOrDefault(d => string.Equals(d.CarId, (req.CarId ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailNotFound", $"Không tìm thấy xe '{req.CarId}' trong bảo lãnh.", 404);

        if (dtl.GuaranteeDetailStatus != CarCarConst.Stage.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailStatusNotMatched",
                $"Chi tiết xe '{dtl.CarId}' đang ở trạng thái '{dtl.GuaranteeDetailStatus}', phải ở trạng thái 'A'.", 409);

        if (!dtl.DateStart.HasValue)
            throw new CarDomainException("ErridNDMSSales.Pmt_GuaranteeDetail_UpdateDateEnd_CheckDBDateStart_Null",
                $"Xe '{dtl.CarId}' chưa có ngày hiệu lực (DateStart), cần duyệt bảo lãnh trước.");

        if (req.DateEndNew.Date <= dtl.DateStart.Value.Date)
            throw new CarDomainException("ErridNDMSSales.Pmt_GuaranteeDetail_UpdateDateEnd_InvalidDateEnd",
                $"Ngày tất toán ({req.DateEndNew:yyyy-MM-dd}) phải lớn hơn ngày hiệu lực ({dtl.DateStart:yyyy-MM-dd}).");

        var now = DateTime.Now;
        dtl.DateEnd = req.DateEndNew.Date;
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        var activeDtls = entity.Details.Where(d => d.GuaranteeDetailStatus is CarCarConst.Stage.Approved or CarCarConst.Stage.Finished).ToList();
        if (activeDtls.Count > 0 && activeDtls.All(d => d.DateEnd.HasValue))
            entity.DateEnd = activeDtls.Max(d => d.DateEnd!.Value);
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtGuarantee> UpdGuaranteeValueHQAsync(string guaranteeNo, PmtGuaranteeUpdValueReq req, string user)
    {
        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", $"Không tìm thấy bảo lãnh '{guaranteeNo}'.", 404);

        if (entity.GuaranteeStatus != CarCarConst.Stage.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeStatusNotMatched",
                $"Bảo lãnh '{guaranteeNo}' đang ở trạng thái '{entity.GuaranteeStatus}', phải ở trạng thái 'A'.", 409);

        var dtl = entity.Details.FirstOrDefault(d => string.Equals(d.CarId, (req.CarId ?? "").Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailNotFound", $"Không tìm thấy xe '{req.CarId}' trong bảo lãnh.", 404);

        if (dtl.GuaranteeDetailStatus != CarCarConst.Stage.Approved)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailStatusNotMatched",
                $"Chi tiết xe '{dtl.CarId}' đang ở trạng thái '{dtl.GuaranteeDetailStatus}', phải ở trạng thái 'A'.", 409);

        if (req.GuaranteeValueNew <= 0m || (dtl.UnitPriceActual > 0 && req.GuaranteeValueNew > dtl.UnitPriceActual))
            throw new CarDomainException("ErridNDMSSales.Pmt_GuaranteeDetail_UpdateMulti_GuaranteeValue_InvalidGrtValNew",
                $"Giá trị bảo lãnh mới ({req.GuaranteeValueNew:N0}) phải > 0 và <= giá xe ({dtl.UnitPriceActual:N0}).");

        var now = DateTime.Now;
        dtl.GuaranteeValue = req.GuaranteeValueNew;
        dtl.GuaranteePercent = dtl.UnitPriceActual > 0 ? Math.Round(req.GuaranteeValueNew / dtl.UnitPriceActual * 100m, 2) : 0m;
        dtl.PMPDGuaranteeRemain = Math.Max(0m, dtl.GuaranteeValue - dtl.PMPDAmount_SumForGuarantee);
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        var activeDtls = entity.Details.Where(d => d.GuaranteeDetailStatus is CarCarConst.Stage.Pending or CarCarConst.Stage.Approved or CarCarConst.Stage.Finished).ToList();
        entity.TotalAmount = activeDtls.Sum(d => d.GuaranteeValue);
        entity.AvailableGuarantee = Math.Max(0m, entity.TotalAmount - entity.AllocatedAmount);
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        await RecalculateSettlementAsync([entity.GuaranteeNo], user);
        return (await GetByGuaranteeNoAsync(entity.GuaranteeNo))!;
    }

    public async Task<PmtGuarantee> UpdDiscountPmtValueHQAsync(string guaranteeNo, PmtGuaranteeUpdDiscountReq req, string user)
    {
        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", $"Không tìm thấy bảo lãnh '{guaranteeNo}'.", 404);

        if (req.DiscountPmtValue < 0m)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Update_InvalidDiscountPmtValue", "Giá trị chiết khấu không được âm.");

        entity.DiscountPmtDate = req.DiscountPmtDate.Date;
        entity.DiscountPmtValue = req.DiscountPmtValue;
        entity.DateEnd_Discount ??= req.DiscountPmtDate.Date;
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtGuarantee> UpdDateRecieveGrtRootHQAsync(string guaranteeNo, PmtGuaranteeUpdRootDateReq req, string user)
    {
        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", $"Không tìm thấy bảo lãnh '{guaranteeNo}'.", 404);

        if (entity.GuaranteeStatus is CarCarConst.Stage.Rejected or CarCarConst.Stage.Cancel)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_UpdMulti_DateRecieveGrtRoot_InvalidGuaranteeStatus",
                $"Trạng thái bảo lãnh '{entity.GuaranteeStatus}' không cho phép cập nhật ngày nhận bản gốc.", 409);

        if (!string.IsNullOrWhiteSpace(req.BankGuaranteeNo))
        {
            var bgn = req.BankGuaranteeNo.Trim().ToUpperInvariant();
            if (await CheckBankGuaranteeNoExistAsync(bgn, entity.GuaranteeNo))
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_UpdMulti_DateRecieveGrtRoot_BankGuaranteeNoExist",
                    $"Số bảo lãnh ngân hàng '{bgn}' đã tồn tại.", 409);
            entity.BankGuaranteeNo = bgn;
        }

        entity.DateRecieveGrtRoot = req.DateRecieveGrtRoot.Date;
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtGuarantee> UpdBankCodeMonitorHQAsync(string guaranteeNo, string bankCodeMonitor, string user)
    {
        if (string.IsNullOrWhiteSpace(bankCodeMonitor))
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Update_BankMonitor_BankCodeMonitorNull", "Ngân hàng giám sát không được để trống.");

        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", $"Không tìm thấy bảo lãnh '{guaranteeNo}'.", 404);

        entity.BankCodeMonitor = bankCodeMonitor.Trim().ToUpperInvariant();
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtGuarantee> UpdNumberOfDaysDeferredPaymentHQAsync(string guaranteeNo, PmtGuaranteeUpdDeferredDaysReq req, string user)
    {
        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", $"Không tìm thấy bảo lãnh '{guaranteeNo}'.", 404);

        if (req.NumberOfDaysDeferredPayment < 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_UpdateNumberOfDaysDeferredPayment_InvalidNumberOfDaysDeferredPayment",
                "Số ngày trả chậm LC không được âm.");

        if (req.Fee.HasValue || req.TypeFee != null)
        {
            var nextType = req.TypeFee != null ? req.TypeFee.Trim().ToUpperInvariant() : (entity.TypeFee ?? PmtGuaranteeConst.TypeFee.Percent);
            ValidateFee(req.Fee ?? entity.Fee, nextType, isCreate: false);
            entity.Fee = req.Fee ?? entity.Fee;
            entity.TypeFee = nextType;
        }

        var now = DateTime.Now;
        entity.NumberOfDaysDeferredPayment = req.NumberOfDaysDeferredPayment;
        foreach (var d in entity.Details)
        {
            d.NumberOfDaysDeferredPayment = req.NumberOfDaysDeferredPayment;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PmtGuaranteeAttachFile> SaveAttachFileAsync(string guaranteeNo, PmtGuaranteeAttachFileReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.GrtFileName))
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_AttachFile_InvalidGrtFileName", "Tên file đính kèm không được trống.");

        var entity = await GetByGuaranteeNoAsync(guaranteeNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeNotFound", $"Không tìm thấy bảo lãnh '{guaranteeNo}'.", 404);

        var currentTotalSize = entity.AttachFiles.Sum(f => f.FileSizeInBytes);
        if (req.FileSizeInBytes < 0 || currentTotalSize + req.FileSizeInBytes > PmtGuaranteeConst.MaxTotalAttachSizeBytes)
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_AttachFile_InvalidTotalSizeFile",
                $"Tổng dung lượng file đính kèm vượt giới hạn {PmtGuaranteeConst.MaxTotalAttachSizeBytes / (1024 * 1024)} MB.");

        var nextIdx = entity.AttachFiles.Count == 0 ? 1 : entity.AttachFiles.Max(f => f.FileIndex) + 1;
        var file = new PmtGuaranteeAttachFile
        {
            PmtGuaranteeId = entity.Id,
            GuaranteeNo = entity.GuaranteeNo,
            FileIndex = nextIdx,
            GrtFileName = req.GrtFileName.Trim(),
            GrtFilePath = TrimOrNull(req.GrtFilePath) ?? $"/uploads/guarantees/{entity.GuaranteeNo}/{req.GrtFileName.Trim()}",
            FileUrl = TrimOrNull(req.FileUrl) ?? $"/uploads/guarantees/{entity.GuaranteeNo}/{req.GrtFileName.Trim()}",
            GrtFileRemark = TrimOrNull(req.GrtFileRemark),
            FileSizeInBytes = req.FileSizeInBytes,
            FileType = TrimOrNull(req.FileType) ?? Path.GetExtension(req.GrtFileName).TrimStart('.'),
            LogLUDateTime = DateTime.Now,
            LogLUBy = user
        };

        entity.AttachFiles.Add(file);
        entity.AttachFile = file.FileUrl;
        entity.LogLUDateTime = DateTime.Now;
        entity.LogLUBy = user;

        await db.SaveChangesAsync();
        return file;
    }

    /// <summary>
    /// Port 1:1 myPmt_Guarantee_Upd_DateEnd_01_New20181119 (Payment.cs:223-419):
    /// Tính tổng tiền đã xác nhận F trên từng xe của BL → cập nhật PMPDAmount_SumForGuarantee,
    /// PMPDGuaranteeRemain, AllocatedAmount, AvailableGuarantee = TotalAmount - AllocatedAmount,
    /// và DateEnd khi tất cả xe active đã thanh toán đủ min(GuaranteeValue, UnitPriceActual)!
    /// </summary>
    public async Task RecalculateSettlementAsync(IEnumerable<string> guaranteeNos, string user)
    {
        var keys = guaranteeNos.Where(s => !string.IsNullOrWhiteSpace(s))
            .Select(s => s.Trim().ToUpperInvariant()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
        if (keys.Count == 0) return;

        var now = DateTime.Now;
        foreach (var grtNo in keys)
        {
            var grt = await GetByGuaranteeNoAsync(grtNo);
            if (grt == null) continue;

            var finishedDetails = await db.PmtPaymentDetails.AsNoTracking()
                .Include(pd => pd.Payment)
                .Where(pd => pd.GuaranteeNo != null && EF.Functions.Like(pd.GuaranteeNo, grt.GuaranteeNo)
                    && pd.Payment != null && pd.Payment.PaymentStatus == CarCarConst.Stage.Finished)
                .ToListAsync();

            var activeDetails = grt.Details
                .Where(d => d.GuaranteeDetailStatus is CarCarConst.Stage.Approved or CarCarConst.Stage.Finished)
                .ToList();

            decimal totalAllocated = 0m;
            bool allSettled = activeDetails.Count > 0;
            DateTime? maxEndDate = null;

            foreach (var d in grt.Details)
            {
                var carPmts = finishedDetails.Where(pd => string.Equals(pd.CarId, d.CarId, StringComparison.OrdinalIgnoreCase)).ToList();
                var sumPaid = carPmts.Sum(pd => pd.Amount);
                var maxPmtDate = carPmts.Select(pd => pd.Payment!.PaymentEndDate ?? pd.Payment.ConfirmDate ?? pd.Payment.CreatedDate).DefaultIfEmpty().Max();

                var effectiveGrtVal = (d.UnitPriceActual > 0 && d.GuaranteeValue > d.UnitPriceActual) ? d.UnitPriceActual : d.GuaranteeValue;
                d.PMPDAmount_SumForGuarantee = sumPaid;
                d.PMPDGuaranteeRemain = Math.Max(0m, effectiveGrtVal - sumPaid);

                if (d.GuaranteeDetailStatus is CarCarConst.Stage.Approved or CarCarConst.Stage.Finished)
                {
                    totalAllocated += Math.Min(sumPaid, effectiveGrtVal);
                    if (sumPaid + 0.001m >= effectiveGrtVal && effectiveGrtVal > 0m)
                    {
                        var endDt = maxPmtDate == default ? DateTime.Today : maxPmtDate.Date;
                        d.DateEnd = endDt;
                        if (!maxEndDate.HasValue || endDt > maxEndDate.Value) maxEndDate = endDt;
                    }
                    else
                    {
                        allSettled = false;
                        d.DateEnd = null;
                    }
                }
                d.LogLUDateTime = now;
                d.LogLUBy = user;
            }

            grt.AllocatedAmount = totalAllocated;
            grt.AvailableGuarantee = Math.Max(0m, grt.TotalAmount - totalAllocated);
            if (grt.GuaranteeStatus is CarCarConst.Stage.Approved or CarCarConst.Stage.Finished)
            {
                grt.DateEnd = allSettled ? maxEndDate : null;
                grt.DateEnd_Discount = allSettled ? maxEndDate : null;
            }
            grt.LogLUDateTime = now;
            grt.LogLUBy = user;
        }

        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(PmtGuaranteeSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 500;
        var data = await SearchAsync(filter);

        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_Guarantee");
        var headers = new[]
        {
            "STT", "Số bảo lãnh", "Số BL ngân hàng", "Mã đại lý", "Mã NH", "Loại BL/LC",
            "Ngày mở", "Ngày hết hạn", "Ngày tất toán", "Kỳ hạn", "Kỳ hạn thực",
            "Tổng GT bảo lãnh", "Đã thanh toán BL", "Khả dụng BL", "Phí", "Loại phí",
            "Số ngày trả chậm", "NH giám sát", "Trạng thái", "Ngày nhận bản gốc",
            "Ngày trả CK", "GT CK thực trả", "Ngày duyệt", "Người tạo", "Ghi chú"
        };
        for (int c = 0; c < headers.Length; c++)
        {
            ws.Cells[1, c + 1].Value = headers[c];
            ws.Cells[1, c + 1].Style.Font.Bold = true;
        }
        for (int i = 0; i < data.Items.Count; i++)
        {
            var g = data.Items[i];
            int r = i + 2;
            ws.Cells[r, 1].Value = i + 1;
            ws.Cells[r, 2].Value = g.GuaranteeNo;
            ws.Cells[r, 3].Value = g.BankGuaranteeNo;
            ws.Cells[r, 4].Value = g.DealerCode;
            ws.Cells[r, 5].Value = g.BankCode;
            ws.Cells[r, 6].Value = g.GuaranteeType;
            ws.Cells[r, 7].Value = g.DateOpen.ToString("yyyy-MM-dd");
            ws.Cells[r, 8].Value = g.DateExpired.ToString("yyyy-MM-dd");
            ws.Cells[r, 9].Value = g.DateEnd?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 10].Value = g.Term;
            ws.Cells[r, 11].Value = g.TermActual;
            ws.Cells[r, 12].Value = g.TotalAmount;
            ws.Cells[r, 13].Value = g.AllocatedAmount;
            ws.Cells[r, 14].Value = g.AvailableGuarantee;
            ws.Cells[r, 15].Value = g.Fee;
            ws.Cells[r, 16].Value = g.TypeFee ?? "";
            ws.Cells[r, 17].Value = g.NumberOfDaysDeferredPayment;
            ws.Cells[r, 18].Value = g.BankCodeMonitor ?? "";
            ws.Cells[r, 19].Value = PmtGuaranteeConst.StatusLabels.Get(g.GuaranteeStatus);
            ws.Cells[r, 20].Value = g.DateRecieveGrtRoot?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 21].Value = g.DiscountPmtDate?.ToString("yyyy-MM-dd") ?? "";
            ws.Cells[r, 22].Value = g.DiscountPmtValue;
            ws.Cells[r, 23].Value = g.ApprovedDate?.ToString("yyyy-MM-dd HH:mm:ss") ?? "";
            ws.Cells[r, 24].Value = g.CreatedBy ?? "";
            ws.Cells[r, 25].Value = g.Remark ?? "";
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    /// <summary>Guard Fee & TypeFee (Payment.cs:3640-3685, đã tích hợp QA fix C1: PERCENT phải > 0 và <= 3).</summary>
    private static void ValidateFee(decimal? fee, string? typeFee, bool isCreate)
    {
        if (!fee.HasValue && string.IsNullOrWhiteSpace(typeFee)) return;

        var tf = (typeFee ?? "").Trim().ToUpperInvariant();
        if (tf == PmtGuaranteeConst.TypeFee.Percent)
        {
            if (!fee.HasValue || fee.Value <= 0m || fee.Value > PmtGuaranteeConst.MaxFeePercent)
            {
                var err = isCreate
                    ? "ErridNDMSSales.Pmt_Guarantee_Create_InvalidFee"
                    : (fee.GetValueOrDefault() > PmtGuaranteeConst.MaxFeePercent
                        ? "ErridNDMSSales.PmtGuarantee_UpdateHQ_FeeGreaterThanThree"
                        : "ErridNDMSSales.PmtGuarantee_UpdateHQ_FeeLessThanOrEqualZero");
                throw new CarDomainException(err, $"Phí phát hành theo % phải lớn hơn 0 và nhỏ hơn hoặc bằng {PmtGuaranteeConst.MaxFeePercent}%.");
            }
        }
        else if (tf == PmtGuaranteeConst.TypeFee.Amount)
        {
            if (!fee.HasValue || fee.Value < 0m)
                throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidFee", "Phí phát hành theo số tiền phải >= 0.");
        }
        else
        {
            throw new CarDomainException("ErridNDMSSales.Pmt_Guarantee_Create_InvalidTypeFee",
                $"Loại phí phát hành '{tf}' không hợp lệ (chỉ nhận PERCENT hoặc AMOUNT).");
        }
    }

    private async Task EnsureWithinBankCreditLimitAsync(string dealerCode, string bankCode, decimal amountToLock, string currentGuaranteeNo)
    {
        var bankDealer = await db.MstBankDealers.AsNoTracking()
            .FirstOrDefaultAsync(b => EF.Functions.Like(b.DealerCode, dealerCode)
                                   && EF.Functions.Like(b.BankCode, bankCode)
                                   && b.FlagActive == "1");
        if (bankDealer is not { CreditAmount: > 0m }) return;

        var openGuarantees = await db.PmtGuarantees.AsNoTracking()
            .Where(g => EF.Functions.Like(g.DealerCode, dealerCode)
                     && EF.Functions.Like(g.BankCode, bankCode)
                     && (g.GuaranteeStatus == "A" || g.GuaranteeStatus == "P")
                     && g.DateEnd == null
                     && !EF.Functions.Like(g.GuaranteeNo, currentGuaranteeNo))
            .Select(g => g.AvailableGuarantee)
            .ToListAsync();
        var openExposure = openGuarantees.Sum();
        if (openExposure + amountToLock > bankDealer.CreditAmount)
        {
            throw new CarDomainException(
                "ErridNDMSSales.Pmt_Guarantee_OverBankCreditLimit",
                $"Hạn mức bảo lãnh của ĐL '{dealerCode}' tại NH '{bankCode}' bị vượt: đang mở {openExposure:N0} + mới {amountToLock:N0} > hạn mức {bankDealer.CreditAmount:N0} ₫.",
                409);
        }
    }

    private static string? TrimOrNull(string? s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();
}
