using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>
/// Bộ lọc tìm kiếm DLS_Deal — port 1:1 từ DlsDealController.Search (strWhereClause_DLS_Deal).
/// Exact `=` cho tra mã (DealNo, CarId, ModelCode, DealType, DealerCodeBuyer, SalesType, CustomerCode, CtrCarId, DeliveryStatus, DealerSaleCode, FlagDataWH);
/// EF.Functions.Like cho DealNoUser, VIN, BuyerFullName, CusInvoiceNo.
/// </summary>
public class DlsDealSearchFilter
{
    public string? DealNo { get; set; }
    public string? DealNoUser { get; set; }
    public string? CarId { get; set; }
    public string? VIN { get; set; }
    public string? ModelCode { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public DateTime? DeliveryDateFrom { get; set; }
    public DateTime? DeliveryDateTo { get; set; }
    public string? DealType { get; set; }
    public string? DealerCodeBuyer { get; set; }
    public string? DealerCode { get; set; }
    public string? SalesType { get; set; }
    public string? CustomerCode { get; set; }
    public string? BuyerFullName { get; set; }
    public string? CusInvoiceNo { get; set; }
    public DateTime? CusInvoiceDateFrom { get; set; }
    public DateTime? CusInvoiceDateTo { get; set; }
    public string? CtrCarId { get; set; }
    public string? DeliveryStatus { get; set; }
    public string? DealerSaleCode { get; set; }
    public string? FlagDataWH { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class DlsDealDetailInputItem
{
    public string CarId { get; set; } = "";
    public string CtrCarId { get; set; } = "";
    public decimal Price { get; set; }
    public string? PlateNo { get; set; }
    public string? CusInvoiceNo { get; set; }
    public DateTime? CusInvoiceDate { get; set; }
    public string? OS_HDDT_InvoiceCode { get; set; }
    public string? OS_HDDT_InvoiceLink { get; set; }
}

public class DlsDealAttachInputItem
{
    public string? FileName { get; set; }
    public string? DlsFileName { get; set; }
    public string? FileUrl { get; set; }
    public string? DlsFileType { get; set; }
    public string? DlsRemark { get; set; }
}

public class DlsDealCreateReq
{
    public string? DealNo { get; set; }
    public string DealerCode { get; set; } = "";
    public string? DealerName { get; set; }
    public string? AreaNameDealer { get; set; }
    public string? DealerCodeBuyer { get; set; }
    public string? DealNoUser { get; set; }
    public string? DlrContractNo { get; set; }
    public string SalesType { get; set; } = DlsDealConst.SalesType.RetailNormal;
    public DateTime DealDate { get; set; } = DateTime.Today;
    public string? SMCode { get; set; }
    public string? DealerSaleCode { get; set; }
    public string? DealerSaleName { get; set; }
    public string? CustomerCodeBuyer { get; set; }
    public string? BuyerName { get; set; }
    public string? BuyerPhone { get; set; }
    public string? BuyerAddress { get; set; }
    public string? BuyerProvince { get; set; }
    public string? BuyerDistrictName { get; set; }
    public string? AreaNameCus { get; set; }
    public string? BuyerGender { get; set; }
    public string? BuyerDOB { get; set; }
    public string? CustomerCodeHolder { get; set; }
    public string? HolderName { get; set; }
    public string? HolderPhone { get; set; }
    public string? HolderAddress { get; set; }
    public string? HolderProvince { get; set; }
    public string? CustomerCodeDriver { get; set; }
    public string? DriverName { get; set; }
    public string? DriverPhone { get; set; }
    public string? DriverAddress { get; set; }
    public string? DriverProvince { get; set; }
    public bool FlagPDIEnabled { get; set; } = true;
    public string? FlagPDI { get; set; }
    public string? ReasonNotPDI { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public List<DlsDealDetailInputItem> Details { get; set; } = [];
    public List<DlsDealAttachInputItem>? AttachFilesBill { get; set; }
    public List<DlsDealAttachInputItem>? AttachFilesInsurrance { get; set; }
}

/// <summary>DTO cập nhật từng phần DLS_Deal (nullable chống wipe cột khi partial PUT / MVC Edit).</summary>
public class DlsDealUpdateReq
{
    public string? DealerCodeBuyer { get; set; }
    public string? DealNoUser { get; set; }
    public string? DlrContractNo { get; set; }
    public string? SalesType { get; set; }
    public DateTime? DealDate { get; set; }
    public string? SMCode { get; set; }
    public string? DealerSaleCode { get; set; }
    public string? DealerSaleName { get; set; }
    public string? CustomerCodeBuyer { get; set; }
    public string? BuyerName { get; set; }
    public string? BuyerPhone { get; set; }
    public string? BuyerAddress { get; set; }
    public string? BuyerProvince { get; set; }
    public string? CustomerCodeHolder { get; set; }
    public string? HolderName { get; set; }
    public string? HolderPhone { get; set; }
    public string? HolderAddress { get; set; }
    public string? CustomerCodeDriver { get; set; }
    public string? DriverName { get; set; }
    public string? DriverPhone { get; set; }
    public string? DriverAddress { get; set; }
    public bool? FlagPDIEnabled { get; set; }
    public string? FlagPDI { get; set; }
    public string? ReasonNotPDI { get; set; }
    public string? BankCode { get; set; }
    public string? BankName { get; set; }
    public string? CtmCareRemark { get; set; }
}

public record DlsDealApproveReq(string CarId, string FlagPDI, string? ReasonNotPDI, DateTime? DeliveryDate = null);
public record DlsDealUpdDeliveryDateItem(string DealNo, string CarId, DateTime DeliveryDate);
public record DlsDealUpdPlateNoReq(string CarId, string PlateNo);
public record DlsDealUpdCusInvoiceReq(string CarId, string CusInvoiceNo, DateTime? CusInvoiceDate, string? OS_HDDT_InvoiceCode, string? OS_HDDT_InvoiceLink);
public record DlsDealMultiCustomerItem(string DealNo, string? CustomerCodeBuyer, string? CustomerCodeHolder, string? CustomerCodeDriver);
public record DlsDealMultiPlateNoItem(string DealNo, string CarId, string PlateNo);
public record DlsDealMultiSalesTypeItem(string DealNo, string SalesType);
public record DlsDealMultiDealDateItem(string DealNo, DateTime DealDate);
public record DlsDealMultiCtmCareItem(string DealNo, string CtmCareFlag, string? CtmCareRemark);

public interface IDlsDealService
{
    Task<string> GetSeqForDlsDealAsync();
    Task<PagedResult<DlsDeal>> SearchAsync(DlsDealSearchFilter filter);
    Task<PagedResult<DlsDeal>> SearchForSyncCustomerCarAsync(string? dealNo, string? carId, string? vin, int pageIndex = 0, int pageSize = 50);
    Task<DlsDeal?> GetByIdAsync(int id);
    Task<DlsDeal?> GetByDealNoAsync(string dealNo);

    Task<DlsDeal> CreateDLAsync(DlsDealCreateReq req, string user);
    Task<DlsDeal> CreateHQAsync(DlsDealCreateReq req, string user);
    Task<DlsDeal> UpdateCustomerCodeDriverAsync(string dealNo, DlsDealUpdateReq req, string user);
    Task<DlsDeal> ApproveAsync(string dealNo, DlsDealApproveReq req, string user);
    Task<DlsDeal> CancelAsync(string dealNo, string user);
    Task DeleteDLAsync(string dealNo, string user);
    Task DeleteAdminHQAsync(string dealNo, string user);

    Task<DlsDealDetail> UpdateDtlDeliveryDateHQAsync(string dealNo, string carId, DateTime deliveryDate, string user);
    Task<int> UpdDeliveryDateAsync(List<DlsDealUpdDeliveryDateItem> items, string user);
    Task<DlsDealDetail> UpdateDtlPlateNoAsync(string dealNo, DlsDealUpdPlateNoReq req, string user);
    Task<DlsDealDetail> UpdateDtlCusInvoiceNoAsync(string dealNo, DlsDealUpdCusInvoiceReq req, string user);
    Task<List<DlsDealAttachFile>> UpdateDealAttachFileAsync(string dealNo, string fileType, List<DlsDealAttachInputItem> files, string user);

    Task<int> UpdateMultiCustomerCodeAsync(List<DlsDealMultiCustomerItem> items, string user);
    Task<int> UpdateMultiPlateNoAsync(List<DlsDealMultiPlateNoItem> items, string user);
    Task<int> UpdateMultiSalesTypeAsync(List<DlsDealMultiSalesTypeItem> items, string user);
    Task<int> UpdateDtlMultiDealDateAsync(List<DlsDealMultiDealDateItem> items, string user);
    Task<int> UpdateMultiCtmCareInfHQAsync(List<DlsDealMultiCtmCareItem> items, string user);
    Task<string> PushCarSvCustomerCarHQAsync(string dealNo, string user);

    Task<byte[]> ExportExcelAsync(DlsDealSearchFilter filter);
    byte[] ExportTplUpdateMulti();
    byte[] ExportTplUpdateMultiPlateNo();
    Task<List<DlsDealMultiCustomerItem>> ImportForUpdateMultiAsync(Stream stream, string user);
    Task<List<DlsDealMultiPlateNoItem>> ImportForUpdateMultiPlateNoAsync(Stream stream, string user);
}

public class DlsDealService(AppDbContext db) : IDlsDealService
{
    static DlsDealService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<string> GetSeqForDlsDealAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}DEAL";
        var existing = await db.DlsDeals.AsNoTracking()
            .Where(x => EF.Functions.Like(x.DealNo, $"{prefix}%"))
            .Select(x => x.DealNo)
            .ToListAsync();
        var max = 0;
        foreach (var no in existing)
        {
            if (no.Length > prefix.Length && int.TryParse(no[prefix.Length..], out var n) && n > max)
                max = n;
        }
        return $"{prefix}{max + 1:D5}";
    }

    public async Task<PagedResult<DlsDeal>> SearchAsync(DlsDealSearchFilter f)
    {
        var q = db.DlsDeals.AsNoTracking()
            .Include(x => x.Details)
            .Include(x => x.AttachFiles)
            .AsQueryable();

        // Toán tử tìm kiếm chuẩn nguồn DlsDealController.cs:7234-7311
        if (!string.IsNullOrWhiteSpace(f.DealNo))
        {
            var pat = $"%{f.DealNo.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DealNo, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealNoUser))
        {
            var pat = $"%{f.DealNoUser.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.DealNoUser ?? "", pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode == dc);
        }
        if (!string.IsNullOrWhiteSpace(f.DealType))
        {
            var dt = f.DealType.Trim();
            if (dt == DlsDealConst.DealType.DealToDealer)
            {
                q = !string.IsNullOrWhiteSpace(f.DealerCodeBuyer)
                    ? q.Where(x => x.DealerCodeBuyer == f.DealerCodeBuyer.Trim())
                    : q.Where(x => x.DealerCodeBuyer != null && x.DealerCodeBuyer != "");
            }
            else if (dt == DlsDealConst.DealType.DealToCustomer)
            {
                q = q.Where(x => x.DealerCodeBuyer == null || x.DealerCodeBuyer == "");
            }
        }
        else if (!string.IsNullOrWhiteSpace(f.DealerCodeBuyer))
        {
            var buyerDealer = f.DealerCodeBuyer.Trim();
            q = q.Where(x => x.DealerCodeBuyer == buyerDealer);
        }
        if (!string.IsNullOrWhiteSpace(f.SalesType))
        {
            var sts = f.SalesType.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            q = sts.Length == 1
                ? q.Where(x => x.SalesType == sts[0])
                : q.Where(x => sts.Contains(x.SalesType));
        }
        if (!string.IsNullOrWhiteSpace(f.CustomerCode))
        {
            var pat = $"%{f.CustomerCode.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.CustomerCodeBuyer ?? "", pat)
                || EF.Functions.Like(x.CustomerCodeHolder ?? "", pat)
                || EF.Functions.Like(x.CustomerCodeDriver ?? "", pat));
        }
        if (!string.IsNullOrWhiteSpace(f.BuyerFullName))
        {
            var pat = $"%{f.BuyerFullName.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.BuyerName ?? "", pat) || EF.Functions.Like(x.HolderName ?? "", pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerSaleCode))
        {
            var dsc = f.DealerSaleCode.Trim();
            q = q.Where(x => x.DealerSaleCode == dsc);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagDataWH))
        {
            var wh = f.FlagDataWH.Trim();
            q = q.Where(x => x.FlagDataWH == wh);
        }
        if (f.CreatedDateFrom.HasValue)
            q = q.Where(x => x.CreatedDate >= f.CreatedDateFrom.Value.Date);
        if (f.CreatedDateTo.HasValue)
            q = q.Where(x => x.CreatedDate < f.CreatedDateTo.Value.Date.AddDays(1));

        // Bộ lọc trên bảng chi tiết DLS_DealDetail
        if (!string.IsNullOrWhiteSpace(f.CarId))
        {
            var pat = $"%{f.CarId.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CarId, pat)));
        }
        if (!string.IsNullOrWhiteSpace(f.CtrCarId))
        {
            var ctrCarId = f.CtrCarId.Trim();
            q = q.Where(x => x.Details.Any(d => d.CtrCarId == ctrCarId));
        }
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var modelCode = f.ModelCode.Trim();
            q = q.Where(x => x.Details.Any(d => d.ModelCode == modelCode));
        }
        if (!string.IsNullOrWhiteSpace(f.VIN))
        {
            var vinPat = $"%{f.VIN.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.VIN ?? "", vinPat)));
        }
        if (!string.IsNullOrWhiteSpace(f.DeliveryStatus))
        {
            var ds = f.DeliveryStatus.Trim();
            q = q.Where(x => x.Details.Any(d => d.DeliveryStatus == ds));
        }
        if (!string.IsNullOrWhiteSpace(f.CusInvoiceNo))
        {
            var invPat = $"%{f.CusInvoiceNo.Trim()}%";
            q = q.Where(x => x.Details.Any(d => EF.Functions.Like(d.CusInvoiceNo ?? "", invPat)));
        }
        if (f.DeliveryDateFrom.HasValue)
            q = q.Where(x => x.Details.Any(d => d.DeliveryDate >= f.DeliveryDateFrom.Value.Date));
        if (f.DeliveryDateTo.HasValue)
            q = q.Where(x => x.Details.Any(d => d.DeliveryDate < f.DeliveryDateTo.Value.Date.AddDays(1)));
        if (f.CusInvoiceDateFrom.HasValue)
            q = q.Where(x => x.Details.Any(d => d.CusInvoiceDate >= f.CusInvoiceDateFrom.Value.Date));
        if (f.CusInvoiceDateTo.HasValue)
            q = q.Where(x => x.Details.Any(d => d.CusInvoiceDate < f.CusInvoiceDateTo.Value.Date.AddDays(1)));

        var total = await q.CountAsync();
        var pageIndex = Math.Max(0, f.PageIndex);
        var pageSize = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 500);
        var items = await q.OrderByDescending(x => x.CreatedDate).ThenByDescending(x => x.Id)
            .Skip(pageIndex * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

        return new PagedResult<DlsDeal>(items, total, pageIndex, pageSize);
    }

    public Task<PagedResult<DlsDeal>> SearchForSyncCustomerCarAsync(string? dealNo, string? carId, string? vin, int pageIndex = 0, int pageSize = 50)
        => SearchAsync(new DlsDealSearchFilter
        {
            DealNo = dealNo,
            CarId = carId,
            VIN = vin,
            PageIndex = pageIndex,
            PageSize = pageSize
        });

    public Task<DlsDeal?> GetByIdAsync(int id)
        => db.DlsDeals
            .Include(x => x.Details)
            .Include(x => x.AttachFiles)
            .FirstOrDefaultAsync(x => x.Id == id);

    public Task<DlsDeal?> GetByDealNoAsync(string dealNo)
        => db.DlsDeals
            .Include(x => x.Details)
            .Include(x => x.AttachFiles)
            .FirstOrDefaultAsync(x => x.DealNo == dealNo.Trim());

    public Task<DlsDeal> CreateDLAsync(DlsDealCreateReq req, string user)
        => CreateCoreAsync(req, user, isHq: false);

    public Task<DlsDeal> CreateHQAsync(DlsDealCreateReq req, string user)
        => CreateCoreAsync(req, user, isHq: true);

    private async Task<DlsDeal> CreateCoreAsync(DlsDealCreateReq req, string user, bool isHq)
    {
        if (string.IsNullOrWhiteSpace(req.SalesType))
            throw new CarDomainException(
                isHq ? "ErridNDMSSales.DLSDeal_CreateHQ_SalesTypeNullOrEmpty" : "ErridNDMSSales.DLSDeal_CreateDL_SalesTypeNullOrEmpty",
                "Kiểu bán lẻ (SalesType) không được để trống.", 400);

        if (string.IsNullOrWhiteSpace(req.DealerCode))
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Create_InvalidInput", "Mã đại lý (DealerCode) không được để trống.", 400);

        var flagPdi = ResolveFlagPdi(req.FlagPDI, req.FlagPDIEnabled);
        if (flagPdi == CarVinConst.Flag.Inactive && string.IsNullOrWhiteSpace(req.ReasonNotPDI))
            throw new CarDomainException(
                isHq ? "ErridNDMSSales.DLSDeal_CreateHQ_ReasonNotPDINullOrEmpty" : "ErridNDMSSales.DLSDeal_CreateDL_ReasonNotPDINullOrEmpty",
                "Phải nhập Lý do không thực hiện PDI (ReasonNotPDI) khi FlagPDI = 0.", 400);

        var dealNo = string.IsNullOrWhiteSpace(req.DealNo) ? await GetSeqForDlsDealAsync() : req.DealNo.Trim();
        if (await db.DlsDeals.AnyAsync(x => x.DealNo == dealNo))
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealExist", $"Mã giao dịch '{dealNo}' đã tồn tại.", 409);

        var inputDetails = (req.Details ?? []).Where(d => !string.IsNullOrWhiteSpace(d.CarId)).ToList();
        if (inputDetails.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Create_TableDetailBeBlank", "Danh sách xe trong giao dịch (DLS_DealDetail) không được rỗng.", 400);

        var seenCars = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenCtrCars = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var now = DateTime.Now;
        var builtDetails = new List<DlsDealDetail>();

        foreach (var d in inputDetails)
        {
            var carId = d.CarId.Trim();
            if (!seenCars.Add(carId))
                throw new CarDomainException("ErridNDMSSales.DLS_Deal_Create_DuplicateKeyDetail", $"Trùng mã xe '{carId}' trong chi tiết giao dịch.", 400);

            if (string.IsNullOrWhiteSpace(d.CtrCarId))
                throw new CarDomainException("ErridNDMSSales.DLS_Deal_Create_InvalidCtrCarId", $"Mã xe hợp đồng (CtrCarId) của xe '{carId}' không được để trống.", 400);

            var ctrCarId = d.CtrCarId.Trim();
            if (!seenCtrCars.Add(ctrCarId))
                throw new CarDomainException("ErridNDMSSales.DLS_Deal_Create_DuplicateCtrCarId", $"Trùng mã xe hợp đồng '{ctrCarId}'.", 400);

            var car = await db.CarCars.FirstOrDefaultAsync(x => x.CarId == carId)
                ?? throw new CarDomainException("ErridNDMSSales.CmApp_DealerSales_CarIdNotFound", $"Không tìm thấy mã xe '{carId}' trong Car_Car.", 404);

            if (car.FlagActive != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.CmApp_DealerSales_CarInvalidFlagActive", $"Xe '{carId}' đã bị hủy (FlagActive='0').", 409);

            // Xe phải thuộc đúng đại lý bán và đã được giao về kho đại lý (LXX đã duyệt cấp 2 / đã nhận xe)
            if (!string.Equals(car.DealerCode, req.DealerCode.Trim(), StringComparison.OrdinalIgnoreCase))
                throw new CarDomainException("ErridNDMSSales.CmApp_DealerSales_CarDealerAccessDeny", $"Xe '{carId}' thuộc đại lý '{car.DealerCode}', không thuộc đại lý bán '{req.DealerCode.Trim()}'.", 409);
            if (car.DeliveryStatus != CarCarConst.Stage.Approved && car.DeliveryStatus != CarCarConst.Stage.Finished)
                throw new CarDomainException("ErridNDMSSales.CmApp_DealerSales_CarNotDeliveredToDealer", $"Xe '{carId}' chưa được giao về kho đại lý (trạng thái giao xe '{car.DeliveryStatus}'), không thể tạo giao dịch bán lẻ.", 409);

            // Guard không cho cùng CarId nằm trong 2 deal hiện hành chưa hủy
            var dupDeal = await db.DlsDealDetails.AsNoTracking()
                .AnyAsync(x => x.CarId == carId && x.FlagCurrent == CarVinConst.Flag.Active && x.DeliveryStatus != DlsDealConst.DeliveryStatus.Cancel);
            if (dupDeal)
                throw new CarDomainException("ErridNDMSSales.CmApp_DealerSales_CarIdExisting", $"Xe '{carId}' đã thuộc giao dịch bán lẻ hiện hành khác.", 409);

            // Kiểm tra trùng biển số nếu có nhập ngay khi tạo
            if (!string.IsNullOrWhiteSpace(d.PlateNo))
            {
                var plate = d.PlateNo.Trim();
                if (await db.DlsDealDetails.AnyAsync(x => x.PlateNo == plate && x.CarId != carId))
                    throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_NormalInfo_ExistPlateNo", $"Biển số '{plate}' đã tồn tại trên hệ thống.", 409);
            }

            var vin = string.IsNullOrWhiteSpace(car.VIN)
                ? null
                : await db.CarVins.AsNoTracking().FirstOrDefaultAsync(v => v.VIN == car.VIN);

            var price = d.Price > 0 ? d.Price : car.UnitPriceActual;
            DateTime? warrantyDate = d.CusInvoiceDate;
            DateTime? warrantyExpires = warrantyDate?.AddYears(3);

            builtDetails.Add(new DlsDealDetail
            {
                DealNo = dealNo,
                CarId = carId,
                CtrCarId = ctrCarId,
                VIN = car.VIN,
                ModelCode = car.ModelCode,
                SpecCode = car.SpecCode,
                SpecDescription = car.SpecDescription,
                ActualSpec = vin?.ActualSpec ?? car.SpecCode,
                ColorCode = vin?.ColorCode ?? car.ColorCode,
                PlateNo = d.PlateNo?.Trim(),
                Price = price,
                UnitPrice = car.UnitPriceActual,
                DeliveryDate = null,
                DeliveryStatus = DlsDealConst.DeliveryStatus.Pending,
                FlagCurrent = CarVinConst.Flag.Active,
                CusInvoiceNo = d.CusInvoiceNo?.Trim(),
                CusInvoiceDate = d.CusInvoiceDate,
                OS_HDDT_InvoiceCode = d.OS_HDDT_InvoiceCode?.Trim(),
                OS_HDDT_InvoiceLink = d.OS_HDDT_InvoiceLink?.Trim(),
                WarrantyDate = warrantyDate,
                WarrantyExpiresDate = warrantyExpires,
                WarrantyKM = 100000,
                COYear = vin?.VINYear,
                LogLUDateTime = now,
                LogLUBy = user
            });

            // Lưu ý: KHÔNG ghi Car_Car.DeliveryStatus — cột này thuộc Lệnh xuất xe. Trạng thái bán lẻ nằm ở DLS_DealDetail.DeliveryStatus.
        }

        var attachFiles = new List<DlsDealAttachFile>();
        var idx = 0;
        foreach (var f in req.AttachFilesBill ?? [])
        {
            if (string.IsNullOrWhiteSpace(f.FileName) && string.IsNullOrWhiteSpace(f.DlsFileName)) continue;
            attachFiles.Add(new DlsDealAttachFile
            {
                DealNo = dealNo,
                FileIndex = ++idx,
                FileName = f.FileName?.Trim(),
                DlsFileName = f.DlsFileName?.Trim() ?? f.FileName?.Trim(),
                FileUrl = f.FileUrl?.Trim(),
                DlsFileType = DlsDealConst.AttachFileType.Bill,
                DlsRemark = f.DlsRemark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }
        foreach (var f in req.AttachFilesInsurrance ?? [])
        {
            if (string.IsNullOrWhiteSpace(f.FileName) && string.IsNullOrWhiteSpace(f.DlsFileName)) continue;
            attachFiles.Add(new DlsDealAttachFile
            {
                DealNo = dealNo,
                FileIndex = ++idx,
                FileName = f.FileName?.Trim(),
                DlsFileName = f.DlsFileName?.Trim() ?? f.FileName?.Trim(),
                FileUrl = f.FileUrl?.Trim(),
                DlsFileType = DlsDealConst.AttachFileType.Insurance,
                DlsRemark = f.DlsRemark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        var bankCode = string.IsNullOrWhiteSpace(req.BankCode) ? null : req.BankCode.Trim();
        var deal = new DlsDeal
        {
            DealNo = dealNo,
            DealerCode = req.DealerCode.Trim(),
            DealerName = req.DealerName?.Trim(),
            AreaNameDealer = req.AreaNameDealer?.Trim(),
            DealerCodeBuyer = string.IsNullOrWhiteSpace(req.DealerCodeBuyer) ? null : req.DealerCodeBuyer.Trim(),
            DealNoUser = req.DealNoUser?.Trim(),
            DlrContractNo = req.DlrContractNo?.Trim(),
            SalesType = req.SalesType.Trim(),
            DealDate = req.DealDate == default ? DateTime.Today : req.DealDate,
            SMCode = req.SMCode?.Trim(),
            DealerSaleCode = req.DealerSaleCode?.Trim(),
            DealerSaleName = req.DealerSaleName?.Trim(),
            CustomerCodeBuyer = req.CustomerCodeBuyer?.Trim(),
            BuyerName = req.BuyerName?.Trim(),
            BuyerPhone = req.BuyerPhone?.Trim(),
            BuyerAddress = req.BuyerAddress?.Trim(),
            BuyerProvince = req.BuyerProvince?.Trim(),
            BuyerDistrictName = req.BuyerDistrictName?.Trim(),
            AreaNameCus = req.AreaNameCus?.Trim(),
            BuyerGender = req.BuyerGender?.Trim(),
            BuyerDOB = req.BuyerDOB?.Trim(),
            CustomerCodeHolder = req.CustomerCodeHolder?.Trim(),
            HolderName = req.HolderName?.Trim(),
            HolderPhone = req.HolderPhone?.Trim(),
            HolderAddress = req.HolderAddress?.Trim(),
            HolderProvince = req.HolderProvince?.Trim(),
            CustomerCodeDriver = req.CustomerCodeDriver?.Trim(),
            DriverName = req.DriverName?.Trim(),
            DriverPhone = req.DriverPhone?.Trim(),
            DriverAddress = req.DriverAddress?.Trim(),
            DriverProvince = req.DriverProvince?.Trim(),
            FlagPDI = flagPdi,
            ReasonNotPDI = flagPdi == CarVinConst.Flag.Inactive ? req.ReasonNotPDI?.Trim() : null,
            BankCode = bankCode,
            BankName = req.BankName?.Trim(),
            PmtType = string.IsNullOrEmpty(bankCode) ? "Trả thẳng" : "Trả góp",
            FlagInitDeal = CarVinConst.Flag.Inactive,
            CtmCareFlag = CarVinConst.Flag.Inactive,
            CreatedDate = now,
            CreatedBy = user,
            LogLUDateTime = now,
            LogLUBy = user,
            Details = builtDetails,
            AttachFiles = attachFiles
        };

        db.DlsDeals.Add(deal);
        await db.SaveChangesAsync();
        return deal;
    }

    public async Task<DlsDeal> UpdateCustomerCodeDriverAsync(string dealNo, DlsDealUpdateReq req, string user)
    {
        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        if (deal.CtmCareFlag == CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_InvalidCtmCareFlag", $"Giao dịch '{dealNo}' đã kiểm chứng, không được sửa thông tin khách hàng.", 409);

        // Partial update — KHÔNG wipe cột khi field trong req là null
        if (req.DealerCodeBuyer != null) deal.DealerCodeBuyer = string.IsNullOrWhiteSpace(req.DealerCodeBuyer) ? null : req.DealerCodeBuyer.Trim();
        if (req.DealNoUser != null) deal.DealNoUser = req.DealNoUser.Trim();
        if (req.DlrContractNo != null) deal.DlrContractNo = req.DlrContractNo.Trim();
        if (req.SalesType != null) deal.SalesType = req.SalesType.Trim();
        if (req.DealDate.HasValue) deal.DealDate = req.DealDate.Value;
        if (req.SMCode != null) deal.SMCode = req.SMCode.Trim();
        if (req.DealerSaleCode != null) deal.DealerSaleCode = req.DealerSaleCode.Trim();
        if (req.DealerSaleName != null) deal.DealerSaleName = req.DealerSaleName.Trim();

        if (req.CustomerCodeBuyer != null) deal.CustomerCodeBuyer = req.CustomerCodeBuyer.Trim();
        if (req.BuyerName != null) deal.BuyerName = req.BuyerName.Trim();
        if (req.BuyerPhone != null) deal.BuyerPhone = req.BuyerPhone.Trim();
        if (req.BuyerAddress != null) deal.BuyerAddress = req.BuyerAddress.Trim();
        if (req.BuyerProvince != null) deal.BuyerProvince = req.BuyerProvince.Trim();

        if (req.CustomerCodeHolder != null) deal.CustomerCodeHolder = req.CustomerCodeHolder.Trim();
        if (req.HolderName != null) deal.HolderName = req.HolderName.Trim();
        if (req.HolderPhone != null) deal.HolderPhone = req.HolderPhone.Trim();
        if (req.HolderAddress != null) deal.HolderAddress = req.HolderAddress.Trim();

        if (req.CustomerCodeDriver != null) deal.CustomerCodeDriver = req.CustomerCodeDriver.Trim();
        if (req.DriverName != null) deal.DriverName = req.DriverName.Trim();
        if (req.DriverPhone != null) deal.DriverPhone = req.DriverPhone.Trim();
        if (req.DriverAddress != null) deal.DriverAddress = req.DriverAddress.Trim();

        if (req.FlagPDI != null || req.FlagPDIEnabled.HasValue)
        {
            var flagPdi = ResolveFlagPdi(req.FlagPDI, req.FlagPDIEnabled);
            if (flagPdi == CarVinConst.Flag.Inactive && string.IsNullOrWhiteSpace(req.ReasonNotPDI ?? deal.ReasonNotPDI))
                throw new CarDomainException("ErridNDMSSales.DLSDeal_CreateDL_ReasonNotPDINullOrEmpty", "Phải nhập Lý do không PDI khi FlagPDI = 0.", 400);
            deal.FlagPDI = flagPdi;
        }
        if (req.ReasonNotPDI != null) deal.ReasonNotPDI = req.ReasonNotPDI.Trim();
        if (req.BankCode != null)
        {
            deal.BankCode = string.IsNullOrWhiteSpace(req.BankCode) ? null : req.BankCode.Trim();
            deal.PmtType = string.IsNullOrEmpty(deal.BankCode) ? "Trả thẳng" : "Trả góp";
        }
        if (req.BankName != null) deal.BankName = req.BankName.Trim();
        if (req.CtmCareRemark != null) deal.CtmCareRemark = req.CtmCareRemark.Trim();

        deal.LogLUDateTime = DateTime.Now;
        deal.LogLUBy = user;
        await db.SaveChangesAsync();
        return deal;
    }

    public async Task<DlsDeal> ApproveAsync(string dealNo, DlsDealApproveReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(dealNo))
            throw new CarDomainException("ErridNDMSSales.DlsDealApprove_InvalidDealNo", "Mã giao dịch không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.CarId))
            throw new CarDomainException("ErridNDMSSales.DlsDealApprove_InvalidCarId", "Mã xe không được trống.", 400);
        if (string.IsNullOrWhiteSpace(req.FlagPDI))
            throw new CarDomainException("ErridNDMSSales.DlsDealApprove_InvalidFlagPDI", "FlagPDI không được trống.", 400);

        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        var flagPdi = req.FlagPDI.Trim() == "0" ? CarVinConst.Flag.Inactive : CarVinConst.Flag.Active;
        var reasonNotPdi = req.ReasonNotPDI?.Trim();
        // Nguồn DealerRetail.cs:20911-20916, 20937: giao dịch bán ngang tự set FlagPDI='0' & ReasonNotPDI='Giao dịch bán ngang'
        if (!string.IsNullOrWhiteSpace(deal.DealerCodeBuyer))
        {
            flagPdi = CarVinConst.Flag.Inactive;
            reasonNotPdi = "Giao dịch bán ngang";
        }
        else if (flagPdi == CarVinConst.Flag.Inactive && string.IsNullOrWhiteSpace(reasonNotPdi))
        {
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_ApproveX_InvalidReasonNotPDI", "Phải nhập lý do không PDI khi FlagPDI = 0.", 400);
        }

        var carId = req.CarId.Trim();
        var dtl = deal.Details.FirstOrDefault(d => d.CarId == carId)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_NotFound", $"Không tìm thấy xe '{carId}' trong giao dịch '{dealNo}'.", 404);

        if (dtl.DeliveryStatus != DlsDealConst.DeliveryStatus.Pending)
            throw new CarDomainException("ErridNDMSSales.CommonAppData_DealerSalesDeliveryStatusNotMatched", $"Xe '{carId}' đang ở trạng thái '{dtl.DeliveryStatus}', chỉ duyệt được từ trạng thái P.", 409);

        var now = DateTime.Now;
        var dlvDate = req.DeliveryDate ?? DateTime.Today;
        dtl.DeliveryStatus = DlsDealConst.DeliveryStatus.Approved;
        dtl.DeliveryDate = dlvDate;
        dtl.ConfirmDate = now;
        dtl.ConfirmBy = user;
        dtl.WarrantyDate ??= dtl.CusInvoiceDate ?? dlvDate;
        dtl.WarrantyExpiresDate ??= dtl.WarrantyDate.Value.AddYears(3);
        dtl.WarrantyKM ??= 100000;
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        deal.FlagPDI = flagPdi;
        deal.ReasonNotPDI = flagPdi == CarVinConst.Flag.Inactive ? reasonNotPdi : null;
        deal.ApproveDTime = now;
        deal.ApproveBy = user;
        deal.LogLUDateTime = now;
        deal.LogLUBy = user;

        // Không ghi đè Car_Car.DeliveryStatus (thuộc Lệnh xuất xe)
        await db.SaveChangesAsync();
        return deal;
    }

    public async Task<DlsDeal> CancelAsync(string dealNo, string user)
    {
        if (string.IsNullOrWhiteSpace(dealNo))
            throw new CarDomainException("ErridNDMSSales.DlsDealCancel_InvalidDealNo", "Mã giao dịch không được trống.", 400);

        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        if (deal.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_CancelX_DealDetailNotFound", $"Giao dịch '{dealNo}' không có chi tiết xe.", 404);

        foreach (var d in deal.Details)
        {
            if (d.DeliveryStatus != DlsDealConst.DeliveryStatus.Pending && d.DeliveryStatus != DlsDealConst.DeliveryStatus.Approved)
                throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_CancelX_InvalidDeliveryStatus", $"Xe '{d.CarId}' ở trạng thái '{d.DeliveryStatus}' — chỉ hủy được khi P hoặc A.", 409);

            if (d.FlagCurrent != CarVinConst.Flag.Active)
                throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_CancelX_NotCurrentDeal", $"Xe '{d.CarId}' đã có giao dịch sau đè lên (FlagCurrent='0') — không được hủy.", 409);
        }

        var now = DateTime.Now;
        foreach (var d in deal.Details)
        {
            d.DeliveryStatus = DlsDealConst.DeliveryStatus.Cancel;
            d.LogLUDateTime = now;
            d.LogLUBy = user;
        }

        deal.LogLUDateTime = now;
        deal.LogLUBy = user;
        await db.SaveChangesAsync();
        return deal;
    }

    public Task DeleteDLAsync(string dealNo, string user) => DeleteCoreAsync(dealNo, isForce: false);
    public Task DeleteAdminHQAsync(string dealNo, string user) => DeleteCoreAsync(dealNo, isForce: true);

    private async Task DeleteCoreAsync(string dealNo, bool isForce)
    {
        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        if (!isForce && !string.IsNullOrWhiteSpace(deal.DealerCodeBuyer))
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Delete_CannotDeleteDealWithAnotherDealer", $"Không thể tự xóa giao dịch bán ngang '{dealNo}' với đại lý '{deal.DealerCodeBuyer}'.", 409);

        if (!isForce && deal.Details.Any(d => d.DeliveryStatus is DlsDealConst.DeliveryStatus.Approved or DlsDealConst.DeliveryStatus.Finish))
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Delete_CarDeliveried", $"Giao dịch '{dealNo}' có xe đã duyệt/đã giao, đại lý không thể tự xóa.", 409);

        if (isForce && deal.Details.Any(d => d.DeliveryStatus == DlsDealConst.DeliveryStatus.Finish))
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Delete_CarDeliveried", $"Giao dịch '{dealNo}' đã hoàn tất FINISH, không thể xóa.", 409);

        // Không reset Car_Car.DeliveryStatus (thuộc Lệnh xuất xe)
        db.DlsDeals.Remove(deal);
        await db.SaveChangesAsync();
    }

    public async Task<DlsDealDetail> UpdateDtlDeliveryDateHQAsync(string dealNo, string carId, DateTime deliveryDate, string user)
    {
        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        var dtl = deal.Details.FirstOrDefault(d => d.CarId == carId.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_NotFound", $"Không tìm thấy xe '{carId}' trong giao dịch '{dealNo}'.", 404);

        if (dtl.DeliveryStatus == DlsDealConst.DeliveryStatus.Cancel)
            throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_UpdDeliveryDateX_DeliveryStatusIsCancel", $"Xe '{carId}' đã hủy, không thể cập nhật ngày giao.", 409);

        var now = DateTime.Now;
        dtl.DeliveryDate = deliveryDate.Date;
        dtl.DeliveryStatus = DlsDealConst.DeliveryStatus.Approved;
        dtl.ConfirmDate ??= now;
        dtl.ConfirmBy ??= user;
        dtl.WarrantyDate ??= deliveryDate.Date;
        dtl.WarrantyExpiresDate ??= dtl.WarrantyDate.Value.AddYears(3);
        dtl.LogLUDateTime = now;
        dtl.LogLUBy = user;

        await db.SaveChangesAsync();
        return dtl;
    }

    public async Task<int> UpdDeliveryDateAsync(List<DlsDealUpdDeliveryDateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DlsDealUpdDeliveryDate_InvalidListDealDetail", "Danh sách cập nhật ngày giao xe không được rỗng.", 400);

        var count = 0;
        var now = DateTime.Now;
        foreach (var item in items)
        {
            var dtl = await db.DlsDealDetails.FirstOrDefaultAsync(d => d.DealNo == item.DealNo.Trim() && d.CarId == item.CarId.Trim())
                ?? throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_NotFound", $"Không tìm thấy '{item.DealNo}/{item.CarId}'.", 404);

            if (dtl.DeliveryStatus == DlsDealConst.DeliveryStatus.Cancel)
                throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_UpdDeliveryDateX_DeliveryStatusIsCancel", $"Xe '{item.CarId}' đang ở trạng thái Hủy.", 409);

            dtl.DeliveryDate = item.DeliveryDate.Date;
            dtl.LogLUDateTime = now;
            dtl.LogLUBy = user;
            count++;
        }
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<DlsDealDetail> UpdateDtlPlateNoAsync(string dealNo, DlsDealUpdPlateNoReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.PlateNo))
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_NormalInfo_InvalidPlateNo", "Biển số xe không được để trống.", 400);

        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        if (deal.CtmCareFlag == CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_NormalInfo_InvalidCtmCareFlag", "Đã kiểm chứng, không được nhập/sửa biển số.", 409);

        var carId = req.CarId.Trim();
        var dtl = deal.Details.FirstOrDefault(d => d.CarId == carId)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_NotFound", $"Không tìm thấy xe '{carId}' trong giao dịch '{dealNo}'.", 404);

        if (string.IsNullOrWhiteSpace(dtl.CusInvoiceNo) || !dtl.DeliveryDate.HasValue)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_NormalInfo_InvalidCusInvoiceNo", "Xe chưa có hóa đơn xuất cho KH hoặc ngày giao xe — chưa được nhập biển số.", 409);

        var plateNo = req.PlateNo.Trim();
        var dupPlate = await db.DlsDealDetails.AnyAsync(x => x.CarId != carId && x.PlateNo == plateNo);
        if (dupPlate)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_NormalInfo_ExistPlateNo", $"Biển số '{plateNo}' đã tồn tại trong hệ thống.", 409);

        dtl.PlateNo = plateNo;
        dtl.LogLUDateTime = DateTime.Now;
        dtl.LogLUBy = user;
        await db.SaveChangesAsync();
        return dtl;
    }

    public async Task<DlsDealDetail> UpdateDtlCusInvoiceNoAsync(string dealNo, DlsDealUpdCusInvoiceReq req, string user)
    {
        if (string.IsNullOrWhiteSpace(req.CusInvoiceNo))
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_CusInvoice_InvalidCusInvoice", "Số hóa đơn khách hàng không được để trống.", 400);

        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        if (deal.CtmCareFlag == CarVinConst.Flag.Active)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_CusInvoice_InvalidCtmCareFlag", "Đã kiểm chứng, không được sửa hóa đơn.", 409);

        var dtl = deal.Details.FirstOrDefault(d => d.CarId == req.CarId.Trim())
            ?? throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_NotFound", $"Không tìm thấy xe '{req.CarId}'.", 404);

        dtl.CusInvoiceNo = req.CusInvoiceNo.Trim();
        dtl.CusInvoiceDate = req.CusInvoiceDate ?? dtl.CusInvoiceDate ?? DateTime.Today;
        if (req.OS_HDDT_InvoiceCode != null) dtl.OS_HDDT_InvoiceCode = req.OS_HDDT_InvoiceCode.Trim();
        if (req.OS_HDDT_InvoiceLink != null) dtl.OS_HDDT_InvoiceLink = req.OS_HDDT_InvoiceLink.Trim();
        dtl.WarrantyDate = dtl.CusInvoiceDate;
        dtl.WarrantyExpiresDate = dtl.CusInvoiceDate?.AddYears(3);
        dtl.LogLUDateTime = DateTime.Now;
        dtl.LogLUBy = user;
        await db.SaveChangesAsync();
        return dtl;
    }

    public async Task<List<DlsDealAttachFile>> UpdateDealAttachFileAsync(string dealNo, string fileType, List<DlsDealAttachInputItem> files, string user)
    {
        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        var validFiles = (files ?? []).Where(f => !string.IsNullOrWhiteSpace(f.FileName) || !string.IsNullOrWhiteSpace(f.DlsFileName)).ToList();
        if (validFiles.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_TableAttachNotBlank", "Danh sách file đính kèm không được để trống.", 400);

        var normalizedType = string.Equals(fileType, DlsDealConst.AttachFileType.Insurance, StringComparison.OrdinalIgnoreCase)
            ? DlsDealConst.AttachFileType.Insurance
            : DlsDealConst.AttachFileType.Bill;

        var existing = deal.AttachFiles.Where(a => a.DlsFileType == normalizedType).ToList();
        db.DlsDealAttachFiles.RemoveRange(existing);

        var now = DateTime.Now;
        var idx = deal.AttachFiles.Where(a => a.DlsFileType != normalizedType).Select(a => a.FileIndex).DefaultIfEmpty(0).Max();
        var added = new List<DlsDealAttachFile>();
        foreach (var f in validFiles)
        {
            var entity = new DlsDealAttachFile
            {
                DlsDealId = deal.Id,
                DealNo = deal.DealNo,
                FileIndex = ++idx,
                FileName = f.FileName?.Trim(),
                DlsFileName = f.DlsFileName?.Trim() ?? f.FileName?.Trim(),
                FileUrl = f.FileUrl?.Trim(),
                DlsFileType = normalizedType,
                DlsRemark = f.DlsRemark?.Trim(),
                LogLUDateTime = now,
                LogLUBy = user
            };
            db.DlsDealAttachFiles.Add(entity);
            added.Add(entity);
        }
        await db.SaveChangesAsync();
        return added;
    }

    public async Task<int> UpdateMultiCustomerCodeAsync(List<DlsDealMultiCustomerItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_Multi_DLSDealInputTblNotFound", "Danh sách cập nhật khách hàng không được rỗng.", 400);

        var count = 0;
        var now = DateTime.Now;
        foreach (var item in items)
        {
            var deal = await db.DlsDeals.FirstOrDefaultAsync(x => x.DealNo == item.DealNo.Trim())
                ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{item.DealNo}'.", 404);
            if (item.CustomerCodeBuyer != null) deal.CustomerCodeBuyer = item.CustomerCodeBuyer.Trim();
            if (item.CustomerCodeHolder != null) deal.CustomerCodeHolder = item.CustomerCodeHolder.Trim();
            if (item.CustomerCodeDriver != null) deal.CustomerCodeDriver = item.CustomerCodeDriver.Trim();
            deal.LogLUDateTime = now;
            deal.LogLUBy = user;
            count++;
        }
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<int> UpdateMultiPlateNoAsync(List<DlsDealMultiPlateNoItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_PlateNoMulti_DLSDealDetailInputTblNotFound", "Danh sách cập nhật biển số không được rỗng.", 400);

        var count = 0;
        var now = DateTime.Now;
        foreach (var item in items)
        {
            if (string.IsNullOrWhiteSpace(item.PlateNo))
                throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_NormalInfo_InvalidPlateNo", "Biển số không được để trống.", 400);
            var plate = item.PlateNo.Trim();
            var carId = item.CarId.Trim();
            if (await db.DlsDealDetails.AnyAsync(d => d.CarId != carId && d.PlateNo == plate))
                throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_NormalInfo_ExistPlateNo", $"Biển số '{plate}' đã tồn tại.", 409);

            var dtl = await db.DlsDealDetails.FirstOrDefaultAsync(d => d.DealNo == item.DealNo.Trim() && d.CarId == carId)
                ?? throw new CarDomainException("ErridNDMSSales.DLS_DealDetail_NotFound", $"Không tìm thấy '{item.DealNo}/{item.CarId}'.", 404);
            dtl.PlateNo = plate;
            dtl.LogLUDateTime = now;
            dtl.LogLUBy = user;
            count++;
        }
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<int> UpdateMultiSalesTypeAsync(List<DlsDealMultiSalesTypeItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_SalesTypeMulti_DLSDealInputTblNotFound", "Danh sách cập nhật kiểu bán lẻ không được rỗng.", 400);

        var count = 0;
        var now = DateTime.Now;
        foreach (var item in items)
        {
            var deal = await db.DlsDeals.FirstOrDefaultAsync(x => x.DealNo == item.DealNo.Trim())
                ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{item.DealNo}'.", 404);
            deal.SalesType = item.SalesType.Trim();
            deal.LogLUDateTime = now;
            deal.LogLUBy = user;
            count++;
        }
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<int> UpdateDtlMultiDealDateAsync(List<DlsDealMultiDealDateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_DealDateMulti_DLSDealDetailInputTblNotFound", "Danh sách cập nhật ngày giao dịch không được rỗng.", 400);

        var count = 0;
        var now = DateTime.Now;
        foreach (var item in items)
        {
            var deal = await db.DlsDeals.FirstOrDefaultAsync(x => x.DealNo == item.DealNo.Trim())
                ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{item.DealNo}'.", 404);

            // Luật nguồn DealerRetail.cs: chỉ giao dịch bán lẻ (không phải D3/F6/F7) được sửa DealDate
            if (deal.SalesType is DlsDealConst.SalesType.TestDrive or DlsDealConst.SalesType.Fleet or DlsDealConst.SalesType.SellToDealer)
                throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_DealDateMulti_SalesTypeNotAllow", $"Kiểu bán lẻ '{deal.SalesType}' không cho phép sửa ngày giao dịch.", 409);

            deal.DealDate = item.DealDate.Date;
            deal.LogLUDateTime = now;
            deal.LogLUBy = user;
            count++;
        }
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<int> UpdateMultiCtmCareInfHQAsync(List<DlsDealMultiCtmCareItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_CtmCareInfoMulti_DLSDealInputTblNotFound", "Danh sách kiểm chứng không được rỗng.", 400);

        var count = 0;
        var now = DateTime.Now;
        foreach (var item in items)
        {
            if (item.CtmCareFlag is not ("0" or "1"))
                throw new CarDomainException("ErridNDMSSales.DLS_Deal_Update_CtmCareInfoMulti_InvalidCtmCareFlag", $"CtmCareFlag '{item.CtmCareFlag}' không hợp lệ (0 hoặc 1).", 400);

            var deal = await db.DlsDeals.FirstOrDefaultAsync(x => x.DealNo == item.DealNo.Trim())
                ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{item.DealNo}'.", 404);

            deal.CtmCareFlag = item.CtmCareFlag;
            deal.CtmCareRemark = item.CtmCareRemark?.Trim();
            deal.CtmCareUpdDate = now;
            deal.CtmCareUpdBy = user;
            deal.LogLUDateTime = now;
            deal.LogLUBy = user;
            count++;
        }
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<string> PushCarSvCustomerCarHQAsync(string dealNo, string user)
    {
        var deal = await GetByDealNoAsync(dealNo)
            ?? throw new CarDomainException("ErridNDMSSales.DLS_Deal_CheckDB_DealNotFound", $"Không tìm thấy giao dịch '{dealNo}'.", 404);

        // Ghi nhận bản ghi đồng bộ có cấu trúc (outbox) — trạng thái PENDING cho tới khi worker CarSv xác nhận thực tế
        var batchCode = $"SYNC-CARSV-{deal.DealNo}-{DateTime.Now:yyyyMMddHHmmss}";
        var carIdList = string.Join(",", deal.Details.Select(d => d.CarId));
        db.BiFisSyncLogs.Add(new BiFisSyncLog
        {
            BatchCode = batchCode,
            DomainCode = "CARSV",
            FeedEndpoint = "/api/v1/carsv/customer-car",
            RecordCount = deal.Details.Count,
            Status = "PENDING",
            DurationMs = 0,
            SummaryText = $"Deal={deal.DealNo}; Dealer={deal.DealerCode}; Cars={carIdList}".Length > 1000
                ? $"Deal={deal.DealNo}; Dealer={deal.DealerCode}; Cars={deal.Details.Count} xe"
                : $"Deal={deal.DealNo}; Dealer={deal.DealerCode}; Cars={carIdList}",
            TriggeredBy = user,
            SyncedAt = DateTime.UtcNow
        });
        deal.LogLUDateTime = DateTime.Now;
        deal.LogLUBy = user;
        await db.SaveChangesAsync();
        return batchCode;
    }

    public async Task<byte[]> ExportExcelAsync(DlsDealSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 500;
        var data = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("DLS_Deal");
        string[] headers = ["STT", "Mã Deal", "Số HĐ User", "Đại lý", "Kiểu bán", "Ngày GD", "Mã KH Sở hữu", "Tên KH Sở hữu", "PDI", "Loại TT", "Ngân hàng", "Kiểm chứng"];
        for (var i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }
        var row = 2;
        var stt = 0;
        foreach (var d in data.Items)
        {
            ws.Cells[row, 1].Value = ++stt;
            ws.Cells[row, 2].Value = d.DealNo;
            ws.Cells[row, 3].Value = d.DealNoUser;
            ws.Cells[row, 4].Value = d.DealerCode;
            ws.Cells[row, 5].Value = d.SalesType;
            ws.Cells[row, 6].Value = d.DealDate.ToString("yyyy-MM-dd");
            ws.Cells[row, 7].Value = d.CustomerCodeBuyer;
            ws.Cells[row, 8].Value = d.BuyerName;
            ws.Cells[row, 9].Value = d.FlagPDI;
            ws.Cells[row, 10].Value = d.PmtType;
            ws.Cells[row, 11].Value = d.BankCode;
            ws.Cells[row, 12].Value = d.CtmCareFlag;
            row++;
        }

        var wsDtl = pkg.Workbook.Worksheets.Add("DLS_DealDetail");
        string[] dtlHeaders = ["Mã Deal", "CarId", "CtrCarId", "VIN", "ModelCode", "Biển số", "Trạng thái giao", "Ngày giao", "Số HĐ KH", "Giá bán"];
        for (var i = 0; i < dtlHeaders.Length; i++)
        {
            wsDtl.Cells[1, i + 1].Value = dtlHeaders[i];
            wsDtl.Cells[1, i + 1].Style.Font.Bold = true;
        }
        var dRow = 2;
        foreach (var d in data.Items)
        {
            foreach (var dt in d.Details)
            {
                wsDtl.Cells[dRow, 1].Value = dt.DealNo;
                wsDtl.Cells[dRow, 2].Value = dt.CarId;
                wsDtl.Cells[dRow, 3].Value = dt.CtrCarId;
                wsDtl.Cells[dRow, 4].Value = dt.VIN;
                wsDtl.Cells[dRow, 5].Value = dt.ModelCode;
                wsDtl.Cells[dRow, 6].Value = dt.PlateNo;
                wsDtl.Cells[dRow, 7].Value = dt.DeliveryStatus;
                wsDtl.Cells[dRow, 8].Value = dt.DeliveryDate?.ToString("yyyy-MM-dd");
                wsDtl.Cells[dRow, 9].Value = dt.CusInvoiceNo;
                wsDtl.Cells[dRow, 10].Value = dt.Price;
                dRow++;
            }
        }
        ws.Cells.AutoFitColumns();
        wsDtl.Cells.AutoFitColumns();
        return pkg.GetAsByteArray();
    }

    public byte[] ExportTplUpdateMulti()
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("UpdateMulti");
        ws.Cells[1, 1].Value = "DealNo";
        ws.Cells[1, 2].Value = "CustomerCodeBuyer";
        ws.Cells[1, 3].Value = "CustomerCodeHolder";
        ws.Cells[1, 4].Value = "CustomerCodeDriver";
        ws.Cells[1, 1, 1, 4].Style.Font.Bold = true;
        return pkg.GetAsByteArray();
    }

    public byte[] ExportTplUpdateMultiPlateNo()
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add("UpdateMultiPlateNo");
        ws.Cells[1, 1].Value = "DealNo";
        ws.Cells[1, 2].Value = "CarId";
        ws.Cells[1, 3].Value = "PlateNo";
        ws.Cells[1, 1, 1, 3].Style.Font.Bold = true;
        return pkg.GetAsByteArray();
    }

    public async Task<List<DlsDealMultiCustomerItem>> ImportForUpdateMultiAsync(Stream stream, string user)
    {
        using var pkg = new ExcelPackage(stream);
        var ws = pkg.Workbook.Worksheets.FirstOrDefault()
            ?? throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMulti_InvalidExcelFile", "File Excel không hợp lệ.", 400);
        if (ws.Dimension == null || ws.Dimension.End.Row < 2)
            throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMulti_InvalidExcelFileEmpty", "File Excel không có dữ liệu.", 400);

        var list = new List<DlsDealMultiCustomerItem>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            var dealNo = ws.Cells[r, 1].Text.Trim();
            if (string.IsNullOrEmpty(dealNo)) continue;
            if (!seen.Add(dealNo))
                throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMulti_InvalidDealNoDuplicate", $"Trùng mã Deal '{dealNo}' trong file.", 400);
            list.Add(new DlsDealMultiCustomerItem(dealNo, ws.Cells[r, 2].Text.Trim(), ws.Cells[r, 3].Text.Trim(), ws.Cells[r, 4].Text.Trim()));
        }
        if (list.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMulti_InvalidExcelFileEmpty", "File Excel không có dòng hợp lệ.", 400);

        await UpdateMultiCustomerCodeAsync(list, user);
        return list;
    }

    public async Task<List<DlsDealMultiPlateNoItem>> ImportForUpdateMultiPlateNoAsync(Stream stream, string user)
    {
        using var pkg = new ExcelPackage(stream);
        var ws = pkg.Workbook.Worksheets.FirstOrDefault()
            ?? throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMutiPlateNo_InvalidExcelFile", "File Excel không hợp lệ.", 400);
        if (ws.Dimension == null || ws.Dimension.End.Row < 2)
            throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMutiPlateNo_InvalidExcelFileEmpty", "File Excel không có dữ liệu.", 400);

        var list = new List<DlsDealMultiPlateNoItem>();
        for (var r = 2; r <= ws.Dimension.End.Row; r++)
        {
            var dealNo = ws.Cells[r, 1].Text.Trim();
            var carId = ws.Cells[r, 2].Text.Trim();
            var plate = ws.Cells[r, 3].Text.Trim();
            if (string.IsNullOrEmpty(dealNo) && string.IsNullOrEmpty(carId)) continue;
            if (string.IsNullOrEmpty(dealNo))
                throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMutiPlateNo_InvalidDealNo", $"Dòng {r} thiếu DealNo.", 400);
            if (string.IsNullOrEmpty(carId))
                throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMutiPlateNo_InvalidCarId", $"Dòng {r} thiếu CarId.", 400);
            list.Add(new DlsDealMultiPlateNoItem(dealNo, carId, plate));
        }
        if (list.Count == 0)
            throw new CarDomainException("ErridNDMSSales.DLSDeal_ImportForUpdateMutiPlateNo_InvalidExcelFileEmpty", "File Excel không có dòng hợp lệ.", 400);

        await UpdateMultiPlateNoAsync(list, user);
        return list;
    }

    private static string ResolveFlagPdi(string? flagPdi, bool? flagPdiEnabled)
    {
        if (!string.IsNullOrWhiteSpace(flagPdi))
            return flagPdi.Trim() == "0" || flagPdi.Trim().Equals("false", StringComparison.OrdinalIgnoreCase)
                ? CarVinConst.Flag.Inactive
                : CarVinConst.Flag.Active;
        if (flagPdiEnabled.HasValue)
            return flagPdiEnabled.Value ? CarVinConst.Flag.Active : CarVinConst.Flag.Inactive;
        return CarVinConst.Flag.Active;
    }
}
