using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MiniDMS.Data;
using MiniDMS.Endpoints;
using MiniDMS.Services;
using Serilog;
using VinaCore.Core;
using VinaCore.Core.Auth;
using VinaCore.Core.Copilot;

JwtSecurityTokenHandler.DefaultMapInboundClaims = false;
// Npgsql: DateTime (Kind Local/Unspecified) '' timestamp without time zone (khong phai timestamptz)
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
VinaCore.Core.Pdf.VinaUnicodeFontResolver.EnsureRegistered();
DmsPdfRenderer.EnsureFontResolver();
OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
FleetObs.ConfigureLogger("minidms");

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();
// Cloud host (Render/Koyeb) cấp cổng qua biến PORT; local mặc định 8080
builder.WebHost.UseUrls($"http://0.0.0.0:{Environment.GetEnvironmentVariable("PORT") ?? "8080"}");

var conn = Environment.GetEnvironmentVariable("CONNECTION_STRING")
    ?? Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=minidms.db";
var usePostgres = MiniDMS.Data.DbUtil.IsPostgres(conn);
builder.Services.AddDbContext<AppDbContext>(o =>
{
    if (usePostgres) o.UseNpgsql(MiniDMS.Data.DbUtil.ToNpgsql(conn));
    else o.UseSqlite(conn);
});

builder.Services.AddScoped<MiniDMS.Data.ITenantContext, MiniDMS.Data.TenantContext>();   // multi-tenant

builder.Services.AddIdentity<MiniDMS.Models.Entities.ApplicationUser, IdentityRole>(o =>
{
    o.Password.RequireDigit = true;
    o.Password.RequiredLength = 6;
    o.Password.RequireNonAlphanumeric = false;
    o.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddClaimsPrincipalFactory<MiniDMS.Data.OrgClaimsPrincipalFactory>()   // gắn claim OrgId vào cookie đăng nhập
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o =>
{
    o.LoginPath = "/";
    o.AccessDeniedPath = "/";
    o.Events.OnRedirectToLogin = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
        {
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }
        ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        return Task.CompletedTask;
    };
    o.Events.OnRedirectToAccessDenied = ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        return Task.CompletedTask;
    };
});

var ssoAuthority = Environment.GetEnvironmentVariable("SSO_AUTHORITY") ?? "https://minisso-pw2f.onrender.com";
// Không hardcode secret: đọc từ env SSO_CLIENT_SECRET (rỗng → endpoint legacy password-grant sẽ bị từ chối ở phía SSO).
var ssoClientSecret = Environment.GetEnvironmentVariable("SSO_CLIENT_SECRET") ?? string.Empty;
var disableDemoSeed = string.Equals(Environment.GetEnvironmentVariable("DISABLE_DEMO_SEED"), "true", StringComparison.OrdinalIgnoreCase);
builder.Services.AddHttpClient();
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "SmartSsoOrIdentity";
    options.DefaultAuthenticateScheme = "SmartSsoOrIdentity";
    options.DefaultChallengeScheme = IdentityConstants.ApplicationScheme;
})
.AddPolicyScheme("SmartSsoOrIdentity", "MiniSSO JWT or Identity Cookie", options =>
{
    options.ForwardDefaultSelector = ctx =>
    {
        var authHeader = ctx.Request.Headers.Authorization.FirstOrDefault();
        if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            return JwtBearerDefaults.AuthenticationScheme;
        if (ctx.Request.Cookies.ContainsKey("vc_access_token"))
            return JwtBearerDefaults.AuthenticationScheme;
        return IdentityConstants.ApplicationScheme;
    };
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
{
    o.Authority = ssoAuthority;
    o.RequireHttpsMetadata = ssoAuthority.StartsWith("https");
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuers = new[] { ssoAuthority, "https://vinacore-minisso.vercel.app", "https://minisso-pw2f.onrender.com" },
        ValidateAudience = false,
        ValidateLifetime = true,
        NameClaimType = "name",
        RoleClaimType = "role"
    };
    o.Events = new JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            if (string.IsNullOrEmpty(ctx.Token) && ctx.Request.Cookies.TryGetValue("vc_access_token", out var cookieToken))
                ctx.Token = cookieToken;
            return Task.CompletedTask;
        },
        OnTokenValidated = ctx =>
        {
            if (ctx.Principal?.Identity is ClaimsIdentity id)
            {
                if (!id.HasClaim(c => c.Type == ClaimTypes.Role))
                {
                    foreach (var r in id.FindAll("role").Select(c => c.Value).ToList())
                        id.AddClaim(new Claim(ClaimTypes.Role, r));
                }
                if (!id.HasClaim(c => c.Type == MiniDMS.Data.TenantContext.ClaimType))
                    id.AddClaim(new Claim(MiniDMS.Data.TenantContext.ClaimType, MiniDMS.Data.TenantContext.DefaultOrgId.ToString()));
            }
            return Task.CompletedTask;
        }
    };
});

