using Microsoft.EntityFrameworkCore;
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

public interface IMstSalesManService
{
    Task<(string SMCode, string SMHyundaiCode)> GetSeqAsync(string dealerCode);
    Task<PagedResult<MstSalesMan>> SearchAsync(MstSalesManSearchFilter filter);
    Task<MstSalesMan?> GetByIdAsync(int id);
    Task<MstSalesMan?> GetBySMCodeAsync(string smCode);
    Task<List<MstSalesMan>> GetByIdentityCardNoAsync(string identityCardNo);
    Task<List<MstSalesMan>> GetTVBHActiveAsync(string? dealerCode);
    Task<MstSalesMan> CreateDLAsync(MstSalesManCreateReq req, string user);
    Task<MstSalesMan> UpdateDLAsync(string smCode, MstSalesManUpdateReq req, string user);
    Task<MstSalesMan> UpdateStatusDLAsync(string smCode, MstSalesManStatusReq req, string user);
    Task DeleteAsync(string smCode, string user);
    Task<byte[]> ExportExcelAsync(MstSalesManSearchFilter filter);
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
            .Skip(idx * size).Take(size).ToListAsync();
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
}
