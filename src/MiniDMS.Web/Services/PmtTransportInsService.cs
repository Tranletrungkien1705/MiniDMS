using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Pmt_TransportIns — port 1:1 PmtTransportInsController.SearchHQ.</summary>
public class PmtTransportInsSearchFilter
{
    public string? TransportInsNo { get; set; } // ==
    public string? VIN { get; set; } // ==
    public DateTime? CreateDateTimeFrom { get; set; }
    public DateTime? CreateDateTimeTo { get; set; }
    public string? PmtMonth { get; set; } // ==
    public string? TransportInsStatus { get; set; } // ==
    public string? HTVSignStatus { get; set; } // ==
    public string? TCMSSignStatus { get; set; } // ==
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class PmtTransportInsDtlInput
{
    public string VIN { get; set; } = "";
    public string? DlvMnNo { get; set; }
    public string? CarId { get; set; }
    public string? FStorageCode { get; set; }
    public string? FProvinceName { get; set; }
    public string? TStorageCode { get; set; }
    public string? TProvinceName { get; set; }
    public DateTime? InvStartDate { get; set; }
    public DateTime? ExpectedDlvEndDate { get; set; }
    public DateTime? InvEndDate { get; set; }
    public int ExpectedDays { get; set; }
    public int DelayDate { get; set; }
    public decimal TransportCost { get; set; }
    public decimal DelayPenaty { get; set; }
    public decimal PriceCar { get; set; }
    public decimal InsuranceCost { get; set; }
    public string? TranspReqType { get; set; }
    public string? InsuranceContractNo { get; set; }
    public string? StandardRemark { get; set; }
    public string? FProvinceRemark { get; set; }
    public string? Remark { get; set; }
}

public class PmtTransportInsCreateReq
{
    public string? TransportInsNo { get; set; }
    public string PmtMonth { get; set; } = "";
    public string? PmtMonthView { get; set; }
    public decimal VAT { get; set; } = 8m;
    public string? Remark { get; set; }
    public List<PmtTransportInsDtlInput> Details { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Pmt_TransportIns (nullable chống wipe khi partial PUT).</summary>
public class PmtTransportInsUpdateReq
{
    public string? PmtMonth { get; set; }
    public string? PmtMonthView { get; set; }
    public decimal? VAT { get; set; }
    public string? Remark { get; set; }
    public string? FilePath { get; set; }
    public List<PmtTransportInsDtlInput>? Details { get; set; }
}

public interface IPmtTransportInsService
{
    Task<PagedResult<PmtTransportIns>> SearchAsync(PmtTransportInsSearchFilter filter);
    Task<PmtTransportIns?> GetByIdAsync(int id);
    Task<PmtTransportIns?> GetByNoAsync(string transportInsNo);
    Task<string> GetSeqAsync();
    Task<PmtTransportIns> CreateHQAsync(PmtTransportInsCreateReq req, string user);
    Task<PmtTransportIns> UpdateHQAsync(string transportInsNo, PmtTransportInsUpdateReq req, string user);
    Task<PmtTransportIns> Approve1HQAsync(string transportInsNo, string user);
    Task<PmtTransportIns> Approve2HQAsync(string transportInsNo, string user);
    Task<PmtTransportIns> TCMSApproveAndSignHQAsync(string transportInsNo, string? filePath, string user);
    Task<PmtTransportIns> HTVApproveAndSignHQAsync(string transportInsNo, string? filePath, string user);
    Task<PmtTransportIns> CancelHQAsync(string transportInsNo, string user);
    Task DeleteHQAsync(string transportInsNo);
    Task<byte[]> ExportExcelAsync(PmtTransportInsSearchFilter filter);
}

public class PmtTransportInsService(AppDbContext db) : IPmtTransportInsService
{
    static PmtTransportInsService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<PmtTransportIns>> SearchAsync(PmtTransportInsSearchFilter f)
    {
        var q = db.PmtTransportIns.AsNoTracking().Include(x => x.Details).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.TransportInsNo))
        {
            var k = f.TransportInsNo.Trim();
            q = q.Where(x => x.TransportInsNo == k);
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var v = f.VIN.Trim().ToUpperInvariant();
            q = q.Where(x => x.Details.Any(d => d.VIN == v));
        }
        if (f.CreateDateTimeFrom.HasValue)
            q = q.Where(x => x.CreateDateTime >= f.CreateDateTimeFrom.Value.Date);
        if (f.CreateDateTimeTo.HasValue)
            q = q.Where(x => x.CreateDateTime <= f.CreateDateTimeTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.PmtMonth))
        {
            var m = f.PmtMonth.Trim();
            q = q.Where(x => x.PmtMonth == m);
        }
        if (!string.IsNullOrWhiteSpace(f.TransportInsStatus) && !f.TransportInsStatus.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            var st = f.TransportInsStatus.Trim();
            q = q.Where(x => x.TransportInsStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.HTVSignStatus) && !f.HTVSignStatus.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            var st = f.HTVSignStatus.Trim();
            q = q.Where(x => x.HTVSignStatus == st);
        }
        if (!string.IsNullOrWhiteSpace(f.TCMSSignStatus) && !f.TCMSSignStatus.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            var st = f.TCMSSignStatus.Trim();
            q = q.Where(x => x.TCMSSignStatus == st);
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<PmtTransportIns>(items, total, pageIndex, pageSize);
    }