// RBAC: role đã seed (DbSeeder.Roles) + role "admin"/"Admin" từ MiniSSO.
var hqOpsRoles = new[] { "Admin", "admin", "HQ_Admin", "HQ_Manager", "HQ_Staff", "Finance", "Accounting", "Warehouse", "Sales" };
var hqApproveRoles = new[] { "Admin", "admin", "HQ_Admin", "HQ_Manager", "Finance", "Accounting" };
var hqAdminRoles = new[] { "Admin", "admin", "HQ_Admin" };
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("HqApprove", p => p.RequireAuthenticatedUser().RequireRole(hqApproveRoles));
    o.AddPolicy("HqAdmin", p => p.RequireAuthenticatedUser().RequireRole(hqAdminRoles));
    o.AddPolicy("HqOps", p => p.RequireAuthenticatedUser().RequireRole(hqOpsRoles));
});

builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddHostedService<MediaGarbageCollectorService>();
builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IExcelService, ExcelService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<ICarVinService, CarVinService>();
builder.Services.AddScoped<ICarCarService, CarCarService>();
builder.Services.AddScoped<IPmtGuaranteeService, PmtGuaranteeService>();
builder.Services.AddScoped<IPmtPaymentService, PmtPaymentService>();
builder.Services.AddScoped<IDlsDealService, DlsDealService>();
builder.Services.AddScoped<IPrdPaymentReqDiscountService, PrdPaymentReqDiscountService>();
builder.Services.AddScoped<ICarDeliveryOrderService, CarDeliveryOrderService>();
builder.Services.AddScoped<IStoTranspReqService, StoTranspReqService>();
builder.Services.AddScoped<IOrdSalesOrderRootService, OrdSalesOrderRootService>();
builder.Services.AddScoped<ICtDealerContractService, CtDealerContractService>();
builder.Services.AddScoped<IStoDlvMinutesService, StoDlvMinutesService>();
builder.Services.AddScoped<IReqRequestInvoiceService, ReqRequestInvoiceService>();
// Wave 6 Services:
builder.Services.AddScoped<IMstSalesManService, MstSalesManService>();
builder.Services.AddScoped<IPlanEstimateOrderService, PlanEstimateOrderService>();
builder.Services.AddScoped<ISplSalesPolicyMstService, SplSalesPolicyMstService>();
builder.Services.AddScoped<IPmtPaymentPdiService, PmtPaymentPdiService>();
builder.Services.AddScoped<IVatHtcInvoiceService, VatHtcInvoiceService>();
builder.Services.AddScoped<ICarDocReqListService, CarDocReqListService>();
// Wave 7 Services:
builder.Services.AddScoped<IAutoMapVinService, AutoMapVinService>();
builder.Services.AddScoped<IBplBusinessPlanService, BplBusinessPlanService>();
builder.Services.AddScoped<ICtContractOverseaService, CtContractOverseaService>();
builder.Services.AddScoped<ICtLcService, CtLcService>();
builder.Services.AddScoped<ICtPackingListService, CtPackingListService>();
builder.Services.AddScoped<ICtTkhqService, CtTkhqService>();
builder.Services.AddScoped<ICarBankBillMinutesService, CarBankBillMinutesService>();
builder.Services.AddScoped<ICarCancelService, CarCancelService>();
// Wave 8 Services:
builder.Services.AddScoped<ICalcFnExpPmDcService, CalcFnExpPmDcService>();
builder.Services.AddScoped<ICarDocReqTcgListService, CarDocReqTcgListService>();
builder.Services.AddScoped<ICarInvoiceListService, CarInvoiceListService>();
builder.Services.AddScoped<ICarTestCarService, CarTestCarService>();
builder.Services.AddScoped<ICarTransportMinutesService, CarTransportMinutesService>();
builder.Services.AddScoped<ICarUpdPriceService, CarUpdPriceService>();
builder.Services.AddScoped<ICarVinProfileService, CarVinProfileService>();
builder.Services.AddScoped<IConfigMapVinCarCarInputService, ConfigMapVinCarCarInputService>();
// Wave 9 Services:
builder.Services.AddScoped<IPmtGrtClaimService, PmtGrtClaimService>();
builder.Services.AddScoped<IPmtGrtClaimExtService, PmtGrtClaimExtService>();
builder.Services.AddScoped<IReqPaymentDiscountService, ReqPaymentDiscountService>();
builder.Services.AddScoped<IStoCarRetrieveService, StoCarRetrieveService>();
builder.Services.AddScoped<IStoCBReqService, StoCBReqService>();
builder.Services.AddScoped<IStoStorageRearrangeService, StoStorageRearrangeService>();
builder.Services.AddScoped<IDlrDriveTestService, DlrDriveTestService>();
builder.Services.AddScoped<IDlrPDIRequestService, DlrPDIRequestService>();
// Wave 10 Services:
builder.Services.AddScoped<IDlrContractCancelService, DlrContractCancelService>();
builder.Services.AddScoped<IDlrCtrCancelMinutesService, DlrCtrCancelMinutesService>();
builder.Services.AddScoped<IDlrCAService, DlrCAService>();
builder.Services.AddScoped<IDlrStorageLocalService, DlrStorageLocalService>();
builder.Services.AddScoped<IDlsDealerCustomerService, DlsDealerCustomerService>();
builder.Services.AddScoped<IStoRearrangeCBService, StoRearrangeCBService>();
builder.Services.AddScoped<IStoTranspReqDTService, StoTranspReqDTService>();
builder.Services.AddScoped<IPmtTransportInsService, PmtTransportInsService>();
// Wave 11 Services:
builder.Services.AddScoped<IDlrContractService, DlrContractService>();
builder.Services.AddScoped<IDlrCtrCancelBankMDService, DlrCtrCancelBankMDService>();
builder.Services.AddScoped<IOrdPerformanceInvoiceService, OrdPerformanceInvoiceService>();
builder.Services.AddScoped<IOrdOrderPlanHTMVService, OrdOrderPlanHTMVService>();
builder.Services.AddScoped<IPdiVinService, PdiVinService>();
builder.Services.AddScoped<IRDReqInvoiceService, RDReqInvoiceService>();
builder.Services.AddScoped<IRDReqRedeemService, RDReqRedeemService>();
builder.Services.AddScoped<IVatTcgInvoiceService, VatTcgInvoiceService>();
// Wave 12 Services:
builder.Services.AddScoped<IStoTranspReqNBService, StoTranspReqNBService>();
builder.Services.AddScoped<IStoTranspReqTHService, StoTranspReqTHService>();
builder.Services.AddScoped<ISplSPSupportRetailService, SplSPSupportRetailService>();
builder.Services.AddScoped<IHRSalesManViolateService, HRSalesManViolateService>();
builder.Services.AddScoped<IMngQuotaService, MngQuotaService>();
builder.Services.AddScoped<IMngDeviceCarService, MngDeviceCarService>();
builder.Services.AddScoped<IMMSMnfPlOrderService, MMSMnfPlOrderService>();
builder.Services.AddScoped<IMMSQCDocReqService, MMSQCDocReqService>();
// Wave 13 Turbo-A Services (12 non-report controllers):
builder.Services.AddScoped<IDlrCtmVisitService, DlrCtmVisitService>();
builder.Services.AddScoped<IDlrCtrPaymentTypeService, DlrCtrPaymentTypeService>();
builder.Services.AddScoped<IDlrMstDealerContractFormPrintService, DlrMstDealerContractFormPrintService>();
builder.Services.AddScoped<IDLSLogCarSvService, DLSLogCarSvService>();
builder.Services.AddScoped<IHRSalesManOfMonthService, HRSalesManOfMonthService>();
builder.Services.AddScoped<IMngReportDataMonthService, MngReportDataMonthService>();
builder.Services.AddScoped<IStMinInvBalanceService, StMinInvBalanceService>();
builder.Services.AddScoped<IStoStorageTransactionService, StoStorageTransactionService>();
builder.Services.AddScoped<IWOScheduleService, WOScheduleService>();
builder.Services.AddScoped<IMapSGSOService, MapSGSOService>();
builder.Services.AddScoped<IMapSGSUService, MapSGSUService>();
builder.Services.AddScoped<IAutoMapVINStorageRateService, AutoMapVINStorageRateService>();
// Wave 14 Turbo-A Services (14 non-report business controllers):
builder.Services.AddScoped<IAutoMapVINDistributionSumRateService, AutoMapVINDistributionSumRateService>();
builder.Services.AddScoped<IDlrContractDtlHisService, DlrContractDtlHisService>();
builder.Services.AddScoped<IRQBankingTransactionsService, RQBankingTransactionsService>();
builder.Services.AddScoped<IRecCretaFLAwardMinutesService, RecCretaFLAwardMinutesService>();
builder.Services.AddScoped<IRecDLConfirmTVBHAwardMinutesService, RecDLConfirmTVBHAwardMinutesService>();
builder.Services.AddScoped<IRecHTVConfirmTVBHAwardMinutesService, RecHTVConfirmTVBHAwardMinutesService>();
builder.Services.AddScoped<IRecSaleAwardMinutesService, RecSaleAwardMinutesService>();
builder.Services.AddScoped<IPmtPaymentAVMService, PmtPaymentAVMService>();
builder.Services.AddScoped<IPmtPaymentAVMSService, PmtPaymentAVMSService>();
builder.Services.AddScoped<IPmtPaymentAVNService, PmtPaymentAVNService>();
builder.Services.AddScoped<IPmtPaymentAVNSService, PmtPaymentAVNSService>();
builder.Services.AddScoped<IPmtPaymentBDService, PmtPaymentBDService>();
builder.Services.AddScoped<IPmtPaymentELBService, PmtPaymentELBService>();
builder.Services.AddScoped<IPmtPaymentELBSService, PmtPaymentELBSService>();
// Wave 15 Turbo-A Services (11 remaining non-Rpt business/pivot + 5 Mst* = 16 controllers):
builder.Services.AddScoped<IESignService, ESignService>();
builder.Services.AddScoped<IInvoiceTempInvoiceService, InvoiceTempInvoiceService>();
builder.Services.AddScoped<IPivotKHSXService, PivotKHSXService>();
builder.Services.AddScoped<IPivotMnfPlanMnfSummaryService, PivotMnfPlanMnfSummaryService>();
builder.Services.AddScoped<IPivotPDIService, PivotPDIService>();
builder.Services.AddScoped<IReportPivotRetailContractService, ReportPivotRetailContractService>();
builder.Services.AddScoped<IReportPivotRevenueBySpecService, ReportPivotRevenueBySpecService>();
builder.Services.AddScoped<IPmtPaymentGPSService, PmtPaymentGPSService>();
builder.Services.AddScoped<IPmtPaymentPremiumService, PmtPaymentPremiumService>();
builder.Services.AddScoped<IPmtPaymentPremiumSService, PmtPaymentPremiumSService>();
builder.Services.AddScoped<IPmtPaymentStorageService, PmtPaymentStorageService>();
builder.Services.AddScoped<IMstAreaService, MstAreaService>();
builder.Services.AddScoped<IMstProvinceService, MstProvinceService>();
builder.Services.AddScoped<IMstBankService, MstBankService>();
builder.Services.AddScoped<IMstBankAccountService, MstBankAccountService>();
builder.Services.AddScoped<IMstBankDealerService, MstBankDealerService>();
// Wave 16 Turbo-A Services (22 Mst* controllers):
builder.Services.AddScoped<IMstAmplitudeApprOrdService, MstAmplitudeApprOrdService>();
builder.Services.AddScoped<IMstATMVNewSpecService, MstATMVNewSpecService>();
builder.Services.AddScoped<IMstAVMService, MstAVMService>();
builder.Services.AddScoped<IMstAVMSpecService, MstAVMSpecService>();
builder.Services.AddScoped<IMstAVNService, MstAVNService>();
builder.Services.AddScoped<IMstCabinCertificateService, MstCabinCertificateService>();
builder.Services.AddScoped<IMstCalendarService, MstCalendarService>();
builder.Services.AddScoped<IMstCarAllocationByAreaService, MstCarAllocationByAreaService>();
builder.Services.AddScoped<IMstCarCancelTypeService, MstCarCancelTypeService>();
builder.Services.AddScoped<IMstCarColorService, MstCarColorService>();
builder.Services.AddScoped<IMstCarDriverTestService, MstCarDriverTestService>();
builder.Services.AddScoped<IMstCardTypeService, MstCardTypeService>();
builder.Services.AddScoped<IMstCarInvoiceService, MstCarInvoiceService>();
builder.Services.AddScoped<IMstCarModelService, MstCarModelService>();
builder.Services.AddScoped<IMstCarOCNService, MstCarOCNService>();
builder.Services.AddScoped<IMstCarPriceService, MstCarPriceService>();
builder.Services.AddScoped<IMstCarSpecService, MstCarSpecService>();
builder.Services.AddScoped<IMstCarStdOptService, MstCarStdOptService>();
builder.Services.AddScoped<IMstContractUpdateTypeService, MstContractUpdateTypeService>();
builder.Services.AddScoped<IMstCostTypeService, MstCostTypeService>();
builder.Services.AddScoped<IMstCtmRangeAgeService, MstCtmRangeAgeService>();
builder.Services.AddScoped<IMstCtrCancelTypeDtlService, MstCtrCancelTypeDtlService>();
// Wave 17 Turbo-A Services (27 Mst* controllers):
builder.Services.AddScoped<IMstCustomerBaseService, MstCustomerBaseService>();
builder.Services.AddScoped<IMstCustomerTypeService, MstCustomerTypeService>();
builder.Services.AddScoped<IMstDealerService, MstDealerService>();
builder.Services.AddScoped<IMstDealerInventoryThresholdService, MstDealerInventoryThresholdService>();
builder.Services.AddScoped<IMstDealerSaleService, MstDealerSaleService>();
builder.Services.AddScoped<IMstDealerSalesGroupTypeService, MstDealerSalesGroupTypeService>();
builder.Services.AddScoped<IMstDealerSalesTypeService, MstDealerSalesTypeService>();
builder.Services.AddScoped<IMstDealerTypeService, MstDealerTypeService>();
builder.Services.AddScoped<IMstDealerZoneService, MstDealerZoneService>();
builder.Services.AddScoped<IMstDelayTransportsService, MstDelayTransportsService>();
builder.Services.AddScoped<IMstDepartmentService, MstDepartmentService>();
builder.Services.AddScoped<IMstDevicePriceSpecService, MstDevicePriceSpecService>();
builder.Services.AddScoped<IMstDeviceTypeService, MstDeviceTypeService>();
builder.Services.AddScoped<IMstDeviceTypeSpecService, MstDeviceTypeSpecService>();
builder.Services.AddScoped<IMstDiscountService, MstDiscountService>();
builder.Services.AddScoped<IMstDistrictService, MstDistrictService>();
builder.Services.AddScoped<IMstDOATConditionService, MstDOATConditionService>();
builder.Services.AddScoped<IMstEmailStaffWarningService, MstEmailStaffWarningService>();
builder.Services.AddScoped<IMstFormBusinessSupportService, MstFormBusinessSupportService>();
builder.Services.AddScoped<IMstInsuranceCompanyService, MstInsuranceCompanyService>();
builder.Services.AddScoped<IMstInsuranceFeeService, MstInsuranceFeeService>();
builder.Services.AddScoped<IMstInsuranceTypeService, MstInsuranceTypeService>();
builder.Services.AddScoped<IMstInventoryCostService, MstInventoryCostService>();
builder.Services.AddScoped<IMstInvoiceIDService, MstInvoiceIDService>();
builder.Services.AddScoped<IMstInvoiceSetupService, MstInvoiceSetupService>();
builder.Services.AddScoped<IMstMaintainTaskService, MstMaintainTaskService>();
builder.Services.AddScoped<IMstMaintainTaskItemService, MstMaintainTaskItemService>();
// Wave 18 Turbo-A Services (27 Mst* controllers):
builder.Services.AddScoped<IMstMapVINSupplyDistributionSumService, MstMapVINSupplyDistributionSumService>();
builder.Services.AddScoped<IMstMarriageService, MstMarriageService>();
builder.Services.AddScoped<IMstMinInventoryService, MstMinInventoryService>();
builder.Services.AddScoped<IMstMngRateTonKhoBanHangService, MstMngRateTonKhoBanHangService>();
builder.Services.AddScoped<IMstOrgCKSService, MstOrgCKSService>();
builder.Services.AddScoped<IMstParamPDIService, MstParamPDIService>();
builder.Services.AddScoped<IMstPartService, MstPartService>();
builder.Services.AddScoped<IMstPaymentTermService, MstPaymentTermService>();
builder.Services.AddScoped<IMstPaymentTypeService, MstPaymentTypeService>();
builder.Services.AddScoped<IMstPlantService, MstPlantService>();
builder.Services.AddScoped<IMstPointRegisService, MstPointRegisService>();
builder.Services.AddScoped<IMstPortService, MstPortService>();
builder.Services.AddScoped<IMstPortTypeService, MstPortTypeService>();
builder.Services.AddScoped<IMstPositionService, MstPositionService>();
builder.Services.AddScoped<IMstQualificationService, MstQualificationService>();
builder.Services.AddScoped<IMstQuotaService, MstQuotaService>();
builder.Services.AddScoped<IMstRateApprOrderModelMaxService, MstRateApprOrderModelMaxService>();
builder.Services.AddScoped<IMstRegistrationInfoService, MstRegistrationInfoService>();
builder.Services.AddScoped<IMstReqInvoiceTypeService, MstReqInvoiceTypeService>();
builder.Services.AddScoped<IMstSalesManCertificateService, MstSalesManCertificateService>();
builder.Services.AddScoped<IMstSalesManTypeService, MstSalesManTypeService>();
builder.Services.AddScoped<IMstSalesManTypeCertificateService, MstSalesManTypeCertificateService>();
builder.Services.AddScoped<IMstSalesOrderTypeService, MstSalesOrderTypeService>();
builder.Services.AddScoped<IMstSalesPolicyService, MstSalesPolicyService>();
builder.Services.AddScoped<IMstSettingRunJobService, MstSettingRunJobService>();
builder.Services.AddScoped<IMstSourceInvoiceService, MstSourceInvoiceService>();
builder.Services.AddScoped<IMstStorageService, MstStorageService>();
// Wave 19 FINAL-A Services (26 non-Rpt* controllers cuối cùng):
builder.Services.AddScoped<IMstStorageAreaRateService, MstStorageAreaRateService>();
builder.Services.AddScoped<IMstStorageGlobalService, MstStorageGlobalService>();
builder.Services.AddScoped<IMstSysConfigInvoiceService, MstSysConfigInvoiceService>();
builder.Services.AddScoped<IMstTCGCarPriceService, MstTCGCarPriceService>();
builder.Services.AddScoped<IMstTCGCarSalePriceService, MstTCGCarSalePriceService>();
builder.Services.AddScoped<IMstTrainingService, MstTrainingService>();
builder.Services.AddScoped<IMstTrainingDtlService, MstTrainingDtlService>();
builder.Services.AddScoped<IMstTranspFeeService, MstTranspFeeService>();
builder.Services.AddScoped<IMstTransporterService, MstTransporterService>();
builder.Services.AddScoped<IMstTransporterCarService, MstTransporterCarService>();
builder.Services.AddScoped<IMstTransporterDriverService, MstTransporterDriverService>();
builder.Services.AddScoped<IMstUnitPriceAVNService, MstUnitPriceAVNService>();
builder.Services.AddScoped<IMstUnitPriceGPSService, MstUnitPriceGPSService>();
builder.Services.AddScoped<IMstUPAVMSpecService, MstUPAVMSpecService>();
builder.Services.AddScoped<IMstVINProductionYearActualService, MstVINProductionYearActualService>();
builder.Services.AddScoped<IMstWarrantyExpiresService, MstWarrantyExpiresService>();
builder.Services.AddScoped<IMstWSPriceGroupService, MstWSPriceGroupService>();
builder.Services.AddScoped<IMstWSPriceGroupProvinceService, MstWSPriceGroupProvinceService>();
builder.Services.AddScoped<IMstZoneService, MstZoneService>();
builder.Services.AddScoped<IMMSMstCarColorService, MMSMstCarColorService>();
builder.Services.AddScoped<IMMSMstCarModelService, MMSMstCarModelService>();
builder.Services.AddScoped<IMMSMstCarSpecService, MMSMstCarSpecService>();
builder.Services.AddScoped<IMMSMstMnfPlOrderTypeService, MMSMstMnfPlOrderTypeService>();
builder.Services.AddScoped<ISysGroupService, SysGroupService>();
builder.Services.AddScoped<ISysUserService, SysUserService>();
builder.Services.AddScoped<IZTempMstProvinceService, ZTempMstProvinceService>();
builder.Services.AddScoped<IOrdSalesOrderStatusHqService, OrdSalesOrderStatusHqService>();
builder.Services.AddScoped<IMstLoaiThungService, MstLoaiThungService>();
// Turbo-B Reports Services (89/89 Rpt*):
builder.Services.AddTurboBWave1Reports();
builder.Services.AddTurboBWave2Reports();
builder.Services.AddTurboBWave3Reports();
builder.Services.AddTurboBWave4Reports();
builder.Services.AddTurboBWave5Reports();
builder.Services.AddTurboBWave6Reports();
builder.Services.AddScoped<IPivotLxxExpectService, PivotLxxExpectService>();
builder.Services.AddScoped<IPenaltyPmtDelayDetailService, PenaltyPmtDelayDetailService>();
builder.Services.AddScoped<IBiAnalyticsService, BiAnalyticsService>();
builder.Services.AddScoped<IBiFisService, BiFisService>();
builder.Services.AddScoped<IThiOnlineService, ThiOnlineService>();
builder.Services.AddScoped<ITemplateExportService, TemplateExportService>();
builder.Services.AddScoped<IAuditTrailService, AuditTrailService>();
builder.Services.AddScoped<ILotGenealogyService, LotGenealogyService>();
builder.Services.AddScoped<DbSeeder>();

