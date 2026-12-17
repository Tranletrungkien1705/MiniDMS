using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm hồ sơ VIN — port 1:1 CarVINProfileController.Search.</summary>
public class CarVinProfileSearchFilter
{
    public string? VIN { get; set; }
    public string? DeclarationNo { get; set; }
    public string? CarId { get; set; }
    public string? DealerCode { get; set; }
    public DateTime? MortageEndDateFrom { get; set; }
    public DateTime? MortageEndDateTo { get; set; }
    public DateTime? PGDDateStartFrom { get; set; }
    public DateTime? PGDDateStartTo { get; set; }
    public string? DateStartStatus { get; set; }
    public string? GuaranteeStatus { get; set; }
    public string? FlagMortageEndDate { get; set; }
    public string? FlagInvoiceNoFactory { get; set; }
    public string? FlagDocReq { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class CarVinProfileCabinItem
{
    public string VIN { get; set; } = "";
    public string? CabinCertificateNo { get; set; }
    public DateTime? CabinCertificateDate { get; set; }
    public string? CabinCONo { get; set; }
    public string? CabinInvoiceNo { get; set; }
    public DateTime? CabinInvoiceDate { get; set; }
}

public class CarVinProfileBillNoReq
{
    public string VIN { get; set; } = "";
    public string? BillNo { get; set; }
    public DateTime? MortageEndDate { get; set; }
    public string? HandOverBankCode { get; set; }
}

public class CarVinProfileInvFactoryItem
{
    public string VIN { get; set; } = "";
    public string? InvoiceNoFactory { get; set; }
    public DateTime? InvoiceFactoryDate { get; set; }
    public string? InvoiceFactorySearch { get; set; }
    public string? InvoiceSpecName { get; set; }
}

public class CarVinProfileInvTransferredItem
{
    public string VIN { get; set; } = "";
    public string? InvoiceNoTransferred { get; set; }
    public DateTime? InvoiceTransferredDate { get; set; }
    public string? InvoiceTransferredSearch { get; set; }
}

public class CarVinProfileUpdateItem
{
    public string VIN { get; set; } = "";
    public string? CQNo { get; set; }
    public string? CONo { get; set; }
    public string? MortageBankCode { get; set; }
    public DateTime? MortageStartDate { get; set; }
    public DateTime? MortageEndDate { get; set; }
    public DateTime? RedeemDate { get; set; }
}

public class CarVinProfileDateStartReq
{
    public string GuaranteeNo { get; set; } = "";
    public string CarId { get; set; } = "";
    public decimal? GuaranteeValueNew { get; set; }
    public DateTime? DateExpired { get; set; }
    public DateTime? DateStart { get; set; }
    public string FlagDtlDiscount { get; set; } = CarVinConst.Flag.Inactive;
}

public class CarVinProfileFlagDocReqItem
{
    public string VIN { get; set; } = "";
    public string FlagDocReq { get; set; } = CarVinConst.Flag.Active;
}

public interface ICarVinProfileService
{
    Task<PagedResult<CarVin>> SearchAsync(CarVinProfileSearchFilter filter);
    Task<CarVin?> GetByVinAsync(string vin);
    Task<List<CarVin>> UpdateMultiCabinHQAsync(List<CarVinProfileCabinItem> items, string user);
    Task<CarVin> UpdBillNoHQAsync(CarVinProfileBillNoReq req, string user);
    Task<List<CarVin>> UpdMultiInvFactoryHQAsync(List<CarVinProfileInvFactoryItem> items, string user);
    Task<List<CarVin>> UpdMultiInvTransferredHQAsync(List<CarVinProfileInvTransferredItem> items, string user);
    Task<List<CarVin>> UpdMultiProfileHQAsync(List<CarVinProfileUpdateItem> items, string user);
    Task<PmtGuaranteeDetail> UpdateDateStartHQAsync(CarVinProfileDateStartReq req, string user);
    Task<List<CarVin>> UpdMultiFlagDocReqHQAsync(List<CarVinProfileFlagDocReqItem> items, string user);
    Task<byte[]> ExportExcelAsync(CarVinProfileSearchFilter filter);
}

public class CarVinProfileService(AppDbContext db) : ICarVinProfileService
{
    static CarVinProfileService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<CarVin>> SearchAsync(CarVinProfileSearchFilter f)
    {
        var q = db.CarVins.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var pat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.VIN, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DeclarationNo))
        {
            var pat = $"%{f.DeclarationNo.Trim()}%";
            q = q.Where(x => x.DeclarationNo != null && EF.Functions.Like(x.DeclarationNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            var vins = await db.CarCars.AsNoTracking().Where(c => EF.Functions.Like(c.CarId, pat) && c.VIN != null).Select(c => c.VIN!).ToListAsync();
            q = q.Where(x => vins.Contains(x.VIN));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var k = f.DealerCode.Trim();
            var vins = await db.CarCars.AsNoTracking().Where(c => c.DealerCode == k && c.VIN != null).Select(c => c.VIN!).ToListAsync();
            q = q.Where(x => vins.Contains(x.VIN));
        }
        if (f.MortageEndDateFrom.HasValue)
            q = q.Where(x => x.MortageEndDate.HasValue && x.MortageEndDate.Value >= f.MortageEndDateFrom.Value.Date);
        if (f.MortageEndDateTo.HasValue)
            q = q.Where(x => x.MortageEndDate.HasValue && x.MortageEndDate.Value <= f.MortageEndDateTo.Value.Date.AddDays(1).AddTicks(-1));
        if (f.PGDDateStartFrom.HasValue || f.PGDDateStartTo.HasValue || !string.IsNullOrWhiteSpace(f.DateStartStatus) || !string.IsNullOrWhiteSpace(f.GuaranteeStatus))
        {
            var gq = from gd in db.PmtGuaranteeDetails.AsNoTracking()
                     join g in db.PmtGuarantees.AsNoTracking() on gd.GuaranteeNo equals g.GuaranteeNo
                     join c in db.CarCars.AsNoTracking() on gd.CarId equals c.CarId
                     where c.VIN != null
                     select new { c.VIN, gd.DateStart, gd.GuaranteeDetailStatus, g.GuaranteeStatus };
            if (f.PGDDateStartFrom.HasValue) gq = gq.Where(x => x.DateStart.HasValue && x.DateStart.Value >= f.PGDDateStartFrom.Value.Date);
            if (f.PGDDateStartTo.HasValue) gq = gq.Where(x => x.DateStart.HasValue && x.DateStart.Value <= f.PGDDateStartTo.Value.Date.AddDays(1).AddTicks(-1));
            if (f.DateStartStatus == "1") gq = gq.Where(x => x.DateStart != null);
            else if (f.DateStartStatus == "0") gq = gq.Where(x => x.DateStart == null);
            if (!string.IsNullOrWhiteSpace(f.GuaranteeStatus))
            {
                var gs = f.GuaranteeStatus.Trim();
                gq = gq.Where(x => x.GuaranteeStatus == gs);
            }
            var vins = await gq.Select(x => x.VIN!).Distinct().ToListAsync();
            q = q.Where(x => vins.Contains(x.VIN));
        }
        if (f.FlagMortageEndDate == "1")
            q = q.Where(x => x.MortageEndDate != null);
        else if (f.FlagMortageEndDate == "0")
            q = q.Where(x => x.MortageEndDate == null);

        if (f.FlagInvoiceNoFactory == "1")
            q = q.Where(x => x.InvoiceNoFactory != null && x.InvoiceNoFactory != "");
        else if (f.FlagInvoiceNoFactory == "0")
            q = q.Where(x => x.InvoiceNoFactory == null || x.InvoiceNoFactory == "");

        if (!string.IsNullOrWhiteSpace(f.FlagDocReq))
        {
            var k = f.FlagDocReq.Trim();
            q = q.Where(x => x.FlagDocReq == k);
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.LogLUDateTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<CarVin>(items, total, idx, size);
    }

    public Task<CarVin?> GetByVinAsync(string vin)
    {
        var k = (vin ?? "").Trim();
        return db.CarVins.AsNoTracking().FirstOrDefaultAsync(x => x.VIN == k);
    }

    public async Task<List<CarVin>> UpdateMultiCabinHQAsync(List<CarVinProfileCabinItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.CarVINUpdateMulti_CarVINTableBlank", "Danh sách VIN cập nhật cabin trống.");

        var now = DateTime.UtcNow;
        var res = new List<CarVin>();
        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin))
                throw new CarDomainException("ErridNDMSSales.CarVINProfileUpdateMultiCabinHQ_InvalidInput", "VIN không được trống.");
            var v = await db.CarVins.FirstOrDefaultAsync(x => x.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

            if (item.CabinCertificateNo != null) v.CabinCertificateNo = item.CabinCertificateNo.Trim();
            if (item.CabinCertificateDate.HasValue) v.CabinCertificateDate = item.CabinCertificateDate.Value.Date;
            if (item.CabinCONo != null) v.CabinCONo = item.CabinCONo.Trim();
            if (item.CabinInvoiceNo != null) v.CabinInvoiceNo = item.CabinInvoiceNo.Trim();
            if (item.CabinInvoiceDate.HasValue) v.CabinInvoiceDate = item.CabinInvoiceDate.Value.Date;
            v.LogLUDateTime = now;
            v.LogLUBy = user;
            res.Add(v);
        }
        await db.SaveChangesAsync();
        return res;
    }

    public async Task<CarVin> UpdBillNoHQAsync(CarVinProfileBillNoReq req, string user)
    {
        var vin = (req.VIN ?? "").Trim();
        if (string.IsNullOrWhiteSpace(vin))
            throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdBillNoHQ_InvalidVIN", "VIN không được trống.");

        var v = await db.CarVins.FirstOrDefaultAsync(x => x.VIN == vin)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

        if (req.MortageEndDate.HasValue)
        {
            if (!v.MortageStartDate.HasValue)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Upd_BillNoAndMgrEndDate_InvalidMortageEndNull", $"VIN '{vin}' chưa có ngày giao tài sản (MortageStartDate).");
            if (req.MortageEndDate.Value.Date < v.MortageStartDate.Value.Date)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_Upd_BillNoAndMgrEndDate_InvalidMortageEnd", $"Ngày giao hồ sơ (MortageEndDate) không được nhỏ hơn MortageStartDate.");
            v.MortageEndDate = req.MortageEndDate.Value.Date;
        }
        if (req.BillNo != null) v.BillNo = req.BillNo.Trim();
        if (req.HandOverBankCode != null) v.HandOverBankCode = req.HandOverBankCode.Trim();
        v.LogLUDateTime = DateTime.UtcNow;
        v.LogLUBy = user;
        await db.SaveChangesAsync();
        return v;
    }

    public async Task<List<CarVin>> UpdMultiInvFactoryHQAsync(List<CarVinProfileInvFactoryItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdMulti_InvoiceFactory_CarVINTableBlank", "Danh sách VIN cập nhật hóa đơn nhà máy trống.");

        var now = DateTime.UtcNow;
        var res = new List<CarVin>();
        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin))
                throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdMultiInvFactoryHQ_InvalidVIN", "VIN không được trống.");
            if (string.IsNullOrWhiteSpace(item.InvoiceNoFactory))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdMulti_InvoiceFactory_CarVINTbl_InvalidInvoiceNoFactory", $"Số hóa đơn nhà máy cho VIN '{vin}' không được trống.");
            if (!item.InvoiceFactoryDate.HasValue)
                throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdMulti_InvoiceFactory_CarVINTbl_InvalidInvoiceFactoryDate", $"Ngày hóa đơn nhà máy cho VIN '{vin}' không được trống.");