    public Task<PmtTransportIns?> GetByIdAsync(int id)
        => db.PmtTransportIns.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<PmtTransportIns?> GetByNoAsync(string transportInsNo)
    {
        var key = transportInsNo.Trim();
        return db.PmtTransportIns.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportInsNo == key);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}BHVC";
        var existing = await db.PmtTransportIns.AsNoTracking()
            .Where(x => EF.Functions.Like(x.TransportInsNo, $"{prefix}%"))
            .Select(x => x.TransportInsNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    private async Task<List<PmtTransportInsDetail>> BuildDetailsAsync(string no, List<PmtTransportInsDtlInput> inputs, DateTime now, string user)
    {
        if (inputs == null || inputs.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_Save_Input_Pmt_TransportInsDetailTblInvalid", "Danh sách chi tiết Pmt_TransportInsDetail không được rỗng.");

        var seenVins = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var list = new List<PmtTransportInsDetail>();
        foreach (var item in inputs)
        {
            var vin = (item.VIN ?? "").Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(vin) || !seenVins.Add(vin))
                throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_Save_Input_Pmt_TransportInsDetailTblInvalid", $"VIN '{vin}' rỗng hoặc bị trùng lặp.");
            if (item.TransportCost < 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_Save_InvalidTransportCost", $"Phí vận chuyển (TransportCost) không được âm (VIN '{vin}').");
            if (item.DelayPenaty < 0)
                throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_Save_DelayPenaty", $"Tiền phạt chậm (DelayPenaty) không được âm (VIN '{vin}').");

            var vinEntity = await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == vin);
            var totalPrice = item.TransportCost + item.InsuranceCost - item.DelayPenaty;

            list.Add(new PmtTransportInsDetail
            {
                TransportInsNo = no,
                VIN = vin,
                DlvMnNo = item.DlvMnNo?.Trim(),
                CarId = item.CarId?.Trim(),
                ModelCode = vinEntity?.ModelCode,
                SpecCode = vinEntity?.SpecCode,
                EngineNo = vinEntity?.EngineNo,
                FStorageCode = item.FStorageCode?.Trim() ?? vinEntity?.StorageCodeInit,
                FProvinceName = item.FProvinceName?.Trim(),
                TStorageCode = item.TStorageCode?.Trim() ?? vinEntity?.StorageCodeCurrent,
                TProvinceName = item.TProvinceName?.Trim(),
                InvStartDate = item.InvStartDate,
                ExpectedDlvEndDate = item.ExpectedDlvEndDate,
                InvEndDate = item.InvEndDate,
                ExpectedDays = item.ExpectedDays,
                DelayDate = item.DelayDate,
                TransportCost = item.TransportCost,
                DelayPenaty = item.DelayPenaty,
                PriceCar = item.PriceCar,
                InsuranceCost = item.InsuranceCost,
                TotalPrice = totalPrice,
                TranspReqType = item.TranspReqType?.Trim() ?? StoTranspReqConst.TranspReqType.CarTransport,
                InsuranceContractNo = item.InsuranceContractNo?.Trim(),
                StandardRemark = item.StandardRemark?.Trim(),
                FProvinceRemark = item.FProvinceRemark?.Trim(),
                Remark = item.Remark?.Trim(),
                TrasportInsDtlStatus = PmtTransportInsConst.Status.Pending,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
        return list;
    }

    public async Task<PmtTransportIns> CreateHQAsync(PmtTransportInsCreateReq req, string user)
    {
        if (req == null || string.IsNullOrWhiteSpace(req.TransportInsNo))
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_Save_HQ", "Số chứng từ thanh toán bảo hiểm VC (TransportInsNo) không được rỗng.");

        var no = req.TransportInsNo.Trim();
        if (await db.PmtTransportIns.AnyAsync(x => x.TransportInsNo == no))
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoExist", $"Số chứng từ '{no}' đã tồn tại.", 409);

        var now = DateTime.UtcNow;
        var details = await BuildDetailsAsync(no, req.Details, now, user);
        var vatRate = req.VAT >= 0 ? req.VAT : 8m;
        var totalAmt = details.Sum(d => d.TotalPrice);
        var vatAmt = Math.Round(totalAmt * (vatRate / 100m), 0);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var pmtMonth = string.IsNullOrWhiteSpace(req.PmtMonth) ? DateTime.Now.ToString("yyyy-MM") : req.PmtMonth.Trim();
            var entity = new PmtTransportIns
            {
                TransportInsNo = no,
                PmtMonth = pmtMonth,
                PmtMonthView = string.IsNullOrWhiteSpace(req.PmtMonthView) ? pmtMonth : req.PmtMonthView.Trim(),
                CreateDateTime = now,
                CreatedBy = user,
                TotalAmount = totalAmt,
                VAT = vatRate,
                UnitPriceVAT = vatAmt,
                TotalAmountVAT = totalAmt + vatAmt,
                HTVSignStatus = PmtTransportInsConst.SignStatus.Pending,
                TCMSSignStatus = PmtTransportInsConst.SignStatus.Pending,
                TransportInsStatus = PmtTransportInsConst.Status.Pending,
                Remark = req.Remark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user,
                Details = details
            };
            db.PmtTransportIns.Add(entity);
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (await GetByNoAsync(no))!;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<PmtTransportIns> UpdateHQAsync(string transportInsNo, PmtTransportInsUpdateReq req, string user)
    {
        var key = transportInsNo.Trim();
        var entity = await db.PmtTransportIns.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportInsNo == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoNotFound", $"Không tìm thấy chứng từ '{key}'.", 404);
        if (entity.TransportInsStatus != PmtTransportInsConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_StatusNotMatched", $"Chỉ được sửa chứng từ ở trạng thái P (hiện tại '{entity.TransportInsStatus}').", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            if (req.PmtMonth != null) entity.PmtMonth = req.PmtMonth.Trim();
            if (req.PmtMonthView != null) entity.PmtMonthView = req.PmtMonthView.Trim();
            if (req.VAT.HasValue && req.VAT.Value >= 0) entity.VAT = req.VAT.Value;
            if (req.Remark != null) entity.Remark = req.Remark.Trim();
            if (req.FilePath != null) entity.FilePath = req.FilePath.Trim();

            if (req.Details != null)
            {
                var newDtls = await BuildDetailsAsync(key, req.Details, now, user);
                db.PmtTransportInsDetails.RemoveRange(entity.Details);
                entity.Details = newDtls;
                entity.TotalAmount = newDtls.Sum(d => d.TotalPrice);
                entity.UnitPriceVAT = Math.Round(entity.TotalAmount * (entity.VAT / 100m), 0);
                entity.TotalAmountVAT = entity.TotalAmount + entity.UnitPriceVAT;
            }
            else if (req.VAT.HasValue)
            {
                entity.UnitPriceVAT = Math.Round(entity.TotalAmount * (entity.VAT / 100m), 0);
                entity.TotalAmountVAT = entity.TotalAmount + entity.UnitPriceVAT;
            }

            entity.LogLUDateTime = now;
            entity.LogLUBy = user;
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return (await GetByNoAsync(key))!;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task<PmtTransportIns> Approve1HQAsync(string transportInsNo, string user)
    {
        var key = transportInsNo.Trim();
        var e = await db.PmtTransportIns.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportInsNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoNotFound", $"Không tìm thấy chứng từ '{key}'.", 404);
        if (e.TransportInsStatus != PmtTransportInsConst.Status.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_StatusNotMatched", $"Chỉ được duyệt C1 chứng từ ở trạng thái P.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.TransportInsStatus = PmtTransportInsConst.Status.Approved1;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            foreach (var d in e.Details) { d.TrasportInsDtlStatus = PmtTransportInsConst.Status.Approved1; d.LogLUDateTime = now; d.LogLUBy = user; }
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

    public async Task<PmtTransportIns> Approve2HQAsync(string transportInsNo, string user)
    {
        var key = transportInsNo.Trim();
        var e = await db.PmtTransportIns.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportInsNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoNotFound", $"Không tìm thấy chứng từ '{key}'.", 404);
        if (e.TransportInsStatus != PmtTransportInsConst.Status.Approved1)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_StatusNotMatched", $"Chứng từ '{key}' phải ở trạng thái A1 để duyệt C2.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.TransportInsStatus = PmtTransportInsConst.Status.Approved2;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            foreach (var d in e.Details) { d.TrasportInsDtlStatus = PmtTransportInsConst.Status.Approved2; d.LogLUDateTime = now; d.LogLUBy = user; }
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

    public async Task<PmtTransportIns> TCMSApproveAndSignHQAsync(string transportInsNo, string? filePath, string user)
    {
        var key = transportInsNo.Trim();
        var e = await db.PmtTransportIns.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportInsNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoNotFound", $"Không tìm thấy chứng từ '{key}'.", 404);
        if (e.TransportInsStatus != PmtTransportInsConst.Status.Approved2 || e.TCMSSignStatus != PmtTransportInsConst.SignStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_StatusNotMatched", $"Chứng từ '{key}' phải ở trạng thái A2 và TCMS chờ ký (P).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.TCMSSignStatus = PmtTransportInsConst.SignStatus.Approved;
            e.TCMSSignDTime = now;
            if (!string.IsNullOrWhiteSpace(filePath)) e.FilePath = filePath.Trim();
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

    public async Task<PmtTransportIns> HTVApproveAndSignHQAsync(string transportInsNo, string? filePath, string user)
    {
        var key = transportInsNo.Trim();
        var e = await db.PmtTransportIns.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportInsNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoNotFound", $"Không tìm thấy chứng từ '{key}'.", 404);
        if (e.TransportInsStatus != PmtTransportInsConst.Status.Approved2
            || e.TCMSSignStatus != PmtTransportInsConst.SignStatus.Approved
            || e.HTVSignStatus != PmtTransportInsConst.SignStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_StatusNotMatched", $"TCMS phải ký trước khi HTV ký duyệt hoàn tất (F).", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.HTVSignStatus = PmtTransportInsConst.SignStatus.Approved;
            e.HTVSignDTime = now;
            e.TransportInsStatus = PmtTransportInsConst.Status.Finished;
            if (!string.IsNullOrWhiteSpace(filePath)) e.FilePath = filePath.Trim();
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            foreach (var d in e.Details) { d.TrasportInsDtlStatus = PmtTransportInsConst.Status.Finished; d.LogLUDateTime = now; d.LogLUBy = user; }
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

    public async Task<PmtTransportIns> CancelHQAsync(string transportInsNo, string user)
    {
        var key = transportInsNo.Trim();
        var e = await db.PmtTransportIns.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportInsNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoNotFound", $"Không tìm thấy chứng từ '{key}'.", 404);
        if (e.TransportInsStatus != PmtTransportInsConst.Status.Pending
            || e.HTVSignStatus != PmtTransportInsConst.SignStatus.Pending
            || e.TCMSSignStatus != PmtTransportInsConst.SignStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_StatusNotMatched", $"Chỉ được hủy chứng từ khi cả 3 trạng thái đang ở P.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var now = DateTime.UtcNow;
            e.TransportInsStatus = PmtTransportInsConst.Status.Cancel;
            e.HTVSignStatus = PmtTransportInsConst.SignStatus.Cancel;
            e.TCMSSignStatus = PmtTransportInsConst.SignStatus.Cancel;
            e.LogLUDateTime = now;
            e.LogLUBy = user;
            foreach (var d in e.Details) { d.TrasportInsDtlStatus = PmtTransportInsConst.Status.Cancel; d.LogLUDateTime = now; d.LogLUBy = user; }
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

    public async Task DeleteHQAsync(string transportInsNo)
    {
        var key = transportInsNo.Trim();
        var e = await db.PmtTransportIns.Include(x => x.Details).FirstOrDefaultAsync(x => x.TransportInsNo == key);
        if (e == null)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_InsuranceNoNotFound", $"Không tìm thấy chứng từ '{key}'.", 404);
        if (e.TransportInsStatus != PmtTransportInsConst.Status.Pending && e.TransportInsStatus != PmtTransportInsConst.Status.Cancel)
            throw new CarDomainException("ErridNDMSSales.Pmt_TransportIns_CheckDB_StatusNotMatched", $"Chỉ được xóa chứng từ ở trạng thái P hoặc C.", 409);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            db.PmtTransportIns.Remove(e);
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

    public async Task<byte[]> ExportExcelAsync(PmtTransportInsSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Pmt_TransportIns");
        var headers = new[] { "Số TT BHVC", "Tháng TT", "Trạng thái", "HTV ký", "TCMS ký", "Tổng trước VAT", "VAT", "Tổng sau VAT", "VIN", "Phí VC", "Phí BH", "Phạt chậm", "Tổng dòng" };
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int row = 2;
        foreach (var item in res.Items)
        {
            foreach (var d in item.Details)
            {
                ws.Cells[row, 1].Value = item.TransportInsNo;
                ws.Cells[row, 2].Value = item.PmtMonth;
                ws.Cells[row, 3].Value = item.TransportInsStatus;
                ws.Cells[row, 4].Value = item.HTVSignStatus;
                ws.Cells[row, 5].Value = item.TCMSSignStatus;
                ws.Cells[row, 6].Value = item.TotalAmount;
                ws.Cells[row, 7].Value = item.UnitPriceVAT;
                ws.Cells[row, 8].Value = item.TotalAmountVAT;
                ws.Cells[row, 9].Value = d.VIN;
                ws.Cells[row, 10].Value = d.TransportCost;
                ws.Cells[row, 11].Value = d.InsuranceCost;
                ws.Cells[row, 12].Value = d.DelayPenaty;
                ws.Cells[row, 13].Value = d.TotalPrice;
                row++;
            }
        }
        return pkg.GetAsByteArray();
    }
}
