using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc tìm kiếm PRD_PaymentReqDiscount — port 1:1 từ PRDPaymentReqDiscountController.SearchHQ/DL/WHHQ/WHDL.
/// Exact `=` cho SPSRCode, DealerCode, AreaRootCode, PRDiscountStatus, FlagDataWH;
/// EF.Functions.Like cho PRDiscountNo, VIN.
/// </summary>
public class PrdPaymentReqDiscountSearchFilter
{
    public string? PRDiscountNo { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? Appr2DateFrom { get; set; }
    public DateTime? Appr2DateTo { get; set; }
    public string? SPSRCode { get; set; }
    public string? DealerCode { get; set; }
    public string? AreaRootCode { get; set; }
    public string? VIN { get; set; }
    public string? PRDiscountStatus { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PrdDiscountDetailInputItem
{
    public string VIN { get; set; } = "";
    public string? CarId { get; set; }
    public decimal AmountDealerRequest { get; set; }
    public decimal? AmountHTCAppr { get; set; }
    public string? CustomerName { get; set; }
    public DateTime? HTCApprDate { get; set; }
    public string? Remark { get; set; }
}

public class PrdDiscountCreateReq
{
    public string? PRDiscountNo { get; set; }
    public string SPSRCode { get; set; } = "";
    public string DealerCode { get; set; } = "";
    public string? MD_DealerName { get; set; }
    public string? AreaCode { get; set; }
    public string? AreaRootCode { get; set; }
    public string? Remark { get; set; }
    public List<PrdDiscountDetailInputItem> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần PRD_PaymentReqDiscount (nullable chống wipe cột khi partial PUT / MVC Edit).</summary>
public class PrdDiscountUpdateReq
{
    public string? SPSRCode { get; set; }
    public string? DealerCode { get; set; }
    public string? MD_DealerName { get; set; }
    public string? AreaCode { get; set; }
    public string? AreaRootCode { get; set; }
    public string? Remark { get; set; }
    public List<PrdDiscountDetailInputItem>? Details { get; set; }
}

public record PrdDiscountApproveAmountItem(string PRDiscountNo, string VIN, decimal AmountHTCAppr);
public record PrdDiscountCancelReq(string? CancelReason = null, bool IsReject = false);

public interface IPrdPaymentReqDiscountService
{
    Task<string> GetSeqForPRDiscountAsync();
    Task<PagedResult<PrdPaymentReqDiscount>> SearchAsync(PrdPaymentReqDiscountSearchFilter filter);
    Task<PrdPaymentReqDiscount?> GetByIdAsync(int id);
    Task<PrdPaymentReqDiscount?> GetByPRDiscountNoAsync(string prDiscountNo);

    Task<PrdPaymentReqDiscount> CreateDLAsync(PrdDiscountCreateReq req, string user);
    Task<PrdPaymentReqDiscount> UpdateDLAsync(string prDiscountNo, PrdDiscountUpdateReq req, string user);
    Task<int> UpdateDtlHQAsync(List<PrdDiscountApproveAmountItem> items, string user);
    Task<PrdPaymentReqDiscount> Approve1HQAsync(string prDiscountNo, string user);
    Task<PrdPaymentReqDiscount> Approve2HQAsync(string prDiscountNo, string user);
    Task<PrdPaymentReqDiscount> CancelHQAsync(string prDiscountNo, PrdDiscountCancelReq? req, string user);
    Task DeleteDLAsync(string prDiscountNo, string user);

    Task<byte[]> ExportExcelAsync(PrdPaymentReqDiscountSearchFilter filter);
    byte[] ExportTplAmountHQ();
    Task<List<PrdDiscountApproveAmountItem>> ImportAmountHQAsync(Stream stream, string user);
}

public class PrdPaymentReqDiscountService(AppDbContext db) : IPrdPaymentReqDiscountService
{
    static PrdPaymentReqDiscountService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqForPRDiscountAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}PRD";
        var existing = await db.PrdPaymentReqDiscounts.AsNoTracking()
            .Where(x => EF.Functions.Like(x.PRDiscountNo, $"{prefix}%"))
            .Select(x => x.PRDiscountNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max)
                max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<PrdPaymentReqDiscount>> SearchAsync(PrdPaymentReqDiscountSearchFilter f)
    {
        var q = db.PrdPaymentReqDiscounts.AsNoTracking()
            .Include(x => x.Details)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.PRDiscountNo))
        {
            var pat = $"%{f.PRDiscountNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.PRDiscountNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.SPSRCode))
        {
            var spsr = f.SPSRCode.Trim();
            q = q.Where(x => x.SPSRCode == spsr);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.AreaRootCode))
        {
            var area = f.AreaRootCode.Trim();
            q = q.Where(x => x.AreaRootCode == area || x.AreaCode == area);
        }
        if (!string.IsNullOrWhiteSpace(f.PRDiscountStatus))
        {
            var st = f.PRDiscountStatus.Trim();
            q = q.Where(x => x.PRDiscountStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagDataWH))
        {
            var wh = f.FlagDataWH.Trim();
            q = q.Where(x => x.FlagDataWH == wh);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vinPat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN, vinPat)));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate < f.CreatedDateTo.Value.Date.AddDays(1));
        if (f.Appr2DateFrom.HasValue)
            q = q.Where(x => x.Appr2Date >= f.Appr2DateFrom.Value.Date);
        if (f.Appr2DateTo.HasValue)
            q = q.Where(x => x.Appr2Date < f.Appr2DateTo.Value.Date.AddDays(1));

        var total = await q.CountAsync();
        var pageIndex = Math.Max(0, f.PageIndex);
        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 500);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(pageIndex * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

        return new PagedResult<PrdPaymentReqDiscount>(items, total, pageIndex, pageSize);
    }

    public Task<PrdPaymentReqDiscount?> GetByIdAsync(int id)
        => db.PrdPaymentReqDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<PrdPaymentReqDiscount?> GetByPRDiscountNoAsync(string prDiscountNo)
        => db.PrdPaymentReqDiscounts.Include(x => x.Details).FirstOrDefaultAsync(x => x.PRDiscountNo == prDiscountNo.Trim());

    public async Task<PrdPaymentReqDiscount> CreateDLAsync(PrdDiscountCreateReq req, string user)
    {
        var prNo = string.IsNullOrWhiteSpace(req.PRDiscountNo) ? await GetSeqForPRDiscountAsync() : req.PRDiscountNo.Trim();
        if (prNo.Length < 5)
            throw new CarDomainException("ErridNDMSSales.PaymentPaymentCreate_InvalidstrPRDiscountNo", "Số đề nghị chiết khấu tối thiểu 5 ký tự.", 400);
        if (string.IsNullOrWhiteSpace(req.SPSRCode))
            throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_Create_DL", "Mã chính sách hỗ trợ (SPSRCode) không được để trống.", 400);
        if (string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_Create_DL", "Mã đại lý (DealerCode) không được để trống.", 400);

        if (await db.PrdPaymentReqDiscounts.AnyAsync(x => x.PRDiscountNo == prNo))
            throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount", $"Số đề nghị '{prNo}' đã tồn tại.", 409);

        var inputDetails = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
        if (inputDetails.Count == 0)
            throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_Create_TableDetailBeBlank", "Chi tiết đề nghị (PRD_PaymentReqDiscountDtl) không được để trống.", 400);

        var spsrCode = req.SPSRCode.Trim();
        var dealerCode = req.DealerCode.Trim();
        var now = DateTime.Now;
        var builtDetails = new List<PrdPaymentReqDiscountDtl>();
        var seenVins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in inputDetails)
        {
            var vinNo = item.VIN.Trim();
            if (!seenVins.Add(vinNo))
                throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_Create_VINUsed", $"Trùng số VIN '{vinNo}' trong cùng đề nghị.", 400);

            if (item.AmountDealerRequest < 0)
                throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_Create_InvalidAmountDealerRequest", $"Số tiền đề nghị cho VIN '{vinNo}' phải >= 0.", 400);

            var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vinNo)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vinNo}' trong Car_VIN.", 404);

            // Guard PaymentReqDiscount.cs:4345: 1 VIN chỉ được hưởng mỗi chính sách (SPSRCode) 1 lần (trừ phiếu đã hủy C)
            var used = await db.PrdPaymentReqDiscountDetails.AsNoTracking()
                .Include(d => d.Request)
                .AnyAsync(d => d.VIN == vinNo
                    && d.Request != null
                    && d.Request.SPSRCode == spsrCode
                    && d.Request.PRDiscountStatus != PrdDiscountConst.Status.Cancel);
            if (used)
                throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_Create_VINUsed", $"VIN '{vinNo}' đã được đề nghị trong chính sách '{spsrCode}'.", 409);

            builtDetails.Add(await BuildDetailEntityAsync(prNo, spsrCode, dealerCode, item, carVin, user, now));
        }

        var entity = new PrdPaymentReqDiscount
        {
            PRDiscountNo = prNo,
            SPSRCode = spsrCode,
            DealerCode = dealerCode,
            MD_DealerName = req.MD_DealerName?.Trim(),
            AreaCode = req.AreaCode?.Trim(),
            AreaRootCode = (req.AreaRootCode ?? req.AreaCode)?.Trim(),
            Remark = req.Remark?.Trim(),
            PRDiscountStatus = PrdDiscountConst.Status.Pending,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = builtDetails
        };

        db.PrdPaymentReqDiscounts.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PrdPaymentReqDiscount> UpdateDLAsync(string prDiscountNo, PrdDiscountUpdateReq req, string user)
    {
        var entity = await GetByPRDiscountNoAsync(prDiscountNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountNotFound", $"Không tìm thấy đề nghị '{prDiscountNo}'.", 404);

        if (entity.PRDiscountStatus != PrdDiscountConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", $"Đề nghị '{prDiscountNo}' đang ở trạng thái '{entity.PRDiscountStatus}', chỉ sửa được khi P.", 409);

        if (req.SPSRCode != null) entity.SPSRCode = req.SPSRCode.Trim();
        if (req.DealerCode != null) entity.DealerCode = req.DealerCode.Trim();
        if (req.MD_DealerName != null) entity.MD_DealerName = req.MD_DealerName.Trim();
        if (req.AreaCode != null) entity.AreaCode = req.AreaCode.Trim();
        if (req.AreaRootCode != null) entity.AreaRootCode = req.AreaRootCode.Trim();
        if (req.Remark != null) entity.Remark = req.Remark.Trim();

        var now = DateTime.Now;
        if (req.Details != null)
        {
            var validInput = req.Details.Where(d => !string.IsNullOrWhiteSpace(d.VIN)).ToList();
            if (validInput.Count == 0)
                throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_Save_Input_PRD_PaymentReqDiscountDtlTblNotFound", "Chi tiết đề nghị không được rỗng khi cập nhật.", 400);

            foreach (var item in validInput)
            {
                if (item.AmountDealerRequest < 0)
                    throw new CarDomainException("ErridNDMSSales.PRDPaymentReqDiscountUpdateDL_InvalidAmountDealerRequest", $"Số tiền đề nghị cho VIN '{item.VIN}' phải >= 0.", 400);
            }

            // Thay thế tập chi tiết hoặc cập nhật từng dòng — không làm mất AmountHTCAppr nếu cùng VIN
            var oldByVin = entity.Details.ToDictionary(d => d.VIN, StringComparer.OrdinalIgnoreCase);
            db.PrdPaymentReqDiscountDetails.RemoveRange(entity.Details);

            var newDetails = new List<PrdPaymentReqDiscountDtl>();
            foreach (var item in validInput)
            {
                var vinNo = item.VIN.Trim();
                var carVin = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vinNo)
                    ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy số VIN '{vinNo}'.", 404);

                var usedElsewhere = await db.PrdPaymentReqDiscountDetails.AsNoTracking()
                    .Include(d => d.Request)
                    .AnyAsync(d => d.VIN == vinNo
                        && d.PRDiscountNo != entity.PRDiscountNo
                        && d.Request != null
                        && d.Request.SPSRCode == entity.SPSRCode
                        && d.Request.PRDiscountStatus != PrdDiscountConst.Status.Cancel);
                if (usedElsewhere)
                    throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_Create_VINUsed", $"VIN '{vinNo}' đã được đề nghị ở phiếu khác cùng chính sách '{entity.SPSRCode}'.", 409);

                var built = await BuildDetailEntityAsync(entity.PRDiscountNo, entity.SPSRCode, entity.DealerCode, item, carVin, user, now);
                built.PrdPaymentReqDiscountId = entity.Id;
                if (!item.AmountHTCAppr.HasValue && oldByVin.TryGetValue(vinNo, out var prev))
                    built.AmountHTCAppr = prev.AmountHTCAppr;
                newDetails.Add(built);
            }
            entity.Details = newDetails;
        }

        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<int> UpdateDtlHQAsync(List<PrdDiscountApproveAmountItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_UpdateMulti_Input_PRD_PaymentReqDiscountDtlTblNotFound", "Danh sách cập nhật số tiền HTC duyệt không được rỗng.", 400);

        var count = 0;
        var now = DateTime.Now;
        foreach (var item in items)
        {
            if (item.AmountHTCAppr < 0)
                throw new CarDomainException("ErridNDMSSales.PRD_PaymentReqDiscount_UpdateMulti_InvalidAmountHTCAppr", $"Số tiền HTC duyệt cho VIN '{item.VIN}' phải >= 0.", 400);

            var req = await GetByPRDiscountNoAsync(item.PRDiscountNo)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountNotFound", $"Không tìm thấy đề nghị '{item.PRDiscountNo}'.", 404);

            // Biz PaymentReqDiscount.cs:2406 kiểm trạng thái A1 hoặc A2
            if (req.PRDiscountStatus is not (PrdDiscountConst.Status.Approve1 or PrdDiscountConst.Status.Approve2))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", $"Đề nghị '{item.PRDiscountNo}' đang ở '{req.PRDiscountStatus}', phải ở trạng thái A1/A2 mới cập nhật số tiền HTC duyệt.", 409);

            var dtl = req.Details.FirstOrDefault(d => d.VIN == item.VIN.Trim())
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{item.VIN}' trong đề nghị '{item.PRDiscountNo}'.", 404);

            dtl.AmountHTCAppr = Math.Round(item.AmountHTCAppr, 0);
            dtl.HTCApprDate ??= now.Date;
            dtl.LogLUDateTime = now;
            dtl.LogLUBy = user;
            req.LogLUDateTime = now;
            req.LogLUBy = user;
            count++;
        }
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<PrdPaymentReqDiscount> Approve1HQAsync(string prDiscountNo, string user)
    {
        var entity = await GetByPRDiscountNoAsync(prDiscountNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountNotFound", $"Không tìm thấy đề nghị '{prDiscountNo}'.", 404);

        if (entity.PRDiscountStatus != PrdDiscountConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", $"Chỉ duyệt cấp 1 từ trạng thái P (hiện tại '{entity.PRDiscountStatus}').", 409);

        var now = DateTime.Now;
        entity.PRDiscountStatus = PrdDiscountConst.Status.Approve1;
        entity.Appr1Date = now;
        entity.Appr1By = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PrdPaymentReqDiscount> Approve2HQAsync(string prDiscountNo, string user)
    {
        var entity = await GetByPRDiscountNoAsync(prDiscountNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountNotFound", $"Không tìm thấy đề nghị '{prDiscountNo}'.", 404);

        if (entity.PRDiscountStatus != PrdDiscountConst.Status.Approve1)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", $"Chỉ duyệt cấp 2 từ trạng thái A1 (hiện tại '{entity.PRDiscountStatus}').", 409);

        var now = DateTime.Now;
        entity.PRDiscountStatus = PrdDiscountConst.Status.Approve2;
        entity.Appr2Date = now;
        entity.Appr2By = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;

        foreach (var d in entity.Details)
        {
            d.AmountHTCAppr ??= d.AmountDealerRequest;
            d.HTCApprDate ??= now.Date;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<PrdPaymentReqDiscount> CancelHQAsync(string prDiscountNo, PrdDiscountCancelReq? req, string user)
    {
        var entity = await GetByPRDiscountNoAsync(prDiscountNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountNotFound", $"Không tìm thấy đề nghị '{prDiscountNo}'.", 404);

        var now = DateTime.Now;
        if (req?.IsReject == true)
        {
            if (entity.PRDiscountStatus is not (PrdDiscountConst.Status.Pending or PrdDiscountConst.Status.Approve1))
                throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", $"Không thể từ chối phiếu ở trạng thái '{entity.PRDiscountStatus}'.", 409);
            entity.PRDiscountStatus = PrdDiscountConst.Status.Cancel;
            entity.CancelReason = req.CancelReason?.Trim();
        }
        else
        {
            // Biz PaymentReqDiscount.cs:3400-3423: CancelHQ đưa phiếu A1 về P
            if (entity.PRDiscountStatus != PrdDiscountConst.Status.Approve1)
                throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", $"Hủy duyệt (CancelHQ) chỉ áp dụng cho trạng thái A1 (hiện tại '{entity.PRDiscountStatus}').", 409);
            entity.PRDiscountStatus = PrdDiscountConst.Status.Pending;
            if (!string.IsNullOrWhiteSpace(req?.CancelReason)) entity.CancelReason = req.CancelReason.Trim();
        }

        entity.CancelDate = now;
        entity.CancelBy = user;
        entity.LogLUDateTime = now;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteDLAsync(string prDiscountNo, string user)
    {
        var entity = await GetByPRDiscountNoAsync(prDiscountNo)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountNotFound", $"Không tìm thấy đề nghị '{prDiscountNo}'.", 404);

        if (entity.PRDiscountStatus != PrdDiscountConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentReqDiscountInvalidPRDiscountStatus", $"Chỉ xóa được đề nghị ở trạng thái P (hiện tại '{entity.PRDiscountStatus}').", 409);

        db.PrdPaymentReqDiscounts.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(PrdPaymentReqDiscountSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 500;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("PRD_PaymentReqDiscount");
        string[] headers = ["STT", "Mã đại lý", "Tên đại lý", "Số ĐN hỗ trợ", "Chính sách", "Ngày tạo", "Ngày duyệt 2", "Trạng thái", "Ghi chú"];
        for (var i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }
        var row = 2;
        var stt = 0;
        foreach (var r in data.Items)
        {
            ws.Cells[row, 1].Value = ++stt;
            ws.Cells[row, 2].Value = r.DealerCode;
            ws.Cells[row, 3].Value = r.MD_DealerName;
            ws.Cells[row, 4].Value = r.PRDiscountNo;
            ws.Cells[row, 5].Value = r.SPSRCode;
            ws.Cells[row, 6].Value = r.CreatedDate.ToString("yyyy-MM-dd");
            ws.Cells[row, 7].Value = r.Appr2Date?.ToString("yyyy-MM-dd");
            ws.Cells[row, 8].Value = r.PRDiscountStatus;
            ws.Cells[row, 9].Value = r.Remark;
            row++;
        }

        var wsDtl = pkg.Workbook.Worksheets.Add("PRD_PaymentReqDiscountDtl");
        string[] dHeaders = ["Số ĐN", "VIN", "CarId", "ModelCode", "Số tiền ĐL đề nghị", "Số tiền HTC duyệt", "Khách hàng (Taxi)", "Số GD", "Biển số", "Số HĐ KH"];
        for (var i = 0; i < dHeaders.Length; i++)
        {
            wsDtl.Cells[1, i + 1].Value = dHeaders[i];
            wsDtl.Cells[1, i + 1].Style.Font.Bold = true;
        }
        var dr = 2;
        foreach (var r in data.Items)
        {
            foreach (var d in r.Details)
            {
                wsDtl.Cells[dr, 1].Value = d.PRDiscountNo;
                wsDtl.Cells[dr, 2].Value = d.VIN;
                wsDtl.Cells[dr, 3].Value = d.CarId;
                wsDtl.Cells[dr, 4].Value = d.ModelCode;
                wsDtl.Cells[dr, 5].Value = d.AmountDealerRequest;
                wsDtl.Cells[dr, 6].Value = d.AmountHTCAppr;
                wsDtl.Cells[dr, 7].Value = d.CustomerName;
                wsDtl.Cells[dr, 8].Value = d.DealNo;
                wsDtl.Cells[dr, 9].Value = d.PlateNo;
                wsDtl.Cells[dr, 10].Value = d.CusInvoiceNo;
                dr++;
            }
        }
        ws.Cells.AutoFitColumns();
        wsDtl.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    public byte[] ExportTplAmountHQ()
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("ImportAmountHQ");
        ws.Cells[1, 1].Value = "PRDiscountNo";
        ws.Cells[1, 2].Value = "VIN";
        ws.Cells[1, 3].Value = "AmountHTCAppr";
        ws.Cells[1, 1, 1, 3].Style.Font.Bold = true;
        return pkg.GetAsByteArray();
    }

    public async Task<List<PrdDiscountApproveAmountItem>> ImportAmountHQAsync(Stream stream, string user)
    {
        using var pkg = new ExcelPackage(stream);
        var ws = pkg.Workbook.Worksheets.FirstOrDefault()
            ?? throw new CarDomainException("ErridNDMSSales.PRDPaymentReqDiscountImportAmountHQ_InvalidExcelFile", "File Excel không hợp lệ.", 400);
        if (ws.Dimension == null || ws.Dimension.End.Row < 2)
            throw new CarDomainException("ErridNDMSSales.PRDPaymentReqDiscountImportAmountHQ_InvalidExcelFileEmpty", "File Excel import không có dữ liệu.", 400);

        var items = new List<PrdDiscountApproveAmountItem>();
        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            var prNo = ws.Cells[r, 1].Text.Trim();
            var vin = ws.Cells[r, 2].Text.Trim();
            var amtText = ws.Cells[r, 3].Text.Trim();
            if (string.IsNullOrEmpty(prNo) && string.IsNullOrEmpty(vin)) continue;
            if (string.IsNullOrEmpty(prNo))
                throw new CarDomainException("ErridNDMSSales.PRDPaymentReqDiscountImportAmountHQ_InvalidPRDiscountNo", $"Dòng {r}: Số ĐN hỗ trợ BH không được trống.", 400);
            if (string.IsNullOrEmpty(vin))
                throw new CarDomainException("ErridNDMSSales.PRDPaymentReqDiscountImportAmountHQ_InvalidVIN", $"Dòng {r}: Số VIN không được trống.", 400);
            if (!decimal.TryParse(amtText, out var amt) || amt < 0)
                throw new CarDomainException("ErridNDMSSales.PRDPaymentReqDiscountImportAmountHQ_InvalidAmountHTCAppr", $"Dòng {r}: Số tiền HTC duyệt '{amtText}' không hợp lệ.", 400);

            items.Add(new PrdDiscountApproveAmountItem(prNo, vin, amt));
        }

        if (items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.PRDPaymentReqDiscountImportAmountHQ_InvalidExcelFileEmpty", "File Excel không có dòng dữ liệu hợp lệ.", 400);

        await UpdateDtlHQAsync(items, user);
        return items;
    }

    private async Task<PrdPaymentReqDiscountDtl> BuildDetailEntityAsync(
        string prNo, string spsrCode, string dealerCode,
        PrdDiscountDetailInputItem item, CarVin carVin, string user, DateTime now)
    {
        var car = await db.CarCars.AsNoTracking().FirstOrDefaultAsync(c => c.VIN == carVin.VIN);
        var dealDtl = await db.DlsDealDetails.AsNoTracking()
            .Include(d => d.Deal)
            .FirstOrDefaultAsync(d => d.VIN == carVin.VIN && d.FlagCurrent == CarVinConst.Flag.Active && d.DeliveryStatus != DlsDealConst.DeliveryStatus.Cancel);

        return new PrdPaymentReqDiscountDtl
        {
            PRDiscountNo = prNo,
            VIN = carVin.VIN,
            CarId = !string.IsNullOrWhiteSpace(item.CarId) ? item.CarId.Trim() : car?.CarId,
            AmountDealerRequest = Math.Round(item.AmountDealerRequest, 0),
            AmountHTCAppr = item.AmountHTCAppr.HasValue ? Math.Round(item.AmountHTCAppr.Value, 0) : null,
            CustomerName = item.CustomerName?.Trim() ?? dealDtl?.Deal?.BuyerName,
            HTCApprDate = item.HTCApprDate,
            DealNo = dealDtl?.DealNo,
            DealerCode = dealDtl?.Deal?.DealerCode ?? car?.DealerCode ?? dealerCode,
            SPSRCode = spsrCode,
            ModelCode = carVin.ModelCode,
            SpecCode = carVin.SpecCode,
            SpecDescription = car?.SpecDescription,
            ActualSpec = carVin.ActualSpec,
            ColorCode = carVin.ColorCode,
            ProductionMonth = carVin.ProductionMonth,
            SOCode = car?.SOCode,
            ApprovedDate = car?.ApprovedDate,
            DlrContractNo = dealDtl?.Deal?.DlrContractNo ?? car?.DlrCtrNo,
            PlateNo = dealDtl?.PlateNo,
            CusInvoiceNo = dealDtl?.CusInvoiceNo,
            CusInvoiceDate = dealDtl?.CusInvoiceDate,
            DeliveryDate = dealDtl?.DeliveryDate,
            UnitPriceInit = car?.UnitPriceInit ?? carVin.TCGUnitPrice,
            UnitPriceActual = car?.UnitPriceActual ?? carVin.TInvoicePrice,
            AmountTotal = dealDtl?.Price ?? car?.UnitPriceActual,
            FullName = dealDtl?.Deal?.BuyerName,
            ProvinceName = dealDtl?.Deal?.BuyerProvince,
            SalesType = dealDtl?.Deal?.SalesType,
            AreaNameDealer = dealDtl?.Deal?.AreaNameDealer,
            Remark = item.Remark?.Trim(),
            MortageEndDate = carVin.MortageEndDate,
            FlagisHTC = carVin.FlagisHTC,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user
        };
    }
}
