using Microsoft.EntityFrameworkCore;
using MiniDMS.Controllers;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Mst_SalesMan — port 1:1 MstSalesManController.SearchHQ/DL.</summary>
public class MstSalesManSearchFilter
{
    public string? SMCode { get; set; }
    public string? SMHyundaiCode { get; set; }
    public string? DealerCode { get; set; }
    public string? SMName { get; set; }
    public string? IdentityCardNo { get; set; }
    public string? SMPhoneNo { get; set; }
    public string? DepartmentCode { get; set; }
    public string? SMType { get; set; }
    public string? SMStatus { get; set; }
    public string? FlagActive { get; set; }
    public DateTime? SMStartDateFrom { get; set; }
    public DateTime? SMStartDateTo { get; set; }
    public DateTime? SMEndDateFrom { get; set; }
    public DateTime? SMEndDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class MstSalesManCertificateInputItem
{
    public string? SMCerNo { get; set; }
    public string CertificateCode { get; set; } = "";
    public string? CertificateName { get; set; }
    public DateTime? EffStartCertificate { get; set; }
    public DateTime? EffEndCertificate { get; set; }
    public string? Remark { get; set; }
}

public class MstSalesManCreateReq
{
    public string? SMCode { get; set; }
    public string? SMHyundaiCode { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string SMName { get; set; } = "";
    public string SMGender { get; set; } = MstSalesManConst.Gender.Nam;
    public DateTime? SMDateOfBirth { get; set; }
    public string? SMPhoneNo { get; set; }
    public string? SMEmail { get; set; }
    public string IdentityCardNo { get; set; } = "";
    public string? SMAddress { get; set; }
    public string? ProvinceCode { get; set; }
    public string? ProvinceName { get; set; }
    public string? QualificationCode { get; set; }
    public string? QualificationName { get; set; }
    public string? SMSpecialized { get; set; }
    public string? SMYearExperence { get; set; }
    public DateTime? SMStartDate { get; set; } = DateTime.Today;
    public string DepartmentCode { get; set; } = "KD";
    public string? DepartmentName { get; set; }
    public string? SMPosition { get; set; }
    public string? SMPostionCode { get; set; }
    public string? PositionDesc { get; set; }
    public string SMType { get; set; } = MstSalesManConst.SalesManType.TVBH;
    public string? SMTypeName { get; set; }
    public string? CertificateCode { get; set; }
    public string SMStatus { get; set; } = MstSalesManConst.Status.ThuViec;
    public string? WebsiteLink { get; set; }
    public string? FacebookLink { get; set; }
    public string? FanpageLink { get; set; }
    public string? GroupLink { get; set; }
    public string? ZaloLink { get; set; }
    public string? AccountHTA { get; set; }
    public string? DealerSaleCode { get; set; }
    public string? DealerSaleName { get; set; }
    public string? SMDesc { get; set; }
    public List<MstSalesManCertificateInputItem> Certificates { get; set; } = [];
}

/// <summary>DTO cập nhật từng phần Mst_SalesMan (nullable chống wipe cột khi partial PUT / Edit).</summary>
public class MstSalesManUpdateReq
{
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? SMName { get; set; }
    public string? SMGender { get; set; }
    public DateTime? SMDateOfBirth { get; set; }
    public string? SMPhoneNo { get; set; }
    public string? SMEmail { get; set; }
    public string? IdentityCardNo { get; set; }
    public string? SMAddress { get; set; }
    public string? ProvinceCode { get; set; }
    public string? ProvinceName { get; set; }
    public string? QualificationCode { get; set; }
    public string? QualificationName { get; set; }
    public string? SMSpecialized { get; set; }
    public string? SMYearExperence { get; set; }
    public DateTime? SMStartDate { get; set; }
    public string? DepartmentCode { get; set; }
    public string? DepartmentName { get; set; }
    public string? SMPosition { get; set; }
    public string? SMPostionCode { get; set; }
    public string? PositionDesc { get; set; }
    public string? SMType { get; set; }
    public string? SMTypeName { get; set; }
    public string? CertificateCode { get; set; }
    public string? WebsiteLink { get; set; }
    public string? FacebookLink { get; set; }
    public string? FanpageLink { get; set; }
    public string? GroupLink { get; set; }
    public string? ZaloLink { get; set; }
    public string? AccountHTA { get; set; }
    public string? DealerSaleCode { get; set; }
    public string? DealerSaleName { get; set; }
    public string? SMDesc { get; set; }
    public string? QualityRank { get; set; }
    public string? BDHStatus { get; set; }
    public List<MstSalesManCertificateInputItem>? Certificates { get; set; }
}

public class MstSalesManStatusReq
{
    public string SMStatus { get; set; } = MstSalesManConst.Status.ChinhThuc;
    public DateTime? SMStartDate { get; set; }
    public DateTime? SMEndDate { get; set; }
    public string? SMReason { get; set; }
    public string? SMDesc { get; set; }
}

public class MstSalesManCertFilter
{
    public string? SMCode { get; set; }
    public string? DealerCode { get; set; }
    public string? CertificateCode { get; set; }
    public string? KeyWord { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public sealed record MstSalesManHistoryEvent(
    string SMCode,
    string SMName,
    string DealerCode,
    string EventType,
    string EventCode,
    string Detail,
    DateTime EventDate,
    string? Actor);

public sealed record MstSalesManKpiRes(
    string SMCode,
    string SMName,
    string DealerCode,
    string SMStatus,
    string SMStatusLabel,
    int DealCount,
    int ApprovedDealCount,
    decimal TotalRetailSalesValue,
    int TotalCertificates,
    int ExpiredCertificates,
    int ViolationCount,
    int ThiOnlinePassedCount,
    decimal? BestThiOnlineScore,
    List<MstSalesManCertificate> Certificates,
    List<HRSalesManViolate> Violations);

public class MstSalesManBatchImportReq
{
    public List<MstSalesManCreateReq> Items { get; set; } = [];
    public bool SyncToThiOnline { get; set; } = true;
}

public interface IMstSalesManService
{
    Task<(string SMCode, string SMHyundaiCode)> GetSeqAsync(string dealerCode);
    Task<PagedResult<MstSalesMan>> SearchAsync(MstSalesManSearchFilter filter);
    Task<MstSalesMan?> GetByIdAsync(int id);
    Task<MstSalesMan?> GetBySMCodeAsync(string smCode);
    Task<List<MstSalesMan>> GetByIdentityCardNoAsync(string identityCardNo);
    Task<List<MstSalesMan>> GetTVBHActiveAsync(string? dealerCode);
    Task<List<MstSalesMan>> GetTVBHGVDTNBActiveAsync(string? dealerCode);
    Task<PagedResult<MstSalesManCertificate>> SearchCertificatesAsync(MstSalesManCertFilter filter);
    Task<MstSalesManCertificate> UpsertCertificateAsync(string smCode, MstSalesManCertificateInputItem item, string user);
    Task DeleteCertificateAsync(string smCerNo);
    Task<PagedResult<MstSalesManHistoryEvent>> SearchHistoryAsync(MstSalesManSearchFilter filter);
    Task<MstSalesManKpiRes> GetKpiSummaryAsync(string smCode);
    Task<MstSalesMan> CreateDLAsync(MstSalesManCreateReq req, string user);
    Task<MstSalesMan> UpdateDLAsync(string smCode, MstSalesManUpdateReq req, string user);
    Task<MstSalesMan> UpdateStatusDLAsync(string smCode, MstSalesManStatusReq req, string user);
    Task<(int Created, int Updated)> BatchImportAsync(MstSalesManBatchImportReq req, string user);
    Task DeleteAsync(string smCode, string user);
    Task<byte[]> ExportExcelAsync(MstSalesManSearchFilter filter);
    Task<byte[]> ExportCertificatesExcelAsync(MstSalesManCertFilter filter);
    Task<byte[]> ExportHistoryExcelAsync(MstSalesManSearchFilter filter);
    Task<byte[]> ExportTemplateExcelAsync();
}

public class MstSalesManService(AppDbContext db) : IMstSalesManService
{
    static MstSalesManService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<(string SMCode, string SMHyundaiCode)> GetSeqAsync(string dealerCode)
    {
        var dl = string.IsNullOrWhiteSpace(dealerCode) ? "VS058" : dealerCode.Trim().ToUpperInvariant();
        var prefixSm = $"SM-{dl}-";
        var prefixHy = "HTC-TVBH-";
        var existingSm = await db.MstSalesMen.AsNoTracking()
            .Where(x => EF.Functions.Like(x.SMCode, $"{prefixSm}%"))
            .Select(x => x.SMCode).ToListAsync();
        var maxSm = 0;
        foreach (var c in existingSm)
            if (c.Length > prefixSm.Length && int.TryParse(c[prefixSm.Length..], out var n) && n > maxSm) maxSm = n;

        var existingHy = await db.MstSalesMen.AsNoTracking()
            .Where(x => EF.Functions.Like(x.SMHyundaiCode, $"{prefixHy}%"))
            .Select(x => x.SMHyundaiCode).ToListAsync();
        var maxHy = 0;
        foreach (var c in existingHy)
            if (c.Length > prefixHy.Length && int.TryParse(c[prefixHy.Length..], out var n) && n > maxHy) maxHy = n;

        return ($"{prefixSm}{maxSm + 1:D3}", $"{prefixHy}{maxHy + 1:D3}");
    }

    public async Task<PagedResult<MstSalesMan>> SearchAsync(MstSalesManSearchFilter f)
    {
        var q = db.MstSalesMen.AsNoTracking().Include(x => x.Certificates).AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.SMCode))
            q = q.Where(x => EF.Functions.Like(x.SMCode, $"%{f.SMCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.SMHyundaiCode))
            q = q.Where(x => EF.Functions.Like(x.SMHyundaiCode, $"%{f.SMHyundaiCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.SMName))
            q = q.Where(x => EF.Functions.Like(x.SMName, $"%{f.SMName.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.IdentityCardNo))
            q = q.Where(x => EF.Functions.Like(x.IdentityCardNo, $"%{f.IdentityCardNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.SMPhoneNo))
            q = q.Where(x => x.SMPhoneNo != null && EF.Functions.Like(x.SMPhoneNo, $"%{f.SMPhoneNo.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.DepartmentCode))
            q = q.Where(x => EF.Functions.Like(x.DepartmentCode, f.DepartmentCode.Trim()));
        if (!string.IsNullOrWhiteSpace(f.SMType))
            q = q.Where(x => EF.Functions.Like(x.SMType, f.SMType.Trim()));
        if (!string.IsNullOrWhiteSpace(f.SMStatus))
        {
            var statuses = f.SMStatus.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (statuses.Length > 0) q = q.Where(x => statuses.Contains(x.SMStatus));
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
            q = q.Where(x => x.FlagActive == f.FlagActive.Trim());
        if (f.SMStartDateFrom.HasValue)
            q = q.Where(x => x.SMStartDate >= f.SMStartDateFrom.Value.Date);
        if (f.SMStartDateTo.HasValue)
            q = q.Where(x => x.SMStartDate <= f.SMStartDateTo.Value.Date);
        if (f.SMEndDateFrom.HasValue)
            q = q.Where(x => x.SMEndDate >= f.SMEndDateFrom.Value.Date);
        if (f.SMEndDateTo.HasValue)
            q = q.Where(x => x.SMEndDate <= f.SMEndDateTo.Value.Date);

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.LogLUDateTime).ThenBy(x => x.SMCode)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<MstSalesMan>(items, total, idx, size);
    }

    public Task<MstSalesMan?> GetByIdAsync(int id)
        => db.MstSalesMen.Include(x => x.Certificates).FirstOrDefaultAsync(x => x.Id == id);

    public Task<MstSalesMan?> GetBySMCodeAsync(string smCode)
    {
        var key = (smCode ?? "").Trim();
        return db.MstSalesMen.Include(x => x.Certificates)
            .FirstOrDefaultAsync(x => EF.Functions.Like(x.SMCode, key));
    }

    public Task<List<MstSalesMan>> GetByIdentityCardNoAsync(string identityCardNo)
    {
        var key = (identityCardNo ?? "").Trim();
        return db.MstSalesMen.AsNoTracking()
            .Where(x => EF.Functions.Like(x.IdentityCardNo, key))
            .OrderByDescending(x => x.LogLUDateTime)
            .ToListAsync();
    }

    public Task<List<MstSalesMan>> GetTVBHActiveAsync(string? dealerCode)
    {
        var q = db.MstSalesMen.AsNoTracking()
            .Where(x => x.FlagActive == "1" && x.SMStatus != MstSalesManConst.Status.NghiViec && EF.Functions.Like(x.SMType, MstSalesManConst.SalesManType.TVBH));
        if (!string.IsNullOrWhiteSpace(dealerCode))
            q = q.Where(x => EF.Functions.Like(x.DealerCode, dealerCode.Trim()));
        return q.OrderBy(x => x.SMName).ToListAsync();
    }

    public async Task<MstSalesMan> CreateDLAsync(MstSalesManCreateReq req, string user)
    {
        var dealerCode = (req.DealerCode ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.MstSalesManCreateDL_InvalidMaster", "Mã đại lý (DealerCode) không được trống.");
        if (string.IsNullOrWhiteSpace(req.SMName))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMName", "Họ và tên nhân viên (SMName) không được trống.");
        if (string.IsNullOrWhiteSpace(req.IdentityCardNo))
            throw new CarDomainException("ErridNDMSSales.MstSalesManCreateDL_IdentityCardNoNullOrEmpty", "Số CMND/CCCD (IdentityCardNo) không được trống.");

        var smType = string.IsNullOrWhiteSpace(req.SMType) ? MstSalesManConst.SalesManType.TVBH : req.SMType.Trim().ToUpperInvariant();
        if (smType == MstSalesManConst.SalesManType.TVBH && string.IsNullOrWhiteSpace(req.SMEmail))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMEmail", "Loại nhân viên TVBH bắt buộc nhập Email (SMEmail).");

        var smStatus = string.IsNullOrWhiteSpace(req.SMStatus) ? MstSalesManConst.Status.ThuViec : req.SMStatus.Trim();
        if (smStatus is not (MstSalesManConst.Status.ChinhThuc or MstSalesManConst.Status.ThuViec or MstSalesManConst.Status.CongTacVien))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMStatus", $"Trạng thái khởi tạo '{smStatus}' không hợp lệ (1, 2, 3).");

        var (seqCode, seqHy) = await GetSeqAsync(dealerCode);
        var smCode = string.IsNullOrWhiteSpace(req.SMCode) ? seqCode : req.SMCode.Trim().ToUpperInvariant();
        var smHyCode = string.IsNullOrWhiteSpace(req.SMHyundaiCode) ? seqHy : req.SMHyundaiCode.Trim().ToUpperInvariant();

        if (await db.MstSalesMen.AnyAsync(x => EF.Functions.Like(x.SMCode, smCode)))
            throw new CarDomainException("ErridNDMSSales.CommonAppData_MstSalesManExist", $"Mã nhân viên '{smCode}' đã tồn tại.", 409);

        // Nhân sự đang làm việc ở đại lý khác không được tạo trùng SMHyundaiCode / IdentityCardNo hoạt động
        var activeElsewhere = await db.MstSalesMen.AsNoTracking()
            .FirstOrDefaultAsync(x => x.FlagActive == "1" && (EF.Functions.Like(x.IdentityCardNo, req.IdentityCardNo.Trim()) || EF.Functions.Like(x.SMHyundaiCode, smHyCode)));
        if (activeElsewhere != null)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_MstSalesManIsActiveInOtherDealer", $"Nhân viên CCCD '{req.IdentityCardNo}' / mã '{smHyCode}' đang hoạt động tại đại lý '{activeElsewhere.DealerCode}'.", 409);

        var entity = new MstSalesMan
        {
            SMCode = smCode,
            SMHyundaiCode = smHyCode,
            DealerCode = dealerCode,
            DealerName = req.DealerName?.Trim(),
            SMName = req.SMName.Trim(),
            SMGender = string.IsNullOrWhiteSpace(req.SMGender) ? MstSalesManConst.Gender.Nam : req.SMGender.Trim(),
            SMDateOfBirth = req.SMDateOfBirth,
            SMPhoneNo = req.SMPhoneNo?.Trim(),
            SMEmail = req.SMEmail?.Trim(),
            IdentityCardNo = req.IdentityCardNo.Trim(),
            SMAddress = req.SMAddress?.Trim(),
            ProvinceCode = req.ProvinceCode?.Trim(),
            ProvinceName = req.ProvinceName?.Trim(),
            QualificationCode = req.QualificationCode?.Trim(),
            QualificationName = req.QualificationName?.Trim(),
            SMSpecialized = req.SMSpecialized?.Trim(),
            SMYearExperence = req.SMYearExperence?.Trim(),
            SMStartDate = req.SMStartDate ?? DateTime.Today,
            DepartmentCode = string.IsNullOrWhiteSpace(req.DepartmentCode) ? "KD" : req.DepartmentCode.Trim().ToUpperInvariant(),
            DepartmentName = req.DepartmentName?.Trim(),
            SMPosition = req.SMPosition?.Trim(),
            SMPostionCode = req.SMPostionCode?.Trim(),
            PositionDesc = req.PositionDesc?.Trim(),
            SMType = smType,
            SMTypeName = req.SMTypeName?.Trim(),
            CertificateCode = req.CertificateCode?.Trim(),
            SMStatus = smStatus,
            FlagActive = "1",
            WebsiteLink = req.WebsiteLink?.Trim(),
            FacebookLink = req.FacebookLink?.Trim(),
            FanpageLink = req.FanpageLink?.Trim(),
            GroupLink = req.GroupLink?.Trim(),
            ZaloLink = req.ZaloLink?.Trim(),
            AccountHTA = req.AccountHTA?.Trim(),
            DealerSaleCode = req.DealerSaleCode?.Trim(),
            DealerSaleName = req.DealerSaleName?.Trim(),
            SMDesc = req.SMDesc?.Trim(),
            LastestUpdDateTime = DateTime.UtcNow,
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };

        var certIdx = 1;
        foreach (var c in req.Certificates ?? [])
        {
            if (string.IsNullOrWhiteSpace(c.CertificateCode)) continue;
            entity.Certificates.Add(new MstSalesManCertificate
            {
                SMCerNo = string.IsNullOrWhiteSpace(c.SMCerNo) ? $"SMC-{smCode}-{certIdx++:D2}" : c.SMCerNo.Trim(),
                SMCode = smCode,
                SMHyundaiCode = smHyCode,
                SMName = entity.SMName,
                DepartmentCode = entity.DepartmentCode,
                SMType = entity.SMType,
                DealerCode = entity.DealerCode,
                CertificateCode = c.CertificateCode.Trim().ToUpperInvariant(),
                CertificateName = c.CertificateName?.Trim(),
                EffStartCertificate = c.EffStartCertificate,
                EffEndCertificate = c.EffEndCertificate,
                Remark = c.Remark?.Trim(),
                CreateDateTime = DateTime.UtcNow,
                CreateBy = user,
                UpdateDateTime = DateTime.UtcNow,
                UpdateBy = user,
                LogLUDateTime = DateTime.UtcNow,
                LogLUBy = user
            });
        }
        entity.Total_Certificate = entity.Certificates.Count;
        entity.Certificate_EndDate = entity.Certificates.Count(c => c.EffEndCertificate.HasValue && c.EffEndCertificate.Value.Date < DateTime.Today);

        db.MstSalesMen.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<MstSalesMan> UpdateDLAsync(string smCode, MstSalesManUpdateReq req, string user)
    {
        var entity = await GetBySMCodeAsync(smCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_MstSalesManNotFound", $"Không tìm thấy nhân viên '{smCode}'.", 404);

        // Quy tắc MasterData.HR.cs:3783 — Nhân viên đã nghỉ việc (SMStatus=0) không được sửa thông tin thường, chỉ sửa trạng thái qua UpdateStatus
        if (entity.SMStatus == MstSalesManConst.Status.NghiViec)
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_NVNghiViecOnlyEditSMStatus", $"Nhân viên '{entity.SMCode}' đã nghỉ việc (SMStatus=0), chỉ được thao tác qua đổi trạng thái.");

        var targetType = req.SMType != null ? req.SMType.Trim().ToUpperInvariant() : entity.SMType;
        var targetEmail = req.SMEmail != null ? req.SMEmail.Trim() : entity.SMEmail;
        if (targetType == MstSalesManConst.SalesManType.TVBH && string.IsNullOrWhiteSpace(targetEmail))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMEmail", "Loại nhân viên TVBH bắt buộc nhập Email.");

        if (req.DealerCode != null) entity.DealerCode = req.DealerCode.Trim().ToUpperInvariant();
        if (req.DealerName != null) entity.DealerName = req.DealerName.Trim();
        if (req.SMName != null)
        {
            if (string.IsNullOrWhiteSpace(req.SMName))
                throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMName", "Họ tên không được trống.");
            entity.SMName = req.SMName.Trim();
        }
        if (req.SMGender != null) entity.SMGender = req.SMGender.Trim();
        if (req.SMDateOfBirth.HasValue) entity.SMDateOfBirth = req.SMDateOfBirth;
        if (req.SMPhoneNo != null) entity.SMPhoneNo = req.SMPhoneNo.Trim();
        if (req.SMEmail != null) entity.SMEmail = req.SMEmail.Trim();
        if (req.IdentityCardNo != null) entity.IdentityCardNo = req.IdentityCardNo.Trim();
        if (req.SMAddress != null) entity.SMAddress = req.SMAddress.Trim();
        if (req.ProvinceCode != null) entity.ProvinceCode = req.ProvinceCode.Trim();
        if (req.ProvinceName != null) entity.ProvinceName = req.ProvinceName.Trim();
        if (req.QualificationCode != null) entity.QualificationCode = req.QualificationCode.Trim();
        if (req.QualificationName != null) entity.QualificationName = req.QualificationName.Trim();
        if (req.SMSpecialized != null) entity.SMSpecialized = req.SMSpecialized.Trim();
        if (req.SMYearExperence != null) entity.SMYearExperence = req.SMYearExperence.Trim();
        if (req.SMStartDate.HasValue) entity.SMStartDate = req.SMStartDate;
        if (req.DepartmentCode != null) entity.DepartmentCode = req.DepartmentCode.Trim().ToUpperInvariant();
        if (req.DepartmentName != null) entity.DepartmentName = req.DepartmentName.Trim();
        if (req.SMPosition != null) entity.SMPosition = req.SMPosition.Trim();
        if (req.SMPostionCode != null) entity.SMPostionCode = req.SMPostionCode.Trim();
        if (req.PositionDesc != null) entity.PositionDesc = req.PositionDesc.Trim();
        if (req.SMType != null) entity.SMType = targetType;
        if (req.SMTypeName != null) entity.SMTypeName = req.SMTypeName.Trim();
        if (req.CertificateCode != null) entity.CertificateCode = req.CertificateCode.Trim();
        if (req.WebsiteLink != null) entity.WebsiteLink = req.WebsiteLink.Trim();
        if (req.FacebookLink != null) entity.FacebookLink = req.FacebookLink.Trim();
        if (req.FanpageLink != null) entity.FanpageLink = req.FanpageLink.Trim();
        if (req.GroupLink != null) entity.GroupLink = req.GroupLink.Trim();
        if (req.ZaloLink != null) entity.ZaloLink = req.ZaloLink.Trim();
        if (req.AccountHTA != null) entity.AccountHTA = req.AccountHTA.Trim();
        if (req.DealerSaleCode != null) entity.DealerSaleCode = req.DealerSaleCode.Trim();
        if (req.DealerSaleName != null) entity.DealerSaleName = req.DealerSaleName.Trim();
        if (req.SMDesc != null) entity.SMDesc = req.SMDesc.Trim();
        if (req.QualityRank != null) entity.QualityRank = req.QualityRank.Trim();
        if (req.BDHStatus != null) entity.BDHStatus = req.BDHStatus.Trim();

        if (req.Certificates != null)
        {
            db.MstSalesManCertificates.RemoveRange(entity.Certificates);
            entity.Certificates.Clear();
            var idx = 1;
            foreach (var c in req.Certificates.Where(x => !string.IsNullOrWhiteSpace(x.CertificateCode)))
            {
                entity.Certificates.Add(new MstSalesManCertificate
                {
                    SMCerNo = string.IsNullOrWhiteSpace(c.SMCerNo) ? $"SMC-{entity.SMCode}-{idx++:D2}" : c.SMCerNo.Trim(),
                    SMCode = entity.SMCode,
                    SMHyundaiCode = entity.SMHyundaiCode,
                    SMName = entity.SMName,
                    DepartmentCode = entity.DepartmentCode,
                    SMType = entity.SMType,
                    DealerCode = entity.DealerCode,
                    CertificateCode = c.CertificateCode.Trim().ToUpperInvariant(),
                    CertificateName = c.CertificateName?.Trim(),
                    EffStartCertificate = c.EffStartCertificate,
                    EffEndCertificate = c.EffEndCertificate,
                    Remark = c.Remark?.Trim(),
                    CreateDateTime = DateTime.UtcNow,
                    CreateBy = user,
                    UpdateDateTime = DateTime.UtcNow,
                    UpdateBy = user,
                    LogLUDateTime = DateTime.UtcNow,
                    LogLUBy = user
                });
            }
            entity.Total_Certificate = entity.Certificates.Count;
            entity.Certificate_EndDate = entity.Certificates.Count(c => c.EffEndCertificate.HasValue && c.EffEndCertificate.Value.Date < DateTime.Today);
        }

        entity.LastestUpdDateTime = DateTime.UtcNow;
        entity.LogLUDateTime = DateTime.UtcNow;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<MstSalesMan> UpdateStatusDLAsync(string smCode, MstSalesManStatusReq req, string user)
    {
        var entity = await GetBySMCodeAsync(smCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_MstSalesManNotFound", $"Không tìm thấy nhân viên '{smCode}'.", 404);

        var next = (req.SMStatus ?? "").Trim();
        if (next is not (MstSalesManConst.Status.NghiViec or MstSalesManConst.Status.ChinhThuc or MstSalesManConst.Status.ThuViec or MstSalesManConst.Status.CongTacVien))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMStatus", $"Trạng thái '{next}' không hợp lệ.");

        // Quy tắc MasterData.HR.cs:4739-4782
        var cur = entity.SMStatus;
        if (cur == MstSalesManConst.Status.ChinhThuc && next is not (MstSalesManConst.Status.ChinhThuc or MstSalesManConst.Status.NghiViec))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMStatusCHINGTHUC", "Nhân viên Chính thức (1) chỉ được giữ nguyên (1) hoặc chuyển Nghỉ việc (0).");
        if (cur == MstSalesManConst.Status.ThuViec && next is not (MstSalesManConst.Status.ThuViec or MstSalesManConst.Status.ChinhThuc or MstSalesManConst.Status.NghiViec))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMStatusTHUVIEC", "Nhân viên Thử việc (2) chỉ chuyển được sang Chính thức (1) hoặc Nghỉ việc (0).");
        if (cur == MstSalesManConst.Status.CongTacVien && next is not (MstSalesManConst.Status.CongTacVien or MstSalesManConst.Status.ChinhThuc or MstSalesManConst.Status.NghiViec))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMStatusCTVIEN", "Cộng tác viên (3) chỉ chuyển được sang Chính thức (1) hoặc Nghỉ việc (0).");

        if (next == MstSalesManConst.Status.NghiViec)
        {
            if (string.IsNullOrWhiteSpace(req.SMReason))
                throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMReason", "Khi nghỉ việc (0) bắt buộc nhập lý do nghỉ việc (SMReason).");
            if (string.IsNullOrWhiteSpace(req.SMDesc))
                throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMDesc", "Khi nghỉ việc (0) bắt buộc nhập mô tả/ghi chú (SMDesc).");
            if (!req.SMEndDate.HasValue)
                throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_UpdateStatus_SMEndDateNotNull", "Khi nghỉ việc (0) bắt buộc nhập ngày kết thúc (SMEndDate).");
            var start = req.SMStartDate ?? entity.SMStartDate ?? DateTime.MinValue;
            if (req.SMEndDate.Value.Date < start.Date)
                throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMEndDate", "Ngày nghỉ việc (SMEndDate) phải >= ngày bắt đầu (SMStartDate).");

            entity.FlagActive = "0";
            entity.SMEndDate = req.SMEndDate.Value.Date;
            entity.SMReason = req.SMReason.Trim();
            entity.SMDesc = req.SMDesc.Trim();
        }
        else
        {
            if (next == MstSalesManConst.Status.ChinhThuc && !req.SMStartDate.HasValue && !entity.SMStartDate.HasValue)
                throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Update_InvalidSMStartDate", "Chuyển sang Chính thức (1) bắt buộc có ngày bắt đầu.");
            if (req.SMStartDate.HasValue) entity.SMStartDate = req.SMStartDate.Value.Date;
            entity.FlagActive = "1";
            entity.SMEndDate = null;
        }

        entity.SMStatus = next;
        entity.UpdateStatusBy = user;
        entity.UpdateStatusDtime = DateTime.UtcNow;
        entity.LastestUpdDateTime = DateTime.UtcNow;
        entity.LogLUDateTime = DateTime.UtcNow;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(string smCode, string user)
    {
        var entity = await GetBySMCodeAsync(smCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_MstSalesManNotFound", $"Không tìm thấy nhân viên '{smCode}'.", 404);
        db.MstSalesMen.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(MstSalesManSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var data = await SearchAsync(filter);

        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Mst_SalesMan");
        var headers = new[] { "SMCode", "SMHyundaiCode", "DealerCode", "SMName", "IdentityCardNo", "SMPhoneNo", "SMEmail", "DepartmentCode", "SMType", "SMStatus", "FlagActive", "SMStartDate", "SMEndDate" };
        for (int i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }
        int row = 2;
        foreach (var item in data.Items)
        {
            ws.Cells[row, 1].Value = item.SMCode;
            ws.Cells[row, 2].Value = item.SMHyundaiCode;
            ws.Cells[row, 3].Value = item.DealerCode;
            ws.Cells[row, 4].Value = item.SMName;
            ws.Cells[row, 5].Value = item.IdentityCardNo;
            ws.Cells[row, 6].Value = item.SMPhoneNo;
            ws.Cells[row, 7].Value = item.SMEmail;
            ws.Cells[row, 8].Value = item.DepartmentCode;
            ws.Cells[row, 9].Value = item.SMType;
            ws.Cells[row, 10].Value = MstSalesManConst.Status.Get(item.SMStatus);
            ws.Cells[row, 11].Value = item.FlagActive;
            ws.Cells[row, 12].Value = item.SMStartDate?.ToString("yyyy-MM-dd");
            ws.Cells[row, 13].Value = item.SMEndDate?.ToString("yyyy-MM-dd");
            row++;
        }
        ws.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    public Task<List<MstSalesMan>> GetTVBHGVDTNBActiveAsync(string? dealerCode)
    {
        var q = db.MstSalesMen.AsNoTracking()
            .Where(x => x.FlagActive == "1" && x.SMStatus != MstSalesManConst.Status.NghiViec
                && (x.SMType == MstSalesManConst.SalesManType.TVBH || x.SMType == MstSalesManConst.SalesManType.GVDTNB));
        if (!string.IsNullOrWhiteSpace(dealerCode))
            q = q.Where(x => EF.Functions.Like(x.DealerCode, dealerCode.Trim()));
        return q.OrderBy(x => x.SMName).ToListAsync();
    }

    public async Task<PagedResult<MstSalesManCertificate>> SearchCertificatesAsync(MstSalesManCertFilter f)
    {
        var q = db.MstSalesManCertificates.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.SMCode))
            q = q.Where(x => EF.Functions.Like(x.SMCode, $"%{f.SMCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
            q = q.Where(x => x.DealerCode == f.DealerCode.Trim());
        if (!string.IsNullOrWhiteSpace(f.CertificateCode))
            q = q.Where(x => EF.Functions.Like(x.CertificateCode, $"%{f.CertificateCode.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.SMCerNo, pat)
                || EF.Functions.Like(x.SMName ?? "", pat)
                || EF.Functions.Like(x.CertificateName ?? "", pat));
        }
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreateDateTime).ThenBy(x => x.SMCerNo)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<MstSalesManCertificate>(items, total, idx, size);
    }

    public async Task<MstSalesManCertificate> UpsertCertificateAsync(string smCode, MstSalesManCertificateInputItem item, string user)
    {
        var sm = await GetBySMCodeAsync(smCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_MstSalesManNotFound", $"Không tìm thấy nhân viên '{smCode}'.", 404);
        var certCode = (item.CertificateCode ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrWhiteSpace(certCode))
            throw new CarDomainException("ErridNDMSSales.Mst_SalesManCertificate_InvalidCode", "Mã chứng chỉ (CertificateCode) không được trống.");

        var now = DateTime.UtcNow;
        var certNo = string.IsNullOrWhiteSpace(item.SMCerNo)
            ? $"SMC-{sm.SMCode}-{certCode}-{now:yyMMddHHmm}"
            : item.SMCerNo.Trim();
        var existing = await db.MstSalesManCertificates.FirstOrDefaultAsync(x => x.SMCerNo == certNo);
        if (existing == null)
        {
            existing = new MstSalesManCertificate
            {
                MstSalesManId = sm.Id,
                SMCerNo = certNo,
                SMCode = sm.SMCode,
                SMHyundaiCode = sm.SMHyundaiCode,
                SMName = sm.SMName,
                DepartmentCode = sm.DepartmentCode,
                SMType = sm.SMType,
                DealerCode = sm.DealerCode,
                CertificateCode = certCode,
                CertificateName = item.CertificateName?.Trim() ?? certCode,
                EffStartCertificate = item.EffStartCertificate ?? DateTime.Today,
                EffEndCertificate = item.EffEndCertificate ?? DateTime.Today.AddYears(2),
                Remark = item.Remark?.Trim(),
                CreateDateTime = now,
                CreateBy = user,
                UpdateDateTime = now,
                UpdateBy = user,
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.MstSalesManCertificates.Add(existing);
        }
        else
        {
            existing.CertificateCode = certCode;
            if (item.CertificateName is not null) existing.CertificateName = item.CertificateName.Trim();
            if (item.EffStartCertificate.HasValue) existing.EffStartCertificate = item.EffStartCertificate;
            if (item.EffEndCertificate.HasValue) existing.EffEndCertificate = item.EffEndCertificate;
            if (item.Remark is not null) existing.Remark = item.Remark.Trim();
            existing.UpdateDateTime = now;
            existing.UpdateBy = user;
            existing.LogLUDateTime = now;
            existing.LogLUBy = user;
        }
        await db.SaveChangesAsync();

        var totalCerts = await db.MstSalesManCertificates.CountAsync(x => x.SMCode == sm.SMCode);
        var expiredCerts = await db.MstSalesManCertificates.CountAsync(x => x.SMCode == sm.SMCode && x.EffEndCertificate.HasValue && x.EffEndCertificate.Value.Date < DateTime.Today);
        sm.Total_Certificate = totalCerts;
        sm.Certificate_EndDate = expiredCerts;
        sm.LogLUDateTime = now;
        sm.LogLUBy = user;
        await db.SaveChangesAsync();
        return existing;
    }

    public async Task DeleteCertificateAsync(string smCerNo)
    {
        var key = (smCerNo ?? "").Trim();
        var cert = await db.MstSalesManCertificates.FirstOrDefaultAsync(x => x.SMCerNo == key)
            ?? throw new CarDomainException("ErridNDMSSales.Mst_SalesManCertificate_NotFound", $"Không tìm thấy chứng chỉ '{key}'.", 404);
        var smCode = cert.SMCode;
        db.MstSalesManCertificates.Remove(cert);
        await db.SaveChangesAsync();

        var sm = await GetBySMCodeAsync(smCode);
        if (sm != null)
        {
            sm.Total_Certificate = await db.MstSalesManCertificates.CountAsync(x => x.SMCode == smCode);
            sm.Certificate_EndDate = await db.MstSalesManCertificates.CountAsync(x => x.SMCode == smCode && x.EffEndCertificate.HasValue && x.EffEndCertificate.Value.Date < DateTime.Today);
            await db.SaveChangesAsync();
        }
    }

    public async Task<PagedResult<MstSalesManHistoryEvent>> SearchHistoryAsync(MstSalesManSearchFilter f)
    {
        var salesmen = await db.MstSalesMen.AsNoTracking()
            .Where(x => (string.IsNullOrWhiteSpace(f.SMCode) || EF.Functions.Like(x.SMCode, $"%{f.SMCode.Trim()}%"))
                     && (string.IsNullOrWhiteSpace(f.DealerCode) || x.DealerCode == f.DealerCode.Trim()))
            .ToListAsync();
        var smSet = salesmen.ToDictionary(x => x.SMCode, x => x, StringComparer.OrdinalIgnoreCase);

        var events = new List<MstSalesManHistoryEvent>();
        foreach (var sm in salesmen)
        {
            if (sm.SMStartDate.HasValue)
                events.Add(new(sm.SMCode, sm.SMName, sm.DealerCode, "NHAN_SU", "ONBOARD",
                    $"Tiếp nhận nhân sự {sm.SMType} ({MstSalesManConst.Status.Get(sm.SMStatus)})", sm.SMStartDate.Value, sm.LogLUBy));
            if (sm.UpdateStatusDtime.HasValue)
                events.Add(new(sm.SMCode, sm.SMName, sm.DealerCode, "TRANG_THAI", sm.SMStatus,
                    $"Đổi trạng thái -> {MstSalesManConst.Status.Get(sm.SMStatus)} · {sm.SMReason ?? sm.SMDesc ?? ""}", sm.UpdateStatusDtime.Value, sm.UpdateStatusBy));
        }

        var certs = await db.MstSalesManCertificates.AsNoTracking().ToListAsync();
        foreach (var c in certs.Where(c => smSet.ContainsKey(c.SMCode)))
            events.Add(new(c.SMCode, c.SMName ?? smSet[c.SMCode].SMName, c.DealerCode, "CHUNG_CHI", c.SMCerNo,
                $"Cấp chứng chỉ {c.CertificateCode}: {c.CertificateName}", c.CreateDateTime, c.CreateBy));

        var violates = await db.HRSalesManViolates.AsNoTracking().ToListAsync();
        foreach (var v in violates.Where(v => smSet.ContainsKey(v.SMCode)))
            events.Add(new(v.SMCode, v.SMName ?? smSet[v.SMCode].SMName, v.DealerCode, "VI_PHAM", v.ViolateTypeId,
                $"Vi phạm lần {v.ViolateNumber}: {v.ViolateTypeName ?? v.Remark ?? v.ViolateTypeId}", v.CreatedDate, v.CreatedBy));

        var exams = await db.ThiOnlineAttempts.AsNoTracking().Where(a => a.SubmittedAt != null).ToListAsync();
        foreach (var ex in exams.Where(a => smSet.ContainsKey(a.SMCode)))
            events.Add(new(ex.SMCode, ex.FullName ?? smSet[ex.SMCode].SMName, ex.DealerCode ?? smSet[ex.SMCode].DealerCode, "THI_ONLINE", ex.TestId,
                $"Thi Online môn {ex.SubjectCode}: {ex.ScoreText}/{ex.MaxScore:0} ({ex.Status})", ex.SubmittedAt!.Value, "ThiOnline"));

        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var ordered = events.OrderByDescending(e => e.EventDate).ToList();
        return new PagedResult<MstSalesManHistoryEvent>(ordered.Skip(idx * size).Take(size).ToList(), ordered.Count, idx, size);
    }

    public async Task<MstSalesManKpiRes> GetKpiSummaryAsync(string smCode)
    {
        var sm = await GetBySMCodeAsync(smCode)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_MstSalesManNotFound", $"Không tìm thấy nhân viên '{smCode}'.", 404);

        var deals = await db.DlsDeals.AsNoTracking()
            .Include(d => d.Details)
            .Where(d => d.SMCode != null && EF.Functions.Like(d.SMCode, sm.SMCode))
            .ToListAsync();
        var dealCount = deals.Count;
        var approvedDeals = deals.Count(d => d.ApproveDTime != null);
        var totalValue = deals.SelectMany(d => d.Details).Sum(dt => dt.Price);

        var certs = await db.MstSalesManCertificates.AsNoTracking()
            .Where(c => EF.Functions.Like(c.SMCode, sm.SMCode))
            .OrderByDescending(c => c.CreateDateTime)
            .ToListAsync();
        var expiredCerts = certs.Count(c => c.EffEndCertificate.HasValue && c.EffEndCertificate.Value.Date < DateTime.Today);

        var violates = await db.HRSalesManViolates.AsNoTracking()
            .Where(v => EF.Functions.Like(v.SMCode, sm.SMCode))
            .OrderByDescending(v => v.CreatedDate)
            .ToListAsync();

        var attempts = await db.ThiOnlineAttempts.AsNoTracking()
            .Where(a => EF.Functions.Like(a.SMCode, sm.SMCode) && (a.Status == "PASSED" || a.Status == "FAILED"))
            .ToListAsync();

        return new MstSalesManKpiRes(
            sm.SMCode,
            sm.SMName,
            sm.DealerCode,
            sm.SMStatus,
            MstSalesManConst.Status.Get(sm.SMStatus),
            dealCount,
            approvedDeals,
            totalValue,
            certs.Count,
            expiredCerts,
            violates.Count,
            attempts.Count(a => a.Passed),
            attempts.Count > 0 ? attempts.Max(a => a.NumericScore) : null,
            certs,
            violates);
    }

    public async Task<(int Created, int Updated)> BatchImportAsync(MstSalesManBatchImportReq req, string user)
    {
        if (req.Items == null || req.Items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Mst_SalesMan_Import_Empty", "Danh sách nhân viên import không được rỗng.");

        var created = 0;
        var updated = 0;
        foreach (var item in req.Items)
        {
            var code = item.SMCode?.Trim().ToUpperInvariant();
            if (!string.IsNullOrWhiteSpace(code))
            {
                var existing = await GetBySMCodeAsync(code);
                if (existing != null)
                {
                    await UpdateDLAsync(existing.SMCode, new MstSalesManUpdateReq
                    {
                        DealerCode = item.DealerCode,
                        DealerName = item.DealerName,
                        SMName = item.SMName,
                        SMPhoneNo = item.SMPhoneNo,
                        SMEmail = item.SMEmail,
                        IdentityCardNo = item.IdentityCardNo,
                        SMType = item.SMType,
                        SMTypeName = item.SMTypeName
                    }, user);
                    updated++;
                    continue;
                }
            }
            await CreateDLAsync(item, user);
            created++;
        }
        return (created, updated);
    }

    public async Task<byte[]> ExportCertificatesExcelAsync(MstSalesManCertFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 500;
        var data = await SearchCertificatesAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("ChungChi_TVBH");
        ApiExportPdfController.WriteStyledTableSheet(
            ws,
            "DANH SÁCH CHỨNG CHỈ TƯ VẤN BÁN HÀNG (Mst_SalesManCertificate)",
            $"Tổng số chứng chỉ: {data.TotalCount} · Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}",
            ["Số chứng chỉ", "Mã NV", "Mã HTC", "Họ và tên", "Đại lý", "Mã loại CC", "Tên chứng chỉ", "Hiệu lực từ", "Hết hạn", "Ghi chú"],
            data.Items.Select(c => (IReadOnlyList<string>)[
                c.SMCerNo, c.SMCode, c.SMHyundaiCode ?? "-", c.SMName ?? "-", c.DealerCode,
                c.CertificateCode, c.CertificateName ?? "-",
                c.EffStartCertificate?.ToString("dd/MM/yyyy") ?? "-",
                c.EffEndCertificate?.ToString("dd/MM/yyyy") ?? "-",
                c.Remark ?? ""
            ]).ToList());
        return pkg.GetAsByteArray();
    }

    public async Task<byte[]> ExportHistoryExcelAsync(MstSalesManSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 500;
        var data = await SearchHistoryAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("LichSu_NhanSu");
        ApiExportPdfController.WriteStyledTableSheet(
            ws,
            "LỊCH SỬ BIẾN ĐỘNG NHÂN SỰ, CHỨNG CHỈ & THI ONLINE",
            $"Tổng sự kiện: {data.TotalCount} · Ngày xuất: {DateTime.Now:dd/MM/yyyy HH:mm}",
            ["Mã NV", "Họ và tên", "Đại lý", "Phân loại", "Mã sự kiện", "Diễn giải chi tiết", "Thời điểm", "Người thực hiện"],
            data.Items.Select(e => (IReadOnlyList<string>)[
                e.SMCode, e.SMName, e.DealerCode, e.EventType, e.EventCode, e.Detail,
                e.EventDate.ToString("dd/MM/yyyy HH:mm"), e.Actor ?? "-"
            ]).ToList());
        return pkg.GetAsByteArray();
    }

    public Task<byte[]> ExportTemplateExcelAsync()
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("MauImport_SalesMan");
        ApiExportPdfController.WriteStyledTableSheet(
            ws,
            "BIỂU MẪU IMPORT NHÂN SỰ TƯ VẤN BÁN HÀNG ĐẠI LÝ (Mst_SalesMan)",
            "Cột bắt buộc: DealerCode, SMName, IdentityCardNo, SMEmail (với TVBH), SMType",
            ["SMCode", "DealerCode (*)", "SMName (*)", "SMGender (1/0)", "SMDateOfBirth (yyyy-MM-dd)", "SMPhoneNo", "SMEmail (*)", "IdentityCardNo (*)", "DepartmentCode", "SMType (TVBH/GDBH/GDDH)", "SMStatus (1/2/3)"],
            [
                ["SM-DL001-DEMO", "DL001", "Trần Thị Minh Châu", "0", "1996-08-20", "0905123456", "chautm@hyundaigiaiphong.vn", "001196008888", "KD", "TVBH", "1"]
            ]);
        return Task.FromResult(pkg.GetAsByteArray());
    }
}