            var v = await db.CarVins.FirstOrDefaultAsync(x => x.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

            v.InvoiceNoFactory = item.InvoiceNoFactory.Trim();
            v.InvoiceFactoryDate = item.InvoiceFactoryDate.Value.Date;
            if (item.InvoiceFactorySearch != null) v.InvoiceFactorySearch = item.InvoiceFactorySearch.Trim();
            if (item.InvoiceSpecName != null) v.InvoiceSpecName = item.InvoiceSpecName.Trim();
            v.LogLUDateTime = now;
            v.LogLUBy = user;
            res.Add(v);
        }
        await db.SaveChangesAsync();
        return res;
    }

    public async Task<List<CarVin>> UpdMultiInvTransferredHQAsync(List<CarVinProfileInvTransferredItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdMulti_InvoiceFactory_CarVINTableBlank", "Danh sách VIN cập nhật hóa đơn chuyển giao trống.");

        var now = DateTime.UtcNow;
        var res = new List<CarVin>();
        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin))
                throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdMultiInvTransferredHQ_InvalidVIN", "VIN không được trống.");
            var v = await db.CarVins.FirstOrDefaultAsync(x => x.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

            if (v.FlagisHTC == CarVinConst.FlagIsHtc.HTC && string.IsNullOrWhiteSpace(v.InvoiceNoFactory))
                throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdMulti_InvoiceTransferred_TCGInvoiceNotExist", $"VIN '{vin}' (HTC) chưa có hóa đơn nhà máy (InvoiceNoFactory).");

            if (item.InvoiceNoTransferred != null) v.InvoiceNoTransferred = item.InvoiceNoTransferred.Trim();
            if (item.InvoiceTransferredDate.HasValue) v.InvoiceTransferredDate = item.InvoiceTransferredDate.Value.Date;
            if (item.InvoiceTransferredSearch != null) v.InvoiceTransferredSearch = item.InvoiceTransferredSearch.Trim();
            v.LogLUDateTime = now;
            v.LogLUBy = user;
            res.Add(v);
        }
        await db.SaveChangesAsync();
        return res;
    }

    public async Task<List<CarVin>> UpdMultiProfileHQAsync(List<CarVinProfileUpdateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdMulti_Profile_CarVINTableBlank", "Danh sách VIN cập nhật hồ sơ trống.");

        var now = DateTime.UtcNow;
        var res = new List<CarVin>();
        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin))
                throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdMultiProfileHQ_InvalidVIN", "VIN không được trống.");
            var v = await db.CarVins.FirstOrDefaultAsync(x => x.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

            var start = item.MortageStartDate?.Date ?? v.MortageStartDate;
            var end = item.MortageEndDate?.Date ?? v.MortageEndDate;
            var redeem = item.RedeemDate?.Date ?? v.RedeemDate;

            if (end.HasValue && !start.HasValue)
                throw new CarDomainException("ErridNDMSSales.File_CarVINUpdate_InvalidMortageEndNull", $"VIN '{vin}' có MortageEndDate nhưng chưa có MortageStartDate.");
            if (start.HasValue && end.HasValue && end.Value < start.Value)
                throw new CarDomainException("ErridNDMSSales.File_CarVINUpdate_InvalidMortageEnd", $"VIN '{vin}' có MortageEndDate < MortageStartDate.");
            if (redeem.HasValue && !start.HasValue)
                throw new CarDomainException("ErridNDMSSales.CarVINUpdate_InvalidRedeemDateBecauseMortageStartDateIsNull", $"VIN '{vin}' có RedeemDate nhưng chưa có MortageStartDate.");
            if (start.HasValue && redeem.HasValue && redeem.Value < start.Value)
                throw new CarDomainException("ErridNDMSSales.CarVINUpdate_InvalidRedeemDate", $"VIN '{vin}' có RedeemDate < MortageStartDate.");

            if (item.CQNo != null) v.CQNo = item.CQNo.Trim();
            if (item.CONo != null) v.CONo = item.CONo.Trim();
            if (item.MortageBankCode != null) v.MortageBankCode = item.MortageBankCode.Trim();
            if (item.MortageStartDate.HasValue) v.MortageStartDate = item.MortageStartDate.Value.Date;
            if (item.MortageEndDate.HasValue) v.MortageEndDate = item.MortageEndDate.Value.Date;
            if (item.RedeemDate.HasValue) v.RedeemDate = item.RedeemDate.Value.Date;
            v.LogLUDateTime = now;
            v.LogLUBy = user;
            res.Add(v);
        }
        await db.SaveChangesAsync();
        return res;
    }

    public async Task<PmtGuaranteeDetail> UpdateDateStartHQAsync(CarVinProfileDateStartReq req, string user)
    {
        var grtNo = (req.GuaranteeNo ?? "").Trim();
        var carId = (req.CarId ?? "").Trim();
        if (string.IsNullOrWhiteSpace(grtNo))
            throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdateDateStartHQ_GuaranteeNoNullOrEmpty", "GuaranteeNo không được trống.");
        if (string.IsNullOrWhiteSpace(carId))
            throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdateDateStartHQ_CarIdNullOrEmpty", "CarId không được trống.");
        if (!req.GuaranteeValueNew.HasValue)
            throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdateDateStartHQ_GuaranteeValueNewNullOrEmpty", "GuaranteeValueNew không được trống.");
        if (req.GuaranteeValueNew.Value < 0)
            throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdateDateStartHQ_GuaranteeValueNewLessThanZero", "GuaranteeValueNew không được nhỏ hơn 0.");
        if (!req.DateExpired.HasValue)
            throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdateDateStartHQ_DateExpiredNullOrEmpty", "DateExpired không được trống.");
        if (req.FlagDtlDiscount != CarVinConst.Flag.Active && req.FlagDtlDiscount != CarVinConst.Flag.Inactive)
            throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdateDateStartHQ_InvalidFlagDtlDiscount", "FlagDtlDiscount phải là '0' hoặc '1'.");

        var dtl = await db.PmtGuaranteeDetails.FirstOrDefaultAsync(x => x.GuaranteeNo == grtNo && x.CarId == carId)
            ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_PaymentGuaranteeDetailNotFound", $"Không tìm thấy chi tiết bảo lãnh '{grtNo} / {carId}'.", 404);

        dtl.GuaranteeValue = req.GuaranteeValueNew.Value;
        dtl.DateExpired = req.DateExpired.Value.Date;
        if (req.DateStart.HasValue) dtl.DateStart = req.DateStart.Value.Date;
        dtl.LogLUDateTime = DateTime.UtcNow;
        dtl.LogLUBy = user;
        await db.SaveChangesAsync();
        return dtl;
    }

    public async Task<List<CarVin>> UpdMultiFlagDocReqHQAsync(List<CarVinProfileFlagDocReqItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Car_VIN_UpdMulti_FlagDocReq_TableCar_VINBlank", "Danh sách VIN cập nhật FlagDocReq trống.");

        var now = DateTime.UtcNow;
        var res = new List<CarVin>();
        foreach (var item in items)
        {
            var vin = (item.VIN ?? "").Trim();
            if (string.IsNullOrWhiteSpace(vin))
                throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdMultiFlagDocReqHQ_InvalidVIN", "VIN không được trống.");
            if (item.FlagDocReq != CarVinConst.Flag.Active && item.FlagDocReq != CarVinConst.Flag.Inactive)
                throw new CarDomainException("ErridNDMSSales.CarVINProfile_UpdMultiFlagDocReqHQ_InvalidFlagDocReq", "FlagDocReq phải là '0' hoặc '1'.");

            var v = await db.CarVins.FirstOrDefaultAsync(x => x.VIN == vin)
                ?? throw new CarDomainException("ErridNDMSSales.CommonAppData_CarVINNotFound", $"Không tìm thấy VIN '{vin}'.", 404);

            v.FlagDocReq = item.FlagDocReq;
            v.LogLUDateTime = now;
            v.LogLUBy = user;
            res.Add(v);
        }
        await db.SaveChangesAsync();
        return res;
    }

    public async Task<byte[]> ExportExcelAsync(CarVinProfileSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("Car_VINProfile");
        string[] h = ["VIN", "ModelCode", "DeclarationNo", "CQNo", "CONo", "MortageBankCode", "MortageStartDate", "MortageEndDate", "BillNo", "InvoiceNoFactory", "InvoiceNoTransferred", "CabinCertificateNo", "FlagDocReq"];
        for (int c = 0; c < h.Length; c++) ws.Cells[1, c + 1].Value = h[c];
        int r = 2;
        foreach (var v in res.Items)
        {
            ws.Cells[r, 1].Value = v.VIN;
            ws.Cells[r, 2].Value = v.ModelCode;
            ws.Cells[r, 3].Value = v.DeclarationNo;
            ws.Cells[r, 4].Value = v.CQNo;
            ws.Cells[r, 5].Value = v.CONo;
            ws.Cells[r, 6].Value = v.MortageBankCode;
            ws.Cells[r, 7].Value = v.MortageStartDate?.ToString("yyyy-MM-dd");
            ws.Cells[r, 8].Value = v.MortageEndDate?.ToString("yyyy-MM-dd");
            ws.Cells[r, 9].Value = v.BillNo;
            ws.Cells[r, 10].Value = v.InvoiceNoFactory;
            ws.Cells[r, 11].Value = v.InvoiceNoTransferred;
            ws.Cells[r, 12].Value = v.CabinCertificateNo;
            ws.Cells[r, 13].Value = v.FlagDocReq;
            r++;
        }
        return pkg.GetAsByteArray();
    }
}
