using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm DLS_DealerCustomer — port 1:1 DLSDealerCustomerController.Search &amp; SearchOS.</summary>
public class DlsDealerCustomerSearchFilter
{
    public string? CustomerCode { get; set; } // LIKE
    public string? DealerCode { get; set; } // ==
    public string? FullName { get; set; } // LIKE
    public string? PhoneNo { get; set; } // LIKE (Search) / == (SearchOS)
    public string? IDCardNo { get; set; } // LIKE (Search) / == (SearchOS)
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlsDealerCustomerCreateReq
{
    public string? CustomerCode { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string FullName { get; set; } = "";
    public string? FullNameEN { get; set; }
    public string Gender { get; set; } = DlsDealerCustomerConst.Genders.Male;
    public string Address { get; set; } = "";
    public string PhoneNo { get; set; } = "";
    public string? TaxCode { get; set; }
    public string ProvinceCode { get; set; } = "";
    public string? ProvinceName { get; set; }
    public string DistrictCode { get; set; } = "";
    public string? DistrictName { get; set; }
    public string CustomerBaseCode { get; set; } = "";
    public string? CustomerBaseName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Email { get; set; }
    public string? IDCardType { get; set; } = "CCCD";
    public string IDCardNo { get; set; } = "";
    public string? RepresentName { get; set; }
    public string? Position { get; set; }
    public string? CusAccountBank { get; set; }
    public string? DriverLicenseNo { get; set; }
    public string? RangeAgeCode { get; set; }
    public string? MPVProvinceCode { get; set; }
    public string? CustomerType { get; set; } = DlsDealerCustomerConst.CustomerTypes.Individual;
    public string? CustomerTypeName { get; set; }
}

/// <summary>DTO cập nhật từng phần DLS_DealerCustomer (nullable chống wipe khi partial PUT).</summary>
public class DlsDealerCustomerUpdateReq
{
    public string? FullName { get; set; }
    public string? FullNameEN { get; set; }
    public string? Gender { get; set; }
    public string? Address { get; set; }
    public string? PhoneNo { get; set; }
    public string? TaxCode { get; set; }
    public string? ProvinceCode { get; set; }
    public string? ProvinceName { get; set; }
    public string? DistrictCode { get; set; }
    public string? DistrictName { get; set; }
    public string? CustomerBaseCode { get; set; }
    public string? CustomerBaseName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? Email { get; set; }
    public string? IDCardType { get; set; }
    public string? IDCardNo { get; set; }
    public string? RepresentName { get; set; }
    public string? Position { get; set; }
    public string? CusAccountBank { get; set; }
    public string? DriverLicenseNo { get; set; }
    public string? RangeAgeCode { get; set; }
    public string? MPVProvinceCode { get; set; }
    public string? CustomerType { get; set; }
    public string? CustomerTypeName { get; set; }
    public string? FlagActive { get; set; }
}

public interface IDlsDealerCustomerService
{
    Task<string> GetSeqAsync();
    Task<PagedResult<DlsDealerCustomer>> SearchAsync(DlsDealerCustomerSearchFilter filter);
    Task<List<DlsDealerCustomer>> SearchOSAsync(string dealerCode, string? phoneNo, string? idCardNo);
    Task<DlsDealerCustomer?> GetByIdAsync(int id);
    Task<DlsDealerCustomer?> GetByCustomerCodeAsync(string customerCode);
    Task<List<DlsDealerCustomer>> GetAllByDealerCodeAsync(string dealerCode);
    Task<DlsDealerCustomer> CreateAsync(DlsDealerCustomerCreateReq req, string user);
    Task<DlsDealerCustomer> UpdateAsync(string customerCode, DlsDealerCustomerUpdateReq req, string user, bool isAdmin = false);
    Task DeleteAsync(string customerCode);
    Task<byte[]> ExportExcelAsync(DlsDealerCustomerSearchFilter filter);
}

public partial class DlsDealerCustomerService(AppDbContext db) : IDlsDealerCustomerService
{
    static DlsDealerCustomerService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    [GeneratedRegex("^[A-Za-z0-9]+$")]
    private static partial Regex AlphaNumRegex();

    [GeneratedRegex(@"^0\d{8,11}$")]
    private static partial Regex PhoneRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}KH";
        var existing = await db.DlsDealerCustomers.AsNoTracking()
            .Where(x => EF.Functions.Like(x.CustomerCode, $"{prefix}%"))
            .Select(x => x.CustomerCode)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max) max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<DlsDealerCustomer>> SearchAsync(DlsDealerCustomerSearchFilter f)
    {
        var q = db.DlsDealerCustomers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(f.CustomerCode))
        {
            var pat = $"%{f.CustomerCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerCode, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.FullName))
        {
            var pat = $"%{f.FullName.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.FullName, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.PhoneNo))
        {
            var pat = $"%{f.PhoneNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.PhoneNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.IDCardNo))
        {
            var pat = $"%{f.IDCardNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.IDCardNo, pat));
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate <= f.CreatedDateTo.Value.Date.AddDays(1).AddTicks(-1));

        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var pageIndex = Math.Max(0, f.PageIndex);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .AsNoTracking().ToListAsync();

        return new PagedResult<DlsDealerCustomer>(items, total, pageIndex, pageSize);
    }

    public async Task<List<DlsDealerCustomer>> SearchOSAsync(string dealerCode, string? phoneNo, string? idCardNo)
    {
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_SearchOS_Input_DealerCodeIsEmpty", "Mã đại lý (DealerCode) không được rỗng.");
        if (string.IsNullOrWhiteSpace(phoneNo) && string.IsNullOrWhiteSpace(idCardNo))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_SearchOS_InputIsEmpty", "Phải nhập số điện thoại hoặc số giấy tờ.");

        var dc = dealerCode.Trim();
        var q = db.DlsDealerCustomers.AsNoTracking().Where(x => x.DealerCode == dc);
        if (!string.IsNullOrWhiteSpace(phoneNo))
        {
            var p = phoneNo.Trim();
            q = q.Where(x => x.PhoneNo == p);
        }
        if (!string.IsNullOrWhiteSpace(idCardNo))
        {
            var idc = idCardNo.Trim();
            q = q.Where(x => x.IDCardNo == idc);
        }
        return await q.OrderByDescending(x => x.Id).AsNoTracking().ToListAsync();
    }

    public Task<DlsDealerCustomer?> GetByIdAsync(int id)
        => db.DlsDealerCustomers.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public Task<DlsDealerCustomer?> GetByCustomerCodeAsync(string customerCode)
    {
        if (string.IsNullOrWhiteSpace(customerCode))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_GetByCustomerCode_Input_CustomerCodeIsEmpty", "Mã khách hàng không được rỗng.");
        var key = customerCode.Trim();
        return db.DlsDealerCustomers.AsNoTracking().FirstOrDefaultAsync(x => x.CustomerCode == key);
    }

    public Task<List<DlsDealerCustomer>> GetAllByDealerCodeAsync(string dealerCode)
    {
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_GetAllByDealerCode_Input_DealerCodeIsEmpty", "Mã đại lý không được rỗng.");
        var dc = dealerCode.Trim();
        return db.DlsDealerCustomers.AsNoTracking().Where(x => x.DealerCode == dc).OrderBy(x => x.CustomerCode).ToListAsync();
    }

    public async Task<DlsDealerCustomer> CreateAsync(DlsDealerCustomerCreateReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_NullEntity", "Dữ liệu khách hàng không được rỗng.");

        var code = string.IsNullOrWhiteSpace(req.CustomerCode) ? await GetSeqAsync() : req.CustomerCode.Trim();
        var dealerCode = (req.DealerCode ?? "").Trim();
        var fullName = (req.FullName ?? "").Trim();
        var gender = (req.Gender ?? "").Trim().ToUpperInvariant();
        var phoneNo = (req.PhoneNo ?? "").Trim();
        var address = (req.Address ?? "").Trim();
        var province = (req.ProvinceCode ?? "").Trim();
        var district = (req.DistrictCode ?? "").Trim();
        var custBase = (req.CustomerBaseCode ?? "").Trim();
        var idCardNo = (req.IDCardNo ?? "").Trim();

        if (string.IsNullOrWhiteSpace(fullName))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_FullNameIsNullOrEmpty", "Họ tên khách hàng không được rỗng.");
        if (string.IsNullOrWhiteSpace(gender))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_GenderIsNullOrEmpty", "Giới tính không được rỗng.");
        if (gender != DlsDealerCustomerConst.Genders.Male && gender != DlsDealerCustomerConst.Genders.Female && gender != DlsDealerCustomerConst.Genders.Other)
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_GenderInvalid", $"Giới tính '{gender}' không hợp lệ (M/F/O).");
        if (string.IsNullOrWhiteSpace(phoneNo))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_PhoneNoIsNullOrEmpty", "Số điện thoại không được rỗng.");
        if (!PhoneRegex().IsMatch(phoneNo))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_PhoneNoInvalid", $"Số điện thoại '{phoneNo}' không hợp lệ.");
        if (string.IsNullOrWhiteSpace(address))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_AddressIsNullOrEmpty", "Địa chỉ khách hàng không được rỗng.");
        if (string.IsNullOrWhiteSpace(province))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_ProvinceCodeIsNullOrEmpty", "Tỉnh/TP không được rỗng.");
        if (string.IsNullOrWhiteSpace(district))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_DistrictCodeIsNullOrEmpty", "Quận/Huyện không được rỗng.");
        if (string.IsNullOrWhiteSpace(custBase))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_CustomerBaseCodeIsNullOrEmpty", "Nguồn khách hàng không được rỗng.");
        if (string.IsNullOrWhiteSpace(idCardNo))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_IDCardNoIsNullOrEmpty", "Số giấy tờ tùy thân (IDCardNo) không được rỗng.");
        if (!AlphaNumRegex().IsMatch(idCardNo))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_IDCardNoContainSpecialCharacter", "Số giấy tờ tùy thân không được chứa ký tự đặc biệt.");
        if (!string.IsNullOrWhiteSpace(req.Email) && !EmailRegex().IsMatch(req.Email.Trim()))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_EmailInvalid", $"Email '{req.Email}' không đúng định dạng.");
        if (string.IsNullOrWhiteSpace(dealerCode))
            throw new CarDomainException("ErridNDMSSales.DLS_DealerCustomer_Create", "Mã đại lý (DealerCode) không được rỗng.");

        if (await db.DlsDealerCustomers.AnyAsync(x => x.CustomerCode == code))
            throw new CarDomainException("ErridNDMSSales.DLS_DealerCustomer_CheckDB_CustomerCodeExist", $"Mã khách hàng '{code}' đã tồn tại.", 409);

        if (await db.DlsDealerCustomers.AnyAsync(x => x.DealerCode == dealerCode && x.IDCardNo == idCardNo))
            throw new CarDomainException("ErridNDMSSales.DLS_DealerCustomer_Create_ExistIDCardNo", $"Số giấy tờ '{idCardNo}' đã tồn tại ở đại lý '{dealerCode}'.", 409);

        var now = DateTime.UtcNow;
        var entity = new DlsDealerCustomer
        {
            CustomerCode = code,
            DealerCode = dealerCode,
            DealerName = req.DealerName?.Trim(),
            FullName = fullName,
            FullNameEN = req.FullNameEN?.Trim(),
            Gender = gender,
            Address = address,
            PhoneNo = phoneNo,
            TaxCode = req.TaxCode?.Trim(),
            ProvinceCode = province,
            ProvinceName = req.ProvinceName?.Trim(),
            DistrictCode = district,
            DistrictName = req.DistrictName?.Trim(),
            CustomerBaseCode = custBase,
            CustomerBaseName = req.CustomerBaseName?.Trim(),
            DateOfBirth = req.DateOfBirth,
            Email = req.Email?.Trim(),
            IDCardType = string.IsNullOrWhiteSpace(req.IDCardType) ? "CCCD" : req.IDCardType.Trim(),
            IDCardNo = idCardNo,
            RepresentName = req.RepresentName?.Trim(),
            Position = req.Position?.Trim(),
            CusAccountBank = req.CusAccountBank?.Trim(),
            DriverLicenseNo = req.DriverLicenseNo?.Trim(),
            RangeAgeCode = req.RangeAgeCode?.Trim(),
            MPVProvinceCode = req.MPVProvinceCode?.Trim() ?? province,
            CustomerType = string.IsNullOrWhiteSpace(req.CustomerType) ? DlsDealerCustomerConst.CustomerTypes.Individual : req.CustomerType.Trim(),
            CustomerTypeName = req.CustomerTypeName?.Trim(),
            CreatedDate = now,
            FlagActive = CarVinConst.Flag.Active,
            LogLUDateTime = now,
            LogLUBy = user
        };

        db.DlsDealerCustomers.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<DlsDealerCustomer> UpdateAsync(string customerCode, DlsDealerCustomerUpdateReq req, string user, bool isAdmin = false)
    {
        if (req == null)
            throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_NullEntity" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_NullEntity", "Dữ liệu cập nhật khách hàng không được rỗng.");
        if (string.IsNullOrWhiteSpace(customerCode))
            throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_CustomerCodeIsEmpty" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_CustomerCodeIsEmpty", "Mã khách hàng không được rỗng.");

        var key = customerCode.Trim();
        var entity = await db.DlsDealerCustomers.FirstOrDefaultAsync(x => x.CustomerCode == key);
        if (entity == null)
            throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLS_DealerCustomer_UpdateAdmin_CustomerNotFound" : "ErridNDMSSales.DLS_DealerCustomer_Update_CustomerNotFound", $"Không tìm thấy khách hàng '{key}'.", 404);

        var hasCare = await db.DlsDeals.AsNoTracking().AnyAsync(d =>
            (d.CustomerCodeBuyer == key || d.CustomerCodeHolder == key || d.CustomerCodeDriver == key)
            && d.CtmCareFlag == CarVinConst.Flag.Active);
        if (!isAdmin && hasCare)
            throw new CarDomainException("ErridNDMSSales.DLS_DealerCustomer_Update_ExistDealFlagCare", $"Khách hàng '{key}' đã kiểm chứng sau bán hàng (CtmCareFlag=1), không thể cập nhật.", 409);

        if (!isAdmin && req.FullName != null && !string.Equals(req.FullName.Trim(), entity.FullName, StringComparison.Ordinal))
        {
            var hasDeal = await db.DlsDeals.AnyAsync(d => d.CustomerCodeBuyer == key || d.CustomerCodeHolder == key || d.CustomerCodeDriver == key);
            if (hasDeal)
                throw new CarDomainException("ErridNDMSSales.DLS_DealerCustomer_Update_ExistDeal", $"Khách hàng '{key}' đã phát sinh giao dịch bán lẻ, không thể đổi tên (dùng UpdateAdmin).", 409);
        }

        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            if (req.FullName != null)
            {
                if (string.IsNullOrWhiteSpace(req.FullName))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_FullNameIsNullOrEmpty" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_FullNameIsNullOrEmpty", "Họ tên không được rỗng.");
                entity.FullName = req.FullName.Trim();
            }
            if (req.FullNameEN != null) entity.FullNameEN = req.FullNameEN.Trim();
            if (req.Gender != null)
            {
                var g = req.Gender.Trim().ToUpperInvariant();
                if (g != DlsDealerCustomerConst.Genders.Male && g != DlsDealerCustomerConst.Genders.Female && g != DlsDealerCustomerConst.Genders.Other)
                    throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Create_Input_GenderInvalid", $"Giới tính '{g}' không hợp lệ.");
                entity.Gender = g;
            }
            if (req.PhoneNo != null)
            {
                var p = req.PhoneNo.Trim();
                if (!PhoneRegex().IsMatch(p))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_PhoneNoInvalid" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_PhoneNoInvalid", $"Số điện thoại '{p}' không hợp lệ.");
                entity.PhoneNo = p;
            }
            if (req.Address != null)
            {
                if (string.IsNullOrWhiteSpace(req.Address))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_AddressIsNullOrEmpty" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_AddressIsNullOrEmpty", "Địa chỉ không được rỗng.");
                entity.Address = req.Address.Trim();
            }
            if (req.ProvinceCode != null)
            {
                if (string.IsNullOrWhiteSpace(req.ProvinceCode))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_ProvinceCodeIsNullOrEmpty" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_ProvinceCodeIsNullOrEmpty", "Tỉnh/TP không được rỗng.");
                entity.ProvinceCode = req.ProvinceCode.Trim();
            }
            if (req.DistrictCode != null)
            {
                if (string.IsNullOrWhiteSpace(req.DistrictCode))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_DistrictCodeIsNullOrEmpty" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_DistrictCodeIsNullOrEmpty", "Quận/Huyện không được rỗng.");
                entity.DistrictCode = req.DistrictCode.Trim();
            }
            if (req.IDCardNo != null)
            {
                var idc = req.IDCardNo.Trim();
                if (string.IsNullOrWhiteSpace(idc))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_IDCardNoIsNullOrEmpty" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_IDCardNoIsNullOrEmpty", "Số giấy tờ không được rỗng.");
                if (!AlphaNumRegex().IsMatch(idc))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_IDCardNoContainSpecialCharacter" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_IDCardNoContainSpecialCharacter", "Số giấy tờ không được chứa ký tự đặc biệt.");
                if (await db.DlsDealerCustomers.AnyAsync(x => x.DealerCode == entity.DealerCode && x.IDCardNo == idc && x.CustomerCode != key))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLS_DealerCustomer_UpdateAdmin_ExistIDCardNo" : "ErridNDMSSales.DLS_DealerCustomer_Update_ExistIDCardNo", $"Số giấy tờ '{idc}' đã tồn tại ở đại lý.", 409);
                entity.IDCardNo = idc;
            }
            if (req.Email != null)
            {
                var em = req.Email.Trim();
                if (!string.IsNullOrWhiteSpace(em) && !EmailRegex().IsMatch(em))
                    throw new CarDomainException(isAdmin ? "ErridNDMSSales.DLSDealerCustomer_UpdateAdmin_Input_EmailInvalid" : "ErridNDMSSales.DLSDealerCustomer_Update_Input_EmailInvalid", $"Email '{em}' không hợp lệ.");
                entity.Email = em;
            }
            if (req.TaxCode != null) entity.TaxCode = req.TaxCode.Trim();
            if (req.ProvinceName != null) entity.ProvinceName = req.ProvinceName.Trim();
            if (req.DistrictName != null) entity.DistrictName = req.DistrictName.Trim();
            if (req.CustomerBaseCode != null) entity.CustomerBaseCode = req.CustomerBaseCode.Trim();
            if (req.CustomerBaseName != null) entity.CustomerBaseName = req.CustomerBaseName.Trim();
            if (req.DateOfBirth.HasValue) entity.DateOfBirth = req.DateOfBirth;
            if (req.IDCardType != null) entity.IDCardType = req.IDCardType.Trim();
            if (req.RepresentName != null) entity.RepresentName = req.RepresentName.Trim();
            if (req.Position != null) entity.Position = req.Position.Trim();
            if (req.CusAccountBank != null) entity.CusAccountBank = req.CusAccountBank.Trim();
            if (req.DriverLicenseNo != null) entity.DriverLicenseNo = req.DriverLicenseNo.Trim();
            if (req.RangeAgeCode != null) entity.RangeAgeCode = req.RangeAgeCode.Trim();
            if (req.MPVProvinceCode != null) entity.MPVProvinceCode = req.MPVProvinceCode.Trim();
            if (req.CustomerType != null) entity.CustomerType = req.CustomerType.Trim();
            if (req.CustomerTypeName != null) entity.CustomerTypeName = req.CustomerTypeName.Trim();
            if (req.FlagActive != null) entity.FlagActive = req.FlagActive == CarVinConst.Flag.Inactive ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active;

            entity.LogLUDateTime = DateTime.UtcNow;
            entity.LogLUBy = user;
            if (isAdmin)
            {
                Serilog.Log.Information("DLS_DealerCustomer_Upd admin update CustomerCode={CustomerCode} by {User} FullName={FullName} PhoneNo={PhoneNo} IDCardNo={IDCardNo}",
                    entity.CustomerCode, user, entity.FullName, entity.PhoneNo, entity.IDCardNo);
            }
            await db.SaveChangesAsync();
            await tx.CommitAsync();
            return entity;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public async Task DeleteAsync(string customerCode)
    {
        if (string.IsNullOrWhiteSpace(customerCode))
            throw new CarDomainException("ErridNDMSSales.DLSDealerCustomer_Delete_Input_CustomerCodeIsEmpty", "Mã khách hàng không được rỗng.");

        var key = customerCode.Trim();
        var entity = await db.DlsDealerCustomers.FirstOrDefaultAsync(x => x.CustomerCode == key);
        if (entity == null)
            throw new CarDomainException("ErridNDMSSales.DLS_DealerCustomer_Delete_CustomerNotFound", $"Không tìm thấy khách hàng '{key}'.", 404);

        if (await db.DlsDeals.AnyAsync(d => d.CustomerCodeBuyer == key || d.CustomerCodeHolder == key || d.CustomerCodeDriver == key))
            throw new CarDomainException("ErridNDMSSales.DLS_DealerCustomer_Delete_CustomerInUse", $"Khách hàng '{key}' đang được sử dụng trong giao dịch bán lẻ.", 409);

        db.DlsDealerCustomers.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<byte[]> ExportExcelAsync(DlsDealerCustomerSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("DLS_DealerCustomer");
        var headers = new[] { "Mã KH", "Mã ĐL", "Họ tên", "Giới tính", "Điện thoại", "Số giấy tờ", "Địa chỉ", "Tỉnh/TP", "Quận/Huyện", "Nguồn KH", "Email", "Ngày tạo" };
        for (int i = 0; i < headers.Length; i++) ws.Cells[1, i + 1].Value = headers[i];
        int row = 2;
        foreach (var item in res.Items)
        {
            ws.Cells[row, 1].Value = item.CustomerCode;
            ws.Cells[row, 2].Value = item.DealerCode;
            ws.Cells[row, 3].Value = item.FullName;
            ws.Cells[row, 4].Value = item.Gender;
            ws.Cells[row, 5].Value = item.PhoneNo;
            ws.Cells[row, 6].Value = item.IDCardNo;
            ws.Cells[row, 7].Value = item.Address;
            ws.Cells[row, 8].Value = item.ProvinceName ?? item.ProvinceCode;
            ws.Cells[row, 9].Value = item.DistrictName ?? item.DistrictCode;
            ws.Cells[row, 10].Value = item.CustomerBaseName ?? item.CustomerBaseCode;
            ws.Cells[row, 11].Value = item.Email;
            ws.Cells[row, 12].Value = item.CreatedDate.ToString("yyyy-MM-dd");
            row++;
        }
        return pkg.GetAsByteArray();
    }
}
