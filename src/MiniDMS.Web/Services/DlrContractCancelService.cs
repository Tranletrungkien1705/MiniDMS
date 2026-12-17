using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Dlr_ContractCancel — port 1:1 DlrContractCancelController.Search.</summary>
public class DlrContractCancelSearchFilter
{
    public string? DealerCode { get; set; } // IN (comma-separated)
    public string? ContractCNo { get; set; } // LIKE
    public string? CtrCarId { get; set; } // LIKE
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? ApprovedDateFrom { get; set; }
    public DateTime? ApprovedDateTo { get; set; }
    public string? DlrContractNo { get; set; } // LIKE
    public string? DlrContractNoUser { get; set; } // LIKE
    public string? ModelCode { get; set; } // LIKE
    public string? ContractUpdateType { get; set; } // == CtrCTDNo
    public string? CustomerCode { get; set; } // LIKE
    public string? SMCode { get; set; } // ==
    public string? IDCardNo { get; set; } // LIKE
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlrContractCancelCarInput
{
    public string DlrContractNo { get; set; } = "";
    public string CtrCarId { get; set; } = "";
    public string CtrCTDNo { get; set; } = "";
    public string? CtrCType { get; set; }
    public string? ModelCode { get; set; }
    public string? ModelName { get; set; }
    public string? SpecCode { get; set; }
    public string? SpecDescription { get; set; }
    public string? ColorCode { get; set; }
    public string? TenMauTV { get; set; }
    public string? TenMauTA { get; set; }
    public string? mcctd_CtrCTDName { get; set; }
    public DateTime? DlvExpectedDate { get; set; }
    public string? Remark { get; set; }
    public string? CustomerCode { get; set; }
    public string? CustomerFullName { get; set; }
    public string? CustomerPhoneNo { get; set; }
    public string? CustomerIDCardNo { get; set; }
    public string? SMCode { get; set; }
    public string? MSM_SMName { get; set; }
}

public class DlrContractCancelCreateReq
{
    public string? ContractCNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string? Remark { get; set; }
    public string? md_HTCStaffInCharge { get; set; }
    public string? ma_AreaCode { get; set; }
    public string? ma_AreaName { get; set; }
    public List<DlrContractCancelCarInput> Cars { get; set; } = [];
}

public interface IDlrContractCancelService
{
    Task<PagedResult<DlrContractCancel>> SearchAsync(DlrContractCancelSearchFilter filter);
    Task<DlrContractCancel?> GetByIdAsync(int id);
    Task<DlrContractCancel?> GetByContractCNoAsync(string contractCNo);
    Task<string> GetSeqAsync();
    Task<DlrContractCancel> CreateDLAsync(DlrContractCancelCreateReq req, string user);
    Task<byte[]> ExportExcelAsync(DlrContractCancelSearchFilter filter);
}

public class DlrContractCancelService(AppDbContext db) : IDlrContractCancelService
{
    static DlrContractCancelService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<DlrContractCancel>> SearchAsync(DlrContractCancelSearchFilter f)
    {
        var q = db.DlrContractCancels.AsNoTracking()
            .Include(x => x.Cars)
            .Include(x => x.Details)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var codes = f.DealerCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (codes.Length > 0) q = q.Where(x => codes.Contains(x.DealerCode));
        }
        if (!string.IsNullOrWhiteSpace(f.ContractCNo))
        {
            var pat = $"%{f.ContractCNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.ContractCNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.CtrCarId))
        {
            var pat = $"%{f.CtrCarId.Trim()}%";
            q = q.Where(x => x.Cars.Any(c => EF.Functions.Like(c.CtrCarId, pat)));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.ApprovedDateFrom.HasValue)
            q = q.Where(x => x.ApprovedDate.HasValue && x.ApprovedDate.Value >= f.ApprovedDateFrom.Value.Date);
        if (f.ApprovedDateTo.HasValue)
            q = q.Where(x => x.ApprovedDate.HasValue && x.ApprovedDate.Value <= f.ApprovedDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (!string.IsNullOrWhiteSpace(f.DlrContractNo))
        {
            var pat = $"%{f.DlrContractNo.Trim()}%";
            q = q.Where(x => x.Cars.Any(c => EF.Functions.Like(c.DlrContractNo, pat))
                || x.Details.Any(d => EF.Functions.Like(d.DlrContractNo, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.DlrContractNoUser))
        {
            var pat = $"%{f.DlrContractNoUser.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.DC_DlrContractNoUser != null && EF.Functions.Like(d.DC_DlrContractNoUser, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var pat = $"%{f.ModelCode.Trim()}%";
            q = q.Where(x => x.Cars.Any(c => c.ModelCode != null && EF.Functions.Like(c.ModelCode, pat))
                || x.Details.Any(d => d.ModelCode != null && EF.Functions.Like(d.ModelCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.ContractUpdateType))
        {
            var k = f.ContractUpdateType.Trim();
            q = q.Where(x => x.Cars.Any(c => c.CtrCTDNo == k));
        }
        if (!string.IsNullOrWhiteSpace(f.CustomerCode))
        {
            var pat = $"%{f.CustomerCode.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.DDC_CustomerCode != null && EF.Functions.Like(d.DDC_CustomerCode, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.SMCode))
        {
            var k = f.SMCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.SMCode == k));
        }
        if (!string.IsNullOrWhiteSpace(f.IDCardNo))
        {
            var pat = $"%{f.IDCardNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => d.DDC_IDCardNo != null && EF.Functions.Like(d.DDC_IDCardNo, pat)));
        }

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<DlrContractCancel>(items, total, pageIndex, pageSize);
    }

    public Task<DlrContractCancel?> GetByIdAsync(int id)
        => db.DlrContractCancels.AsNoTracking()
            .Include(x => x.Cars)
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.Id == id);

    public Task<DlrContractCancel?> GetByContractCNoAsync(string contractCNo)
    {
        if (string.IsNullOrWhiteSpace(contractCNo))
            throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_GetByContractCNo_ContractCNoIsEmpty", "Số đề nghị hủy (ContractCNo) không được rỗng.");
        var key = contractCNo.Trim();
        return db.DlrContractCancels.AsNoTracking()
            .Include(x => x.Cars)
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.ContractCNo == key);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}DNH";
        var existing = await db.DlrContractCancels.AsNoTracking()
            .Where(x => EF.Functions.Like(x.ContractCNo, $"{prefix}%"))
            .Select(x => x.ContractCNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<DlrContractCancel> CreateDLAsync(DlrContractCancelCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_InvalidInput", "Dữ liệu đầu vào Dlr_ContractCancel không hợp lệ.");

        var contractCNo = (req.ContractCNo ?? "").Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();

        if (string.IsNullOrWhiteSpace(contractCNo))
            throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_InvalidContractCNo", "Số đề nghị hủy (ContractCNo) không được rỗng.");

        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_InvalidInput", "Mã đại lý (DealerCode) không được rỗng.");

        if (req.Cars == null || req.Cars.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_Input_ContractCancelCarTblInvalid", "Danh sách xe hủy (Dlr_ContractCancelCar) không được rỗng.");

        var existing = await db.DlrContractCancels
            .Include(x => x.Cars)
            .Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.ContractCNo == contractCNo);

        if (existing != null && string.Equals(existing.ContractCancelStatus, DlrContractCancelConst.Status.Approved, StringComparison.OrdinalIgnoreCase))
            throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_InvalidContractCancelStatus", $"Đề nghị hủy '{contractCNo}' đã ở trạng thái A (duyệt), không thể tạo/sửa lại.", 409);

        var now = DateTime.UtcNow;
        var seenCtrCarIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var cars = new List<DlrContractCancelCar>();
            var rawDtlRows = new List<(DlrContractCancelCarInput Input, DlsDeal? Deal, string? Remark)>();

            foreach (var c in req.Cars)
            {
                var dlrContractNo = (c.DlrContractNo ?? "").Trim();
                var ctrCarId = (c.CtrCarId ?? "").Trim();
                var ctrCtdNo = (c.CtrCTDNo ?? "").Trim();
                var ctrCType = (c.CtrCType ?? "").Trim();
                var remark = c.Remark?.Trim();

                if (string.IsNullOrWhiteSpace(dlrContractNo))
                    throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_InvalidInput", "Số hợp đồng bán lẻ (DlrContractNo) không được rỗng.");
                if (string.IsNullOrWhiteSpace(ctrCarId))
                    throw new CarDomainException("ErridNDMSSales.DlrContractCancel_CreateOS_Input_CtrCarIdIsEmpty", "Id xe hợp đồng (CtrCarId) không được rỗng.");
                if (string.IsNullOrWhiteSpace(ctrCtdNo))
                    throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_InvalidCtrCTDNo", $"Mã lý do hủy (CtrCTDNo) cho xe '{ctrCarId}' không được rỗng.");
                if (string.Equals(ctrCType, DlrContractCancelConst.CancelReasonType.Other, StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(remark))
                    throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_RemarkInvalid", $"Lý do hủy '{DlrContractCancelConst.CancelReasonType.Other}' bắt buộc nhập ghi chú hủy (Remark).");
                if (!seenCtrCarIds.Add(ctrCarId))
                    throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_Save_Input_ContractCancelCarTblInvalid", $"Trùng lặp CtrCarId '{ctrCarId}' trong đề nghị hủy.");

                // Nếu có giao dịch bán lẻ tương ứng trong DB: kiểm tra khác đại lý
                var deal = await db.DlsDeals.FirstOrDefaultAsync(d => d.DealNo == dlrContractNo);
                if (deal != null && !string.Equals(deal.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase))
                    throw new CarDomainException("ErridNDMSSales.Dlr_ContractCancel_CreateOS_ContractBelongToAnotherDealer", $"Hợp đồng '{dlrContractNo}' thuộc đại lý '{deal.DealerCode}', không khớp '{dealerCode}'.");

                cars.Add(new DlrContractCancelCar
                {
                    ContractCNo = contractCNo,
                    DlrContractNo = dlrContractNo,
                    CtrCarId = ctrCarId,
                    CtrCTDNo = ctrCtdNo,
                    CtrCType = string.IsNullOrWhiteSpace(ctrCType) ? null : ctrCType,
                    ModelCode = c.ModelCode?.Trim(),
                    ModelName = c.ModelName?.Trim(),
                    mcm_ModelName = c.ModelName?.Trim(),
                    SpecCode = c.SpecCode?.Trim(),
                    SpecDescription = c.SpecDescription?.Trim(),
                    mcs_SpecDescription = c.SpecDescription?.Trim(),
                    ColorCode = c.ColorCode?.Trim(),
                    TenMauTV = c.TenMauTV?.Trim(),
                    mcc_ColorName = c.TenMauTV?.Trim(),
                    TenMauTA = c.TenMauTA?.Trim(),
                    mcc_ColorNameEN = c.TenMauTA?.Trim(),
                    mcctd_CtrCTDName = c.mcctd_CtrCTDName?.Trim(),
                    DlvExpectedDate = c.DlvExpectedDate,
                    Remark = remark,
                    LogLUDateTime = now,
                    LogLUBy = user
                });

                rawDtlRows.Add((c, deal, remark));
            }

            // Gom nhóm DlrContractCancelDtl theo (ContractCNo, DlrContractNo, SpecCode, ModelCode, ColorCode) khớp DealerRetail.cs:11794-11827
            var dtls = rawDtlRows
                .GroupBy(r => new
                {
                    DlrContractNo = r.Input.DlrContractNo.Trim(),
                    SpecCode = r.Input.SpecCode?.Trim() ?? "",
                    ModelCode = r.Input.ModelCode?.Trim() ?? "",
                    ColorCode = r.Input.ColorCode?.Trim() ?? ""
                })
                .Select(g =>
                {
                    var first = g.First();
                    var c = first.Input;
                    var deal = first.Deal;
                    var qty = g.Count();
                    return new DlrContractCancelDtl
                    {
                        ContractCNo = contractCNo,
                        DlrContractNo = g.Key.DlrContractNo,
                        DC_DlrContractNoUser = g.Key.DlrContractNo,
                        DC_CreatedDate = deal?.CreatedDate ?? now,
                        ModelCode = string.IsNullOrEmpty(g.Key.ModelCode) ? null : g.Key.ModelCode,
                        MCM_ModelName = c.ModelName?.Trim(),
                        SpecCode = string.IsNullOrEmpty(g.Key.SpecCode) ? null : g.Key.SpecCode,
                        MCS_SpecDescription = c.SpecDescription?.Trim(),
                        ColorCode = string.IsNullOrEmpty(g.Key.ColorCode) ? null : g.Key.ColorCode,
                        MCC_ColorName = c.TenMauTV?.Trim(),
                        QtyRemain = qty,
                        Qty = qty,
                        ContractUpdateType = c.CtrCTDNo.Trim(),
                        Remark = first.Remark,
                        DDC_CustomerCode = c.CustomerCode?.Trim() ?? deal?.CustomerCodeBuyer,
                        DDC_FullName = c.CustomerFullName?.Trim() ?? deal?.BuyerName,
                        DDC_PhoneNo = c.CustomerPhoneNo?.Trim() ?? deal?.BuyerPhone,
                        DDC_IDCardNo = c.CustomerIDCardNo?.Trim(),
                        SMCode = c.SMCode?.Trim(),
                        MSM_SMName = c.MSM_SMName?.Trim(),
                        DLVEXPECTEDDATE = c.DlvExpectedDate,
                        ma_AreaName = req.ma_AreaName?.Trim(),
                        md_HTCStaffInCharge = req.md_HTCStaffInCharge?.Trim()
                    };
                })
                .ToList();

            if (existing != null)
            {
                db.DlrContractCancelCars.RemoveRange(existing.Cars);
                db.DlrContractCancelDtls.RemoveRange(existing.Details);
                existing.DealerCode = dealerCode;
                existing.DealerName = req.DealerName?.Trim() ?? existing.DealerName;
                existing.Remark = req.Remark?.Trim();
                existing.md_HTCStaffInCharge = req.md_HTCStaffInCharge?.Trim() ?? existing.md_HTCStaffInCharge;
                existing.ma_AreaCode = req.ma_AreaCode?.Trim() ?? existing.ma_AreaCode;
                existing.ma_AreaName = req.ma_AreaName?.Trim() ?? existing.ma_AreaName;
                existing.ContractCancelStatus = DlrContractCancelConst.Status.Approved;
                existing.ApprovedDate = now;
                existing.ApprovedBy = user;
                existing.LogLUDateTime = now;
                existing.LogLUBy = user;
                existing.Cars = cars;
                existing.Details = dtls;
            }
            else
            {
                var entity = new DlrContractCancel
                {
                    ContractCNo = contractCNo,
                    DealerCode = dealerCode,
                    DealerName = req.DealerName?.Trim(),
                    CreatedDate = now,
                    CreatedBy = user,
                    ApprovedDate = now,
                    ApprovedBy = user,
                    ContractCancelStatus = DlrContractCancelConst.Status.Approved, // auto-approve theo Dlr_ContractCancel_CreateX
                    Remark = req.Remark?.Trim(),
                    md_HTCStaffInCharge = req.md_HTCStaffInCharge?.Trim(),
                    ma_AreaCode = req.ma_AreaCode?.Trim(),
                    ma_AreaName = req.ma_AreaName?.Trim(),
                    LogLUDateTime = now,
                    LogLUBy = user,
                    Cars = cars,
                    Details = dtls
                };
                db.DlrContractCancels.Add(entity);
            }

            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }

        return (await GetByContractCNoAsync(contractCNo))!;
    }

    public async Task<byte[]> ExportExcelAsync(DlrContractCancelSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Dlr_ContractCancel");
        var headers = new[] { "Số ĐN hủy", "Mã ĐL", "Tên ĐL", "Trạng thái", "Ngày tạo", "Ngày duyệt", "Số HĐBL", "CtrCarId", "Model", "Lý do hủy", "Ghi chú" };
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int row = 2;
        foreach (var item in res.Items)
        {
            if (item.Cars.Count == 0)
            {
                ws.Cells[row, 1].Value = item.ContractCNo;
                ws.Cells[row, 2].Value = item.DealerCode;
                ws.Cells[row, 3].Value = item.DealerName;
                ws.Cells[row, 4].Value = item.ContractCancelStatus;
                ws.Cells[row, 5].Value = item.CreatedDate.ToString("yyyy-MM-dd");
                ws.Cells[row, 6].Value = item.ApprovedDate?.ToString("yyyy-MM-dd");
                ws.Cells[row, 11].Value = item.Remark;
                row++;
                continue;
            }
            foreach (var c in item.Cars)
            {
                ws.Cells[row, 1].Value = item.ContractCNo;
                ws.Cells[row, 2].Value = item.DealerCode;
                ws.Cells[row, 3].Value = item.DealerName;
                ws.Cells[row, 4].Value = item.ContractCancelStatus;
                ws.Cells[row, 5].Value = item.CreatedDate.ToString("yyyy-MM-dd");
                ws.Cells[row, 6].Value = item.ApprovedDate?.ToString("yyyy-MM-dd");
                ws.Cells[row, 7].Value = c.DlrContractNo;
                ws.Cells[row, 8].Value = c.CtrCarId;
                ws.Cells[row, 9].Value = c.ModelCode;
                ws.Cells[row, 10].Value = c.CtrCTDNo;
                ws.Cells[row, 11].Value = c.Remark ?? item.Remark;
                row++;
            }
        }
        return pkg.GetAsByteArray();
    }
}
