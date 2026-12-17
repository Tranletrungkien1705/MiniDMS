using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Car_DocReqList — port 1:1 CarDocReqListController.Search.</summary>
public class CarDocReqListSearchFilter
{
    public string? DRListCode { get; set; }
    public string? TypeCRR { get; set; }
    public string? DRListStatus { get; set; }
    public string? VIN { get; set; }
    public string? DealerCode { get; set; }
    public string? CarId { get; set; }
    public string? BankCode { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public string? DRDtlStatus { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? LoanSupportDateEndFrom { get; set; }
    public DateTime? LoanSupportDateEndTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarDocReqDtlInputItem
{
    public string CarId { get; set; } = "";
    public string VIN { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string? DealerCodeRecieve { get; set; }
    public string? DealerNameRecieve { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string? BankGuaranteeNo { get; set; }
    public string? Remark { get; set; }
}

public class CarDocReqListCreateReq
{
    public string? DRListCode { get; set; }
    public string TypeCRR { get; set; } = CarDocReqListConst.DocReqType.Dealer;
    public string? LetterRepresentationNo { get; set; }
    public DateTime? LetterRepresentationDate { get; set; }
    public int? LoanSupportDay { get; set; }
    public string? Remark { get; set; }
    public List<CarDocReqDtlInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Car_DocReqList (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class CarDocReqListUpdateReq
{
    public string? LetterRepresentationNo { get; set; }
    public DateTime? LetterRepresentationDate { get; set; }
    public int? LoanSupportDay { get; set; }
    public string? Remark { get; set; }
    public List<CarDocReqDtlInputItem>? Details { get; set; }
}

public interface ICarDocReqListService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<CarDocReqList>> SearchAsync(CarDocReqListSearchFilter filter);
    Task<CarDocReqList?> GetByIdAsync(int id);
    Task<CarDocReqList?> GetByDRListCodeAsync(string drListCode);
    Task<CarDocReqList> CreateDLAsync(CarDocReqListCreateReq req, string user);
    Task<CarDocReqList> UpdateHQAsync(string drListCode, CarDocReqListUpdateReq req, string user);
    Task<CarDocReqList> Approve1HQAsync(string drListCode, string user);
    Task<CarDocReqList> Approve2DtlHQAsync(string drListCode, string vin, string user);
    Task<CarDocReqList> ApprBankDtlHQAsync(string drListCode, string vin, string user);
    Task<CarDocReqList> CancelHQAsync(string drListCode, string user);
    Task<CarDocReqList> CancelDtlHQAsync(string drListCode, string vin, string user);
    Task DeleteHQAsync(string drListCode, string user);
    Task<byte[]> ExportExcelAsync(CarDocReqListSearchFilter filter);
}

public class CarDocReqListService(AppDbContext db) : ICarDocReqListService
{
    static CarDocReqListService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}DRL";
        var existing = await db.CarDocReqLists.AsNoTracking()
            .Where(x => EF.Functions.Like(x.DRListCode, $"{prefix}%"))
            .Select(x => x.DRListCode).ToListAsync();
        var max = 0;
        foreach (var no in existing)
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<CarDocReqList>> SearchAsync(CarDocReqListSearchFilter f)
    {
        var q = db.CarDocReqLists.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DRListCode))
            q = q.Where(x => EF.Functions.Like(x.DRListCode, $"%{f.DRListCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.TypeCRR))
            q = q.Where(x => EF.Functions.Like(x.TypeCRR, f.TypeCRR.Trim()));
        if (!string.IsNullOrWhiteSpace(f.DRListStatus))
        {
            var sts = f.DRListStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (sts.Length > 0) q = q.Where(x => sts.Contains(x.DRListStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
            q = q.Where(x => (x.VIN != null && EF.Functions.Like(x.VIN, $"%{f.VIN.Trim()}%"))
                          || x.Details.Any(d => EF.Functions.Like(d.VIN, $"%{f.VIN.Trim()}%")));
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.DealerCode, $"%{f.DealerCode.Trim()}%")));
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var cid = f.CarId.Trim();
            q = q.Where(x => x.Details.Any(d => d.CarId == cid));
        }
        if (!string.IsNullOrWhiteSpace(f.BankCode))
        {
            var bc = f.BankCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.BankCode == bc));
        }
        if (!string.IsNullOrWhiteSpace(f.BankGuaranteeNo))
        {
            var bgn = f.BankGuaranteeNo.Trim();
            q = q.Where(x => x.Details.Any(d => d.BankGuaranteeNo == bgn));
        }
        if (!string.IsNullOrWhiteSpace(f.DRDtlStatus))
        {
            var dSts = f.DRDtlStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (dSts.Length > 0) q = q.Where(x => x.Details.Any(d => dSts.Contains(d.DRDtlStatus)));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate < f.CreatedDateTo.Value.Date.AddDays(1));
        if (f.LoanSupportDateEndFrom.HasValue)
            q = q.Where(x => x.LoanSupportDateEnd >= f.LoanSupportDateEndFrom.Value.Date);
        if (f.LoanSupportDateEndTo.HasValue)
            q = q.Where(x => x.LoanSupportDateEnd <= f.LoanSupportDateEndTo.Value.Date);

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CarDocReqList>(items, total, idx, size);
    }

    public Task<CarDocReqList?> GetByIdAsync(int id)
        => db.CarDocReqLists.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<CarDocReqList?> GetByDRListCodeAsync(string drListCode)
    {
        var key = (drListCode ?? "").Trim();
        return db.CarDocReqLists.Include(x => x.Details)
            .FirstOrDefaultAsync(x => EF.Functions.Like(x.DRListCode, key));
    }

    public async Task<CarDocReqList> CreateDLAsync(CarDocReqListCreateReq req, string user)
    {
        var drCode = string.IsNullOrWhiteSpace(req.DRListCode) ? await GetSeqAsync() : req.DRListCode.Trim().ToUpperInvariant();
        if (drCode.Length < 5)
            throw new CarDomainException("ErridNDMSSales.Car_DocReq_CreateTypeNormalOrSpecial_InvalidDocRequestNo", $"Số đề nghị '{drCode}' phải >= 5 ký tự.");

        var typeCrr = (req.TypeCRR ?? CarDocReqListConst.DocReqType.Dealer).Trim().ToUpperInvariant();
        if (typeCrr is not (CarDocReqListConst.DocReqType.Normal or CarDocReqListConst.DocReqType.Special or CarDocReqListConst.DocReqType.Dealer))
            throw new CarDomainException("ErridNDMSSales.Car_DocReq_CreateTypeNormalOrSpecial_InvalidTypeCRR", $"Loại đề nghị '{req.TypeCRR}' không hợp lệ.");

        ValidateLoanRepresentation(req.LoanSupportDay, req.LetterRepresentationNo, req.LetterRepresentationDate);

        if (await db.CarDocReqLists.AnyAsync(x => EF.Functions.Like(x.DRListCode, drCode)))
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DocReqExist", $"Đề nghị '{drCode}' đã tồn tại.", 409);

        var items = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN) || !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        if (items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_Update_TableBlank", "Danh sách xe đề nghị giấy tờ không được trống.");

        var now = DateTime.UtcNow;
        var entity = new CarDocReqList
        {
            DRListCode = drCode,
            VIN = items.Count == 1 ? items[0].VIN.Trim().ToUpperInvariant() : null,
            CreatedDate = now,
            CreatedBy = user,
            DRListStatus = CarDocReqListConst.Status.Pending,
            TypeCRR = typeCrr,
            LetterRepresentationNo = req.LetterRepresentationNo?.Trim(),
            LetterRepresentationDate = req.LetterRepresentationDate,
            LoanSupportDay = req.LoanSupportDay,
            LoanSupportDateEnd = req.LoanSupportDay.HasValue && req.LetterRepresentationDate.HasValue
                ? req.LetterRepresentationDate.Value.AddDays(req.LoanSupportDay.Value)
                : null,
            Remark = req.Remark?.Trim(),
            LogLUDateTime = now,
            LogLUBy = user
        };

        await BuildDetailsAsync(entity, items, now, user);
        db.CarDocReqLists.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CarDocReqList> UpdateHQAsync(string drListCode, CarDocReqListUpdateReq req, string user)
    {
        var entity = await GetByDRListCodeAsync(drListCode)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{drListCode}'.", 404);
        if (entity.DRListStatus != CarDocReqListConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DRListStatusNotMatched", "Chỉ được sửa đề nghị ở trạng thái Chờ duyệt (P).");

        var nextLoanDay = req.LoanSupportDay ?? entity.LoanSupportDay;
        var nextLetterNo = req.LetterRepresentationNo ?? entity.LetterRepresentationNo;
        var nextLetterDate = req.LetterRepresentationDate ?? entity.LetterRepresentationDate;
        ValidateLoanRepresentation(nextLoanDay, nextLetterNo, nextLetterDate);

        entity.LoanSupportDay = nextLoanDay;
        entity.LetterRepresentationNo = nextLetterNo?.Trim();
        entity.LetterRepresentationDate = nextLetterDate;
        entity.LoanSupportDateEnd = nextLoanDay.HasValue && nextLetterDate.HasValue
            ? nextLetterDate.Value.AddDays(nextLoanDay.Value) : null;
        if (req.Remark != null) entity.Remark = req.Remark.Trim();

        var now = DateTime.UtcNow;
        if (req.Details != null)
        {
            var valid = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN) || !string.IsNullOrWhiteSpace(d.CarId)).ToList();
            if (valid.Count == 0)
                throw new CarDomainException("ErridNDMSSales.Car_DocReqList_Update_TableBlank", "Danh sách xe đề nghị không được trống.");
            db.CarDocReqDetails.RemoveRange(entity.Details);
            entity.Details.Clear();
            await BuildDetailsAsync(entity, valid, now, user);
        }

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CarDocReqList> Approve1HQAsync(string drListCode, string user)
    {
        var entity = await GetByDRListCodeAsync(drListCode)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{drListCode}'.", 404);
        if (entity.DRListStatus != CarDocReqListConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DRListStatusNotMatched", $"Đề nghị '{entity.DRListCode}' phải ở trạng thái P để duyệt cấp 1.");

        var now = DateTime.UtcNow;
        // DocReq.cs:4227 — Loại NORMAL duyệt thẳng P -> A2; loại SPECIAL/DEALER duyệt P -> A1
        var isNormal = entity.TypeCRR == CarDocReqListConst.DocReqType.Normal;
        var nextStatus = isNormal ? CarDocReqListConst.Status.Approved2 : CarDocReqListConst.Status.Approved1;

        entity.DRListStatus = nextStatus;
        entity.ApprovedDate1 = now;
        entity.ApprovedBy1 = user;
        if (isNormal)
        {
            entity.ApprovedDate2 = now;
            entity.ApprovedBy2 = user;
        }
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.DRDtlStatus = nextStatus;
            d.ApprovedDate1 = now;
            d.ApprovedBy1 = user;
            if (isNormal)
            {
                d.ApprovedDate2 = now;
                d.ApprovedBy2 = user;
            }
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CarDocReqList> Approve2DtlHQAsync(string drListCode, string vin, string user)
    {
        var entity = await GetByDRListCodeAsync(drListCode)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{drListCode}'.", 404);
        var dtl = entity.Details.FirstOrDefault(d => d.VIN.Equals(vin.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqDtlNotFound", $"Không tìm thấy VIN '{vin}' trong đề nghị '{drListCode}'.", 404);
        if (dtl.DRDtlStatus != CarDocReqListConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DRListStatusNotMatched", $"Dòng xe '{vin}' phải ở trạng thái A1 để duyệt cấp 2.");

        var now = DateTime.UtcNow;
        dtl.DRDtlStatus = CarDocReqListConst.Status.Approved2;
        dtl.ApprovedDate2 = now;
        dtl.ApprovedBy2 = user;
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        if (entity.Details.Where(d => d.DRDtlStatus != CarDocReqListConst.Status.Cancel).All(d => d.DRDtlStatus == CarDocReqListConst.Status.Approved2))
        {
            entity.DRListStatus = CarDocReqListConst.Status.Approved2;
            entity.ApprovedDate2 = now;
            entity.ApprovedBy2 = user;
        }
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CarDocReqList> ApprBankDtlHQAsync(string drListCode, string vin, string user)
    {
        var entity = await GetByDRListCodeAsync(drListCode)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{drListCode}'.", 404);
        var dtl = entity.Details.FirstOrDefault(d => d.VIN.Equals(vin.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqDtlNotFound", $"Không tìm thấy VIN '{vin}' trong đề nghị '{drListCode}'.", 404);
        if (dtl.DRDtlStatus == CarDocReqListConst.Status.Cancel)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqDtl_CheckCar_DocReqDtlStatusNotMatched", $"Dòng xe '{vin}' đã hủy, không thể xác nhận ngân hàng.");
        if (!string.Equals(dtl.BankApprStatus, "P", StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.Car_DocReqDtl_CheckCar_BankApprStatusStatusNotMatched", $"Trạng thái ngân hàng của VIN '{vin}' phải là P (hiện tại '{dtl.BankApprStatus}').");

        var now = DateTime.UtcNow;
        dtl.BankApprStatus = "A";
        dtl.BankApprDTime = now;
        dtl.BankApprBy = user;
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CarDocReqList> CancelHQAsync(string drListCode, string user)
    {
        var entity = await GetByDRListCodeAsync(drListCode)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{drListCode}'.", 404);
        if (entity.DRListStatus is not (CarDocReqListConst.Status.Pending or CarDocReqListConst.Status.Approved1))
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DRListStatusNotMatched", $"Chỉ hủy được đề nghị ở trạng thái P hoặc A1.");

        var vins = entity.Details.Select(d => d.VIN).ToList();
        await EnsureNotReferencedByInvoicesAsync(vins, isDetail: false, isDelete: false);

        var now = DateTime.UtcNow;
        entity.DRListStatus = CarDocReqListConst.Status.Cancel;
        entity.CancelDate = now;
        entity.CancelBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        foreach (var d in entity.Details)
        {
            d.DRDtlStatus = CarDocReqListConst.Status.Cancel;
            d.CancelDate = now;
            d.CancelBy = user;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<CarDocReqList> CancelDtlHQAsync(string drListCode, string vin, string user)
    {
        var entity = await GetByDRListCodeAsync(drListCode)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{drListCode}'.", 404);
        var dtl = entity.Details.FirstOrDefault(d => d.VIN.Equals(vin.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqDtlNotFound", $"Không tìm thấy VIN '{vin}' trong đề nghị '{drListCode}'.", 404);
        if (dtl.DRDtlStatus is not (CarDocReqListConst.Status.Pending or CarDocReqListConst.Status.Approved1))
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DRListStatusNotMatched", "Chỉ hủy được dòng xe ở trạng thái P hoặc A1.");

        await EnsureNotReferencedByInvoicesAsync([dtl.VIN], isDetail: true, isDelete: false);

        var now = DateTime.UtcNow;
        dtl.DRDtlStatus = CarDocReqListConst.Status.Cancel;
        dtl.CancelDate = now;
        dtl.CancelBy = user;
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        // Đồng bộ lại DRListStatus header khi hủy hết hoặc các dòng còn lại đều A2
        var activeDetails = entity.Details.Where(d => d.DRDtlStatus != CarDocReqListConst.Status.Cancel).ToList();
        if (activeDetails.Count == 0)
        {
            entity.DRListStatus = CarDocReqListConst.Status.Cancel;
            entity.CancelDate = now;
            entity.CancelBy = user;
        }
        else if (activeDetails.All(d => d.DRDtlStatus == CarDocReqListConst.Status.Approved2))
        {
            entity.DRListStatus = CarDocReqListConst.Status.Approved2;
            entity.ApprovedDate2 ??= now;
            entity.ApprovedBy2 ??= user;
        }

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteHQAsync(string drListCode, string user)
    {
        var entity = await GetByDRListCodeAsync(drListCode)
            ?? throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DocReqNotFound", $"Không tìm thấy đề nghị '{drListCode}'.", 404);
        if (entity.DRListStatus is not (CarDocReqListConst.Status.Pending or CarDocReqListConst.Status.Cancel))
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_CheckDB_DRListStatusNotMatched", "Chỉ xóa được đề nghị ở trạng thái P hoặc C.");

        var vins = entity.Details.Select(d => d.VIN).ToList();
        await EnsureNotReferencedByInvoicesAsync(vins, isDetail: false, isDelete: true);

        db.CarDocReqLists.Remove(entity);
        await db.SaveChangesAsync();
    }

    private async Task EnsureNotReferencedByInvoicesAsync(List<string> vins, bool isDetail, bool isDelete)
    {
        if (vins.Count == 0) return;
        var hasHtcInv = await db.VatHtcInvoiceDetails.AsNoTracking()
            .AnyAsync(d => vins.Contains(d.VIN) && d.HTCStatusDetail != VatHtcInvoiceConst.Status.Cancel);
        if (hasHtcInv)
            throw new CarDomainException(
                isDelete ? "ErridNDMSSales.Car_DocReqDtl_Delete_ExistInvoice" : "ErridNDMSSales.Car_DocReqDtl_Cancel_ExistInvoice",
                "Không thể hủy/xóa vì VIN đã tồn tại trên hóa đơn VAT HTC.");

        var hasReqInv = await (
            from d in db.ReqRequestInvoiceDetails.AsNoTracking()
            join h in db.ReqRequestInvoices.AsNoTracking() on d.ReqRequestInvoiceId equals h.Id
            where vins.Contains(d.VIN) && h.ReqInvoiceStatus != ReqRequestInvoiceConst.Status.Reject && h.ReqInvoiceStatus != ReqRequestInvoiceConst.Status.Replaced
            select d.Id
        ).AnyAsync();
        if (hasReqInv)
        {
            var errCode = (isDetail, isDelete) switch
            {
                (true, true) => "ErridNDMSSales.Car_DocReqDtl_Delete_ExistRDInvoice",
                (true, false) => "ErridNDMSSales.Car_DocReqDtl_Cancel_ExistRDInvoice",
                (false, true) => "ErridNDMSSales.Car_DocReqList_Delete_ExistRDInvoice",
                (false, false) => "ErridNDMSSales.Car_DocReqList_Cancel_ExistRDInvoice",
            };
            throw new CarDomainException(errCode, "Không thể hủy/xóa vì VIN đã tồn tại trên Đề nghị xuất hóa đơn (Req_RequestInvoice).");
        }
    }

    public async Task<byte[]> ExportExcelAsync(CarDocReqListSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_DocReqList");
        var headers = new[] { "DRListCode", "TypeCRR", "DRListStatus", "VIN", "CarId", "DealerCode", "DRDtlStatus", "BankApprStatus", "BankCode", "CreatedDate" };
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
                ws.Cells[row, 1].Value = m.DRListCode;
                ws.Cells[row, 2].Value = m.TypeCRR;
                ws.Cells[row, 3].Value = CarDocReqListConst.Status.Get(m.DRListStatus);
                ws.Cells[row, 4].Value = d.VIN;
                ws.Cells[row, 5].Value = d.CarId;
                ws.Cells[row, 6].Value = d.DealerCode;
                ws.Cells[row, 7].Value = d.DRDtlStatus;
                ws.Cells[row, 8].Value = d.BankApprStatus;
                ws.Cells[row, 9].Value = d.BankCode;
                ws.Cells[row, 10].Value = m.CreatedDate.ToString("yyyy-MM-dd");
                row++;
            }
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    private static void ValidateLoanRepresentation(int? loanSupportDay, string? letterNo, DateTime? letterDate)
    {
        if (loanSupportDay.HasValue && loanSupportDay.Value <= 0)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_Update_InvalidLoanSupportDay", "Số ngày hỗ trợ vay vốn (LoanSupportDay) phải > 0.");
        if (loanSupportDay.HasValue && string.IsNullOrWhiteSpace(letterNo))
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_Update_InvalidLoanSupportDayOrLetterRepresentationNo", "Có số ngày hỗ trợ vay vốn thì bắt buộc nhập Số tờ trình (LetterRepresentationNo).");
        if (loanSupportDay.HasValue && !letterDate.HasValue)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_Update_InvalidLoanSupportDayOrLetterRepresentationDate", "Có số ngày hỗ trợ vay vốn thì bắt buộc nhập Ngày tờ trình (LetterRepresentationDate).");
        if (!string.IsNullOrWhiteSpace(letterNo) && !letterDate.HasValue)
            throw new CarDomainException("ErridNDMSSales.Car_DocReqList_Update_InvalidLetterRepresentationDateOrLetterRepresentationNo", "Có Số tờ trình thì bắt buộc nhập Ngày tờ trình.");
    }

    private async Task BuildDetailsAsync(CarDocReqList entity, List<CarDocReqDtlInputItem> items, DateTime now, string user)
    {
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in items)
        {
            var vin = item.VIN.Trim().ToUpperInvariant();
            var carId = item.CarId.Trim().ToUpperInvariant();
            if (!seen.Add($"{carId}|{vin}"))
                throw new CarDomainException("ErridNDMSSales.Car_DocReq_CreateTypeNormalOrSpecial_DuplicateKeyDetail", $"Trùng xe '{carId}/{vin}' trong đề nghị.");

            var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(x =>
                (!string.IsNullOrEmpty(carId) && EF.Functions.Like(x.CarId, carId))
                || (!string.IsNullOrEmpty(vin) && x.VIN != null && EF.Functions.Like(x.VIN, vin)));

            var resolvedCarId = !string.IsNullOrEmpty(carId) ? carId : (car?.CarId ?? vin);
            var resolvedVin = !string.IsNullOrEmpty(vin) ? vin : (car?.VIN ?? carId);
            var resolvedDealer = !string.IsNullOrWhiteSpace(item.DealerCode) ? item.DealerCode.Trim().ToUpperInvariant() : (car?.DealerCode ?? "VS058");

            entity.Details.Add(new CarDocReqDtl
            {
                DRListCode = entity.DRListCode,
                VIN = resolvedVin,
                CarId = resolvedCarId,
                DealerCode = resolvedDealer,
                DRDtlStatus = entity.DRListStatus,
                LoanSupportDateEnd = entity.LoanSupportDateEnd,
                BankApprStatus = "P",
                DealerCodeRecieve = item.DealerCodeRecieve?.Trim() ?? resolvedDealer,
                DealerNameRecieve = item.DealerNameRecieve?.Trim(),
                SOCode = car?.SOCode,
                ModelCode = car?.ModelCode,
                AC_SpecDescription = car?.SpecDescription,
                BankCode = item.BankCode?.Trim(),
                BankName = item.BankName?.Trim(),
                BankGuaranteeNo = item.BankGuaranteeNo?.Trim(),
                DutyCompleted_Percent = car?.DutyCompletePercent ?? 0m,
                UnitPriceActual = car?.UnitPriceActual ?? 0m,
                Remark = item.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
    }
}