// Client HĐĐT (QinvoiceLite). Timeout cao cho cold-start Render free.
builder.Services.AddHttpClient<IQinvoiceClient, QinvoiceClient>(c => c.Timeout = TimeSpan.FromSeconds(120));
// Client kế toán (MiniAccounting) — tự sinh bút toán khi xác nhận đơn.
builder.Services.AddHttpClient<IMiniAccountingClient, MiniAccountingClient>(c => c.Timeout = TimeSpan.FromSeconds(120));
// Client kho (MiniWMS) — xuất kho khi giao đơn.
builder.Services.AddHttpClient<IWmsClient, WmsClient>(c => c.Timeout = TimeSpan.FromSeconds(20));
// Client đối soát (MiniReconcile) — đẩy công nợ khi xác nhận đơn.
builder.Services.AddHttpClient<IReconcileClient, ReconcileClient>(c => c.Timeout = TimeSpan.FromSeconds(20));

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.AddFleetObs();
builder.Services.AddSingleton<IVinaCopilotTool, CheckDealerCreditAndGuaranteeTool>();
builder.Services.AddSingleton<IVinaCopilotTool, SearchVinAndCarStockTool>();
builder.Services.AddSingleton<IVinaCopilotTool, CreateDealerSorDraftTool>();
builder.Services.AddSingleton<IVinaCopilotTool, CheckDeliveryOrderStatusTool>();
builder.Services.AddSingleton<IVinaCopilotTool, GetBiFisAndThiOnlineSummaryTool>();
builder.Services.AddVinaCorePlatform(opts =>
{
    opts.ConnectionString = conn;
    opts.SystemCode = "MiniDMS";
    opts.Persona = new VinaCopilotPersona(
        BotName: "DmsDealerCopilot",
        SystemCode: "MiniDMS",
        RoleTitle: "Trợ lý Điều phối Đại lý · Dealer, Sales, Finance & Admin",
        WelcomeMessage: "Xin chào! Tôi là DmsDealerCopilot của MiniDMS. Tôi hỗ trợ tra cứu hạn mức tín dụng & bảo lãnh ngân hàng, tồn kho Car_VIN/Car_Car, lệnh xuất xe LXX, KPI BI FIS/ThiOnline và lập nháp đơn SOR (luôn xác nhận trước khi lưu DB).",
        SuggestedPrompts:
        [
            "Kiểm tra hạn mức tín dụng và bảo lãnh DL001",
            "Tìm số VIN và tồn kho xe Tucson",
            "Tạo nháp đơn SOR 2 xe Tucson cho đại lý DL001",
            "Kiểm tra trạng thái lệnh xuất xe LXX",
            "Tổng hợp KPI BI FIS và ThiOnline"
        ],
        SystemInstruction: "Luôn kiểm tra phân quyền vai trò (Dealer, Sales, Finance, Admin), ưu tiên gọi tool tra cứu DB thật và bắt buộc xuất Thẻ Xác Nhận khi tạo nháp đơn SOR.");
    opts.ResolveActor = http =>
    {
        var user = http.User;
        if (user.Identity?.IsAuthenticated == true)
        {
            var uid = user.FindFirstValue("sub")
                ?? user.FindFirstValue(ClaimTypes.NameIdentifier)
                ?? user.FindFirstValue("email")
                ?? user.Identity.Name
                ?? "authenticated-user";
            var email = user.FindFirstValue("email")
                ?? user.FindFirstValue(ClaimTypes.Email)
                ?? (user.Identity.Name?.Contains('@') == true ? user.Identity.Name : null);
            var fullName = user.FindFirstValue("name")
                ?? user.FindFirstValue(ClaimTypes.Name)
                ?? email;
            var roles = user.FindAll(ClaimTypes.Role)
                .Concat(user.FindAll("role"))
                .Concat(user.FindAll("roles"))
                .SelectMany(c => c.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            if (roles.Count == 0)
            {
                roles.Add("Dealer");
            }
            if (roles.Contains("Accounting", StringComparer.OrdinalIgnoreCase)
                && !roles.Contains("Finance", StringComparer.OrdinalIgnoreCase))
            {
                roles.Add("Finance");
            }

            return new CopilotActorContext(
                UserId: uid,
                Email: email,
                FullName: fullName,
                Roles: roles,
                TenantId: user.FindFirstValue(MiniDMS.Data.TenantContext.ClaimType) ?? user.FindFirstValue("tenant_id"),
                IpAddress: http.Connection.RemoteIpAddress?.ToString());
        }

        return new CopilotActorContext(
            UserId: "guest",
            Email: null,
            FullName: "Khách chưa đăng nhập",
            Roles: ["Guest"],
            IpAddress: http.Connection.RemoteIpAddress?.ToString());
    };
});
builder.Services.AddControllers();

var app = builder.Build();
app.UseForwardedHeaders();
app.UseFleetObs();
FleetObs.ReportLicense(ssoAuthority, "minidms");

static async Task InitializeDatabaseAsync(IServiceProvider services, Microsoft.Extensions.Logging.ILogger logger, string conn)
{
    await using var startupLock = await VinaCore.Core.Data.VinaSafeMigrator.LockStartupAsync(conn, "minidms");
    using var scope = services.CreateScope();
    // DbSeeder tự bỏ qua user/dữ liệu demo khi DISABLE_DEMO_SEED=true trên Production (vẫn tạo schema + role + admin).
    await scope.ServiceProvider.GetRequiredService<DbSeeder>().SeedAsync();
    logger.LogInformation("Khởi tạo cơ sở dữ liệu MiniDMS hoàn tất (DISABLE_DEMO_SEED={Disabled}).",
        string.Equals(Environment.GetEnvironmentVariable("DISABLE_DEMO_SEED"), "true", StringComparison.OrdinalIgnoreCase));
}

// Trên Render Free + Neon PostgreSQL: seed bất đồng bộ sau khi mở cổng HTTP để tránh timeout port-scan; SQLite & Testing giữ đồng bộ.
if (usePostgres && !app.Environment.IsEnvironment("Testing"))
{
    app.Lifetime.ApplicationStarted.Register(() =>
    {
        _ = Task.Run(async () =>
        {
            for (var attempt = 1; attempt <= 2; attempt++)
            {
                try
                {
                    await InitializeDatabaseAsync(app.Services, app.Logger, conn);
                    return;
                }
                catch (Exception ex)
                {
                    app.Logger.LogError(ex, "Lỗi khi seed dữ liệu PostgreSQL trên nền (lần {Attempt}/2).", attempt);
                    if (attempt < 2)
                    {
                        await Task.Delay(TimeSpan.FromSeconds(3));
                    }
                }
            }
        });
    });
}
else
{
    await InitializeDatabaseAsync(app.Services, app.Logger, conn);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(errApp => errApp.Run(async ctx =>
    {
        ctx.Response.StatusCode = StatusCodes.Status500InternalServerError;
        ctx.Response.ContentType = "application/json; charset=utf-8";
        await ctx.Response.WriteAsJsonAsync(new { error = "Đã xảy ra lỗi hệ thống nội bộ." });
    }));
    app.UseHsts();
}

app.Use(async (ctx, next) =>
{
    if (ctx.Request.Path.Equals("/index.html", StringComparison.OrdinalIgnoreCase))
    {
        ctx.Response.Redirect("/" + ctx.Request.QueryString.Value, permanent: true);
        return;
    }
    await next();
});
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();

// Multi-tenant: OrgId của request = claim "OrgId" của user đăng nhập. Đặt TRƯỚC khi controller dùng AppDbContext.
app.Use(async (ctx, next) =>
{
    var tenant = ctx.RequestServices.GetRequiredService<MiniDMS.Data.ITenantContext>();
    var claim = ctx.User?.FindFirst(MiniDMS.Data.TenantContext.ClaimType)?.Value;
    if (Guid.TryParse(claim, out var orgId))
        tenant.OrgId = orgId;
    if (ctx.User?.Identity?.IsAuthenticated == true)
    {
        var dealer = ctx.User.FindFirst(MiniDMS.Data.TenantContext.DealerCodeClaim)?.Value
            ?? ctx.User.FindFirst("dealerCode")?.Value;
        var flagHq = ctx.User.FindFirst(MiniDMS.Data.TenantContext.FlagHqClaim)?.Value
            ?? ctx.User.FindFirst("flagHQ")?.Value;
        tenant.DealerCode = string.IsNullOrWhiteSpace(dealer) ? null : dealer;
        tenant.UserCode = ctx.User.FindFirst(MiniDMS.Data.TenantContext.UserCodeClaim)?.Value
            ?? ctx.User.FindFirst("email")?.Value ?? ctx.User.FindFirst("sub")?.Value;
        tenant.IsHQ = MiniDMS.Services.AccessRules.SeesAllDealers(ctx.User, tenant.DealerCode, flagHq);
    }
    await next();
});
app.Use(MiniDMS.Services.SessionTenant.InvokeAsync);

app.UseAuthorization();

// Vai lạ, vai "service" hay người chưa được gán tổ chức: đăng nhập được nhưng không dùng được API nghiệp vụ.
app.Use(async (ctx, next) =>
{
    var endpoint = ctx.GetEndpoint();
    if (ctx.User.Identity?.IsAuthenticated == true && MiniDMS.Services.AccessRules.IsExternal(ctx.User)
        && endpoint != null // trợ lý đọc và soạn dữ liệu theo vai nên cũng là nghiệp vụ
        && (endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.Mvc.Controllers.ControllerActionDescriptor>() != null || ctx.Request.Path.StartsWithSegments("/api/v1/copilot"))
        && endpoint.Metadata.GetMetadata<Microsoft.AspNetCore.Authorization.IAllowAnonymous>() == null)
    {
        ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        await ctx.Response.WriteAsJsonAsync(new { errorCode = "ACCOUNT_NOT_ASSIGNED", error = "Tài khoản chưa được cấp vai trò trong hệ thống. Hãy nhờ quản trị viên cấp quyền." });
        return;
    }
    await next();
});

// Lưu đụng nhau hoặc vướng khóa trong cơ sở dữ liệu: báo 409 dễ hiểu thay cho lỗi 500.
app.Use(async (ctx, next) =>
{
    try { await next(); }
    catch (Microsoft.EntityFrameworkCore.DbUpdateException ex) when (!ctx.Response.HasStarted)
    {
        app.Logger.LogWarning(ex, "Không lưu được dữ liệu: {Path}", ctx.Request.Path);
        ctx.Response.StatusCode = StatusCodes.Status409Conflict;
        await ctx.Response.WriteAsJsonAsync(new { error = ex is Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException
            ? "Dữ liệu vừa được người khác thay đổi. Hãy tải lại rồi thử lại."
            : "Không lưu được: dữ liệu bị trùng mã, thiếu bản ghi liên quan hoặc đang được chứng từ khác sử dụng." });
    }
    catch (MiniDMS.Services.CarDomainException ex) when (!ctx.Response.HasStarted) // controller nào chưa tự bắt thì vẫn trả đúng mã lỗi
    {
        ctx.Response.StatusCode = ex.StatusCode;
        await ctx.Response.WriteAsJsonAsync(new { errorCode = ex.ErrorCode, error = ex.Message });
    }
});

app.MapVinaSsoAuthEndpoints(o =>
{
    o.Authority = ssoAuthority;
    o.LegacyPasswordClientSecret = ssoClientSecret;
});

app.MapControllers();
app.MapApprovalMatrixEndpoints(conn);
app.UseVinaCorePlatform();
app.MapGet("/healthz", () => "ok");

// Nightly backup (fleet-db-backups repo): app free-tier chạy SQLite (không có Postgres ngoài để pg_dump),
// nên phát nguyên file .db qua endpoint riêng, khoá bằng token so khớp env BACKUP_TOKEN (KHÔNG dùng cookie Identity).
app.MapGet("/admin/backup/db", async (HttpContext ctx) =>
{
    var expected = Environment.GetEnvironmentVariable("BACKUP_TOKEN");
    if (string.IsNullOrEmpty(expected) || ctx.Request.Headers["X-Backup-Token"] != expected)
        return Results.Unauthorized();
    if (MiniDMS.Data.DbUtil.IsPostgres(conn))
        return Results.BadRequest(new { error = "App này dùng Postgres, backup qua pg_dump, không qua endpoint này." });
    var csb = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(conn);
    var path = csb.DataSource;
    if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
        return Results.NotFound(new { error = "Không tìm thấy file DB: " + path });
    await using (var sqliteConn = new Microsoft.Data.Sqlite.SqliteConnection(csb.ConnectionString))
    {
        await sqliteConn.OpenAsync();
        await using var cmd = sqliteConn.CreateCommand();
        cmd.CommandText = "PRAGMA wal_checkpoint(TRUNCATE);";
        await cmd.ExecuteNonQueryAsync();
    }
    return Results.File(await File.ReadAllBytesAsync(path), "application/octet-stream", Path.GetFileName(path));
});

app.MapFallbackToFile("index.html");
app.Run();

public partial class Program { }
