using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using VinaCore.Core.Copilot;

namespace MiniDMS.Services;

internal static partial class DmsCopilotToolHelper
{
    public static IServiceScope CreateTenantScope(IServiceScopeFactory scopeFactory, CopilotActorContext actor)
    {
        var scope = scopeFactory.CreateScope();
        var tenant = scope.ServiceProvider.GetRequiredService<ITenantContext>();
        tenant.OrgId = Guid.TryParse(actor.TenantId, out var parsed)
            ? parsed
            : TenantContext.DefaultOrgId;
        return scope;
    }

    public static string? GetArgString(IReadOnlyDictionary<string, object?> args, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (args.TryGetValue(k, out var val) && val is not null)
            {
                var s = val.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(s)) return s;
            }
        }
        return null;
    }

    public static int? GetArgInt(IReadOnlyDictionary<string, object?> args, params string[] keys)
    {
        foreach (var k in keys)
        {
            if (args.TryGetValue(k, out var val) && val is not null)
            {
                if (val is int i) return i;
                if (val is long l) return (int)l;
                if (val is double d) return (int)Math.Round(d);
                if (int.TryParse(val.ToString(), out var parsed)) return parsed;
            }
        }
        return null;
    }

    public static string NormalizeAscii(string? input)
    {
        if (string.IsNullOrWhiteSpace(input)) return string.Empty;
        var formD = input.Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(formD.Length);
        foreach (var ch in formD)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark) continue;
            sb.Append(ch switch
            {
                'đ' => 'd',
                'Đ' => 'd',
                _ => char.ToLowerInvariant(ch)
            });
        }
        return sb.ToString();
    }

    public static string? ExtractDealerCode(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var m = DealerCodeRegex().Match(text.ToUpperInvariant());
        return m.Success ? m.Value : null;
    }

    public static string? ExtractBankCode(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var m = BankCodeRegex().Match(text.ToUpperInvariant());
        return m.Success ? m.Value : null;
    }

    public static string? ExtractDeliveryOrderNo(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var m = DoNoRegex().Match(text.ToUpperInvariant());
        return m.Success ? m.Value : null;
    }

    public static string? ResolveModelAlias(string? text)
    {
        var norm = NormalizeAscii(text);
        if (string.IsNullOrWhiteSpace(norm)) return null;
        if (norm.Contains("tucson") || norm.Contains("nx4e")) return "NX4E";
        if (norm.Contains("accent") || norm.Contains("bn7i")) return "BN7I";
        if (norm.Contains("santa fe") || norm.Contains("santafe") || norm.Contains("mx5")) return "MX5";
        if (norm.Contains("creta") || norm.Contains("su2i")) return "SU2I";
        if (norm.Contains("palisade") || norm.Contains("lx2")) return "LX2";
        if (norm.Contains("stargazer") || norm.Contains("ks-cbu")) return "KS";
        return null;
    }

    public static string? ResolveColorAlias(string? text)
    {
        var norm = NormalizeAscii(text);
        if (string.IsNullOrWhiteSpace(norm)) return null;
        if (norm.Contains("trang") || norm.Contains("w3h") || norm.Contains("white")) return "W3H";
        if (norm.Contains("xam") || norm.Contains("n9v") || norm.Contains("gray")) return "N9V";
        if (norm.Contains("den") || norm.Contains("a2b") || norm.Contains("black")) return "A2B";
        if (norm.Contains("do") || norm.Contains("r2p") || norm.Contains("red")) return "R2P";
        return null;
    }

    public static int? ExtractQuantity(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return null;
        var m = QtyRegex().Match(NormalizeAscii(text));
        return m.Success && int.TryParse(m.Groups[1].Value, out var q) ? q : null;
    }

    [GeneratedRegex(@"\b(?:DL\d{2,4}|VS\d{2,4}|HTCVN)\b")]
    private static partial Regex DealerCodeRegex();

    [GeneratedRegex(@"\b(?:VCB|TCB|MBB|BIDV|CTG|ACB|VPB|VIB)\b")]
    private static partial Regex BankCodeRegex();

    [GeneratedRegex(@"\b\d{4}LXX\d{3,6}\b")]
    private static partial Regex DoNoRegex();

    [GeneratedRegex(@"\b(\d{1,3})\s*(?:xe|chiec|don)\b")]
    private static partial Regex QtyRegex();
}

/// <summary>
/// Tool 1 (ReadOnly): Tra cứu hạn mức tín dụng đại lý và thư bảo lãnh ngân hàng đang mở.
/// </summary>
public sealed class CheckDealerCreditAndGuaranteeTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "check_dealer_credit_and_guarantee";
    public string DisplayName => "Tra cứu Hạn mức Tín dụng & Bảo lãnh Ngân hàng";
    public string Description => "Kiểm tra hạn mức tín dụng theo cặp Đại lý/Ngân hàng, dư nợ bảo lãnh đang mở, mức sử dụng (%) và số bảo lãnh sắp/quá hạn.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Dealer", "Finance", "Accounting", "Admin"];

    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("dealerCode", "string", "Mã đại lý (VD: DL001, VS058, DL002)"),
        new("bankCode", "string", "Mã ngân hàng bảo lãnh (VD: VCB, TCB, MBB, BIDV, CTG, ACB)"),
        new("query", "string", "Câu hỏi tra cứu hạn mức & bảo lãnh")
    ];

    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "hạn mức tín dụng", "bảo lãnh ngân hàng", "tín dụng đại lý",
        "bảo lãnh", "hạn mức", "công nợ bảo lãnh", "credit", "guarantee"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = DmsCopilotToolHelper.CreateTenantScope(scopeFactory, actor);
        var bi = scope.ServiceProvider.GetRequiredService<IBiAnalyticsService>();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var query = DmsCopilotToolHelper.GetArgString(arguments, "query");
        var dealerCode = DmsCopilotToolHelper.GetArgString(arguments, "dealerCode")
            ?? DmsCopilotToolHelper.ExtractDealerCode(query);
        var bankCode = DmsCopilotToolHelper.GetArgString(arguments, "bankCode")
            ?? DmsCopilotToolHelper.ExtractBankCode(query);

        var data = await bi.GetCreditGuaranteeUtilizationAsync(dealerCode, bankCode);
        var activeGuarantees = await db.PmtGuarantees.AsNoTracking()
            .Where(g => g.GuaranteeStatus == "A" || g.GuaranteeStatus == "P")
            .Where(g => string.IsNullOrEmpty(dealerCode) || g.DealerCode == dealerCode)
            .Where(g => string.IsNullOrEmpty(bankCode) || g.BankCode == bankCode)
            .OrderByDescending(g => g.Id)
            .Take(5)
            .AsNoTracking().ToListAsync(ct);

        var rows = data.Items.Take(8).Select(r => (IReadOnlyList<string>)
        [
            $"{r.DealerCode} · {r.DealerName}",
            r.BankCode,
            $"{r.CreditLimit:N0} đ",
            $"{r.OpenExposure:N0} đ",
            $"{r.AvailableLimit:N0} đ",
            $"{r.UtilizationPercent:N1}%",
            r.RiskLevel
        ]).ToList();

        var table = new CopilotTableData(
            Title: "Hạn mức Tín dụng & Bảo lãnh Ngân hàng",
            Columns: ["Đại lý", "NH", "Hạn mức", "Đang mở", "Khả dụng", "Sử dụng", "Rủi ro"],
            Rows: rows);

        var scopeLabel = dealerCode ?? "toàn mạng lưới";
        var summary = $"Hạn mức tín dụng ({scopeLabel}): Tổng hạn mức {data.TotalCreditLimit:N0} đ, đang mở {data.TotalOpenExposure:N0} đ ({data.OverallUtilizationPercent:N1}%), còn khả dụng {data.TotalAvailableLimit:N0} đ. Có {data.TotalActiveGuarantees} thư bảo lãnh hiệu lực ({data.ExpiringSoonGuarantees} sắp hạn ≤5 ngày, {data.OverdueGuarantees} quá hạn).";

        if (activeGuarantees.Count > 0)
        {
            var latestCodes = string.Join(", ", activeGuarantees.Select(g => g.GuaranteeNo));
            summary += $" Bảo lãnh gần nhất: {latestCodes}.";
        }

        return new CopilotToolResult(
            Summary: summary,
            Table: table,
            ExportLinks:
            [
                new("Xuất Excel Hạn mức", "xlsx", "/api/v1/bi/credit-guarantee-utilization/export.xlsx"),
                new("Tải PDF Hạn mức", "pdf", "/api/v1/bi/credit-guarantee-utilization/export.pdf")
            ],
            EntityCode: dealerCode ?? data.Items.FirstOrDefault()?.DealerCode,
            RawData: data);
    }
}

/// <summary>
/// Tool 2 (ReadOnly): Tìm kiếm tồn kho Car_VIN và Car_Car theo dòng xe, màu sắc, kho bãi hoặc số VIN.
/// </summary>
public sealed class SearchVinAndCarStockTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "search_vin_and_car_stock";
    public string DisplayName => "Tìm kiếm Tồn kho Số VIN & Xe Phân phối (Car_VIN / Car_Car)";
    public string Description => "Tra cứu số khung Car_VIN và xe phân phối Car_Car theo dòng xe, màu sắc, kho hiện tại hoặc mã VIN.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Dealer", "Sales", "Finance", "Accounting", "Warehouse", "Admin"];

    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("model", "string", "Dòng xe hoặc ModelCode (VD: Tucson, Accent, Santa Fe, NX4E-CKD)"),
        new("color", "string", "Màu xe hoặc ColorCode (VD: Trắng, Đen, Đỏ, Xám, W3H/BLK)"),
        new("storage", "string", "Mã kho hiện tại (StorageCodeCurrent)"),
        new("vin", "string", "Số khung VIN cần tìm"),
        new("query", "string", "Từ khóa tìm kiếm tồn kho xe / VIN")
    ];

    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "tồn kho xe", "tìm vin", "tồn vin", "kho xe", "số vin",
        "tìm xe", "tồn kho", "ghép vin", "stock"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = DmsCopilotToolHelper.CreateTenantScope(scopeFactory, actor);
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var query = DmsCopilotToolHelper.GetArgString(arguments, "query");
        var rawModel = DmsCopilotToolHelper.GetArgString(arguments, "model");
        var modelAlias = DmsCopilotToolHelper.ResolveModelAlias(rawModel ?? query) ?? rawModel;
        var rawColor = DmsCopilotToolHelper.GetArgString(arguments, "color");
        var colorAlias = DmsCopilotToolHelper.ResolveColorAlias(rawColor ?? query) ?? rawColor;
        var storage = DmsCopilotToolHelper.GetArgString(arguments, "storage");
        var vinArg = DmsCopilotToolHelper.GetArgString(arguments, "vin");

        var vinQuery = db.CarVins.AsNoTracking().AsQueryable();
        var carQuery = db.CarCars.AsNoTracking().Where(c => c.FlagActive == "1");

        if (!string.IsNullOrWhiteSpace(modelAlias))
        {
            var pat = $"%{modelAlias.Trim()}%";
            vinQuery = vinQuery.Where(v => v.ModelCode != null && EF.Functions.Like(v.ModelCode, pat));
            carQuery = carQuery.Where(c => EF.Functions.Like(c.ModelCode, pat));
        }

        if (!string.IsNullOrWhiteSpace(colorAlias))
        {
            var pat = $"%{colorAlias.Trim()}%";
            vinQuery = vinQuery.Where(v => v.ColorCode != null && EF.Functions.Like(v.ColorCode, pat));
            carQuery = carQuery.Where(c => c.ColorCode != null && EF.Functions.Like(c.ColorCode, pat));
        }

        if (!string.IsNullOrWhiteSpace(storage))
        {
            var pat = $"%{storage.Trim()}%";
            vinQuery = vinQuery.Where(v => v.StorageCodeCurrent != null && EF.Functions.Like(v.StorageCodeCurrent, pat));
            carQuery = carQuery.Where(c => c.MapVINStorage != null && EF.Functions.Like(c.MapVINStorage, pat));
        }

        if (!string.IsNullOrWhiteSpace(vinArg) && vinArg.Length >= 6)
        {
            var pat = $"%{vinArg.Trim()}%";
            vinQuery = vinQuery.Where(v => EF.Functions.Like(v.VIN, pat));
            carQuery = carQuery.Where(c => c.VIN != null && EF.Functions.Like(c.VIN, pat));
        }

        var totalVins = await vinQuery.CountAsync(ct);
        var mappedVinSet = (await db.CarCars.AsNoTracking()
            .Where(c => c.FlagActive == "1" && c.VIN != null && c.VIN != "")
            .Select(c => c.VIN!)
            .ToListAsync(ct)).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var vins = await vinQuery.OrderByDescending(v => v.Id).Take(10).ToListAsync(ct);
        var totalCars = await carQuery.CountAsync(ct);
        var cars = await carQuery.OrderByDescending(c => c.Id).Take(6).ToListAsync(ct);

        var availCount = vins.Count(v => !mappedVinSet.Contains(v.VIN));
        var rows = new List<IReadOnlyList<string>>();
        foreach (var v in vins.Take(7))
        {
            var isMapped = mappedVinSet.Contains(v.VIN);
            rows.Add([
                v.VIN,
                v.ModelCode ?? "-",
                v.SpecCode ?? "-",
                v.ColorCode ?? "-",
                v.StorageCodeCurrent ?? v.StorageCodeInit ?? "-",
                isMapped ? "Đã MapVIN" : "Khả dụng (Kho)"
            ]);
        }
        foreach (var c in cars.Take(3))
        {
            rows.Add([
                $"{c.CarId}{(string.IsNullOrWhiteSpace(c.VIN) ? "" : $" ({c.VIN})")}",
                c.ModelCode,
                c.SpecCode,
                c.ColorCode ?? "-",
                $"{c.DealerCode} · {c.MapVINStorage ?? "-"}",
                $"Car_Car ({c.DeliveryStatus})"
            ]);
        }

        var filterTag = string.Join(" / ", new[] { modelAlias, colorAlias, storage, vinArg }.Where(x => !string.IsNullOrWhiteSpace(x)));
        var scopeDesc = string.IsNullOrWhiteSpace(filterTag) ? "toàn kho" : $"theo bộ lọc [{filterTag}]";

        return new CopilotToolResult(
            Summary: $"Kết quả tồn kho {scopeDesc}: tìm thấy {totalVins:N0} số khung trong Car_VIN (trong top {vins.Count} có {availCount} VIN sẵn sàng ghép) và {totalCars:N0} xe phân phối Car_Car đang hoạt động.",
            Table: new CopilotTableData(
                Title: "Danh sách Car_VIN & Car_Car",
                Columns: ["Số VIN / CarId", "Model", "Spec", "Màu", "Kho / Đại lý", "Trạng thái"],
                Rows: rows),
            ExportLinks:
            [
                new("Xuất Excel Car_VIN", "xlsx", "/api/v1/car-vins/export.xlsx"),
                new("Báo cáo Tổng hợp PDF", "pdf", "/api/v1/export/dms-summary.pdf")
            ],
            EntityCode: vins.FirstOrDefault()?.VIN ?? cars.FirstOrDefault()?.CarId);
    }
}

/// <summary>
/// Tool 3 (Mutating — Confirm Card bắt buộc!): Tạo nháp Đơn đặt hàng đại lý (Ord_SalesOrderRoot, SORStatus='P').
/// </summary>
public sealed class CreateDealerSorDraftTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "create_dealer_sor_draft";
    public string DisplayName => "Tạo Nháp Đơn đặt hàng Đại lý (Ord_SalesOrderRoot)";
    public string Description => "Chuẩn bị và lưu đơn đặt hàng nháp (SORStatus='P') vào bảng Ord_SalesOrderRoot kèm chi tiết dòng xe. Bắt buộc xác nhận trước khi ghi DB.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.Mutating;
    public IReadOnlyList<string> AllowedRoles => ["Dealer", "Sales", "Admin"];

    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("dealerCode", "string", "Mã đại lý đặt hàng (VD: DL001, VS058)"),
        new("model", "string", "Dòng xe hoặc ModelCode (VD: Tucson, Accent, NX4E-CKD)"),
        new("specCode", "string", "Mã đặc tả xe SpecCode (VD: NX4E-PRE-01)"),
        new("colorCode", "string", "Mã màu xe (VD: N9V/BLK, W3H/BLK)"),
        new("quantity", "integer", "Số lượng xe đặt hàng (1-50)"),
        new("soType", "string", "Loại đơn: P (Kế hoạch) hoặc U (Ngoài kế hoạch)", EnumValues: ["U", "P"]),
        new("query", "string", "Yêu cầu đặt hàng gốc")
    ];

    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "tạo đơn đặt hàng", "lập đơn đặt hàng", "đặt hàng đại lý",
        "tạo nháp sor", "tạo sor", "lập đơn sor", "đơn sor", "tạo đơn sor", "sales order"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = DmsCopilotToolHelper.CreateTenantScope(scopeFactory, actor);
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var sorSvc = scope.ServiceProvider.GetRequiredService<IOrdSalesOrderRootService>();

        var query = DmsCopilotToolHelper.GetArgString(arguments, "query");
        var explicitDealer = DmsCopilotToolHelper.GetArgString(arguments, "dealerCode")
            ?? DmsCopilotToolHelper.ExtractDealerCode(query);

        if (string.IsNullOrWhiteSpace(explicitDealer) && !string.IsNullOrWhiteSpace(actor.Email))
        {
            var emailLower = actor.Email.Trim().ToLowerInvariant();
            explicitDealer = await db.SysUsers.AsNoTracking()
                .Where(u => u.Email != null && u.Email.ToLower() == emailLower)
                .Select(u => u.DealerCode)
                .FirstOrDefaultAsync(ct);
        }

        var dealer = !string.IsNullOrWhiteSpace(explicitDealer)
            ? await db.MstDealers.AsNoTracking().FirstOrDefaultAsync(d => d.DealerCode == explicitDealer, ct)
            : null;

        dealer ??= await db.MstDealers.AsNoTracking()
            .Where(d => d.FlagActive == "1")
            .OrderBy(d => d.DealerCode == "DL001" ? 0 : 1)
            .ThenBy(d => d.Id)
            .FirstOrDefaultAsync(ct);

        var dealerCode = dealer?.DealerCode ?? explicitDealer ?? "DL001";

        var modelArg = DmsCopilotToolHelper.GetArgString(arguments, "model");
        var modelAlias = DmsCopilotToolHelper.ResolveModelAlias(modelArg ?? query) ?? modelArg;
        var specArg = DmsCopilotToolHelper.GetArgString(arguments, "specCode");

        MstCarSpec? spec = null;
        if (!string.IsNullOrWhiteSpace(specArg))
        {
            spec = await db.MstCarSpecs.AsNoTracking()
                .FirstOrDefaultAsync(s => s.SpecCode == specArg && s.FlagActive == "1", ct);
        }
        if (spec is null && !string.IsNullOrWhiteSpace(modelAlias))
        {
            var pat = $"%{modelAlias.Trim()}%";
            spec = await db.MstCarSpecs.AsNoTracking()
                .Where(s => s.FlagActive == "1" && (EF.Functions.Like(s.ModelCode, pat) || EF.Functions.Like(s.SpecDescription, pat)))
                .OrderBy(s => s.Id)
                .FirstOrDefaultAsync(ct);
        }
        spec ??= await db.MstCarSpecs.AsNoTracking()
            .Where(s => s.FlagActive == "1")
            .OrderBy(s => s.Id)
            .FirstOrDefaultAsync(ct);

        var modelCode = spec?.ModelCode ?? "NX4E-CKD";
        var specCode = spec?.SpecCode ?? "NX4E-PRE-01";
        var modelEntity = await db.MstCarModels.AsNoTracking()
            .FirstOrDefaultAsync(m => m.ModelCode == modelCode, ct);

        var colorArg = DmsCopilotToolHelper.GetArgString(arguments, "colorCode");
        var colorAlias = DmsCopilotToolHelper.ResolveColorAlias(colorArg ?? query) ?? colorArg;
        MstCarColor? color = null;
        if (!string.IsNullOrWhiteSpace(colorAlias))
        {
            var pat = $"%{colorAlias.Trim()}%";
            color = await db.MstCarColors.AsNoTracking()
                .Where(c => c.FlagActive == "1" && (c.ModelCode == modelCode || EF.Functions.Like(c.ColorCode, pat)))
                .Where(c => EF.Functions.Like(c.ColorCode, pat) || (c.ColorExtNameVN != null && EF.Functions.Like(c.ColorExtNameVN, pat)))
                .FirstOrDefaultAsync(ct);
        }
        color ??= await db.MstCarColors.AsNoTracking()
            .Where(c => c.ModelCode == modelCode && c.FlagActive == "1")
            .OrderBy(c => c.Id)
            .FirstOrDefaultAsync(ct);

        var colorCode = color?.ColorCode ?? "N9V/BLK";
        var qty = Math.Clamp(
            DmsCopilotToolHelper.GetArgInt(arguments, "quantity")
            ?? DmsCopilotToolHelper.ExtractQuantity(query)
            ?? 1,
            1,
            50);

        var normQuery = DmsCopilotToolHelper.NormalizeAscii(query);
        var rawSoType = DmsCopilotToolHelper.GetArgString(arguments, "soType");
        var soType = string.Equals(rawSoType, "P", StringComparison.OrdinalIgnoreCase)
            || normQuery.Contains("ke hoach")
            ? OrdSalesOrderRootConst.SOType.Plan
            : OrdSalesOrderRootConst.SOType.UnPlan;

        var sorCode = await sorSvc.GetSeqForOrdSalesOrderRootAsync(soType);
        var unitPrice = spec?.UnitPrice > 0m ? spec.UnitPrice : 859_000_000m;

        var req = new OrdSalesOrderRootCreateReq
        {
            SORCode = sorCode,
            SOType = soType,
            DealerCode = dealerCode,
            SPCode = "CSC",
            MonthOrder = DateTime.Today.ToString("yyyy-MM"),
            OrderDate = DateTime.Today,
            AreaCode = dealer?.AreaCode,
            AreaName = dealer?.AreaName,
            DealerName = dealer?.DealerName,
            CompanyName = dealer?.CompanyName,
            PhoneNo = dealer?.DealerPhoneNo,
            TaxCode = dealer?.TaxCode,
            CompanyAddress = dealer?.CompanyAddress,
            Details =
            [
                new OrdSalesOrderRootDetailInputItem
                {
                    ModelCode = modelCode,
                    SpecCode = specCode,
                    ColorCode = colorCode,
                    ModelName = modelEntity?.ModelName,
                    SpecDescription = spec?.SpecDescription,
                    OCNDescription = spec?.OCNDescription,
                    Color_Int_Ext_VN = color?.Color_Int_Ext_VN,
                    Color_Int_Ext_EN = color?.Color_Int_Ext_EN,
                    UnitPriceInit = unitPrice,
                    RequestedQuantity = qty,
                    Remark = $"Khởi tạo nháp qua DmsDealerCopilot bởi {actor.Email ?? actor.UserId}"
                }
            ]
        };

        var created = await sorSvc.CreateDLAsync(req, actor.Email ?? actor.UserId);

        var table = new CopilotTableData(
            Title: $"Đơn đặt hàng nháp vừa khởi tạo · {created.SORCode}",
            Columns: ["Số SOR", "Loại", "Đại lý", "Model / Spec", "Màu", "SL đặt", "Đơn giá", "Trạng thái"],
            Rows:
            [
                [
                    created.SORCode,
                    created.SOType,
                    $"{created.DealerCode} · {created.DealerName ?? ""}".Trim(' ', '·'),
                    $"{modelCode} / {specCode}",
                    colorCode,
                    qty.ToString("N0"),
                    $"{unitPrice:N0} đ",
                    "Chờ duyệt (P)"
                ]
            ]);

        return new CopilotToolResult(
            Summary: $"Đã tạo thành công đơn đặt hàng nháp {created.SORCode} (trạng thái P - Chờ duyệt) cho đại lý {created.DealerCode} ({qty} xe {modelCode} · {specCode}, màu {colorCode}, đơn giá {unitPrice:N0} đ).",
            Table: table,
            ExportLinks:
            [
                new("Tổng hợp DMS Excel", "xlsx", "/api/v1/export/dms-summary.xlsx"),
                new("Tổng hợp DMS PDF", "pdf", "/api/v1/export/dms-summary.pdf")
            ],
            EntityCode: created.SORCode,
            RawData: new { created.Id, created.SORCode, created.DealerCode, created.SORStatus });
    }
}

/// <summary>
/// Tool 4 (ReadOnly): Kiểm tra trạng thái Lệnh xuất xe Car_DeliveryOrder và Pivot dự kiến có LXX.
/// </summary>
public sealed class CheckDeliveryOrderStatusTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "check_delivery_order_status";
    public string DisplayName => "Tra cứu Trạng thái Lệnh xuất xe (Car_DeliveryOrder & LXX)";
    public string Description => "Xem danh sách lệnh xuất xe Car_DeliveryOrder (P/A1/A2/F), số VIN giao nhận và thống kê xe đủ điều kiện dự kiến có LXX.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Dealer", "Sales", "Finance", "Accounting", "Warehouse", "Admin"];

    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("deliveryOrderNo", "string", "Số lệnh xuất xe (VD: 2606LXX00001)"),
        new("dealerCode", "string", "Mã đại lý nhận xe"),
        new("vin", "string", "Số VIN cần tra cứu lệnh xuất xe"),
        new("query", "string", "Từ khóa tra cứu lệnh xuất xe / LXX")
    ];

    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "lệnh xuất xe", "trạng thái lxx", "trạng thái giao nhận",
        "dự kiến có lxx", "tiến độ giao xe", "delivery order", "lxx"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = DmsCopilotToolHelper.CreateTenantScope(scopeFactory, actor);
        var doSvc = scope.ServiceProvider.GetRequiredService<ICarDeliveryOrderService>();
        var lxxSvc = scope.ServiceProvider.GetRequiredService<IPivotLxxExpectService>();

        var query = DmsCopilotToolHelper.GetArgString(arguments, "query");
        var doNo = DmsCopilotToolHelper.GetArgString(arguments, "deliveryOrderNo")
            ?? DmsCopilotToolHelper.ExtractDeliveryOrderNo(query);
        var dealerCode = DmsCopilotToolHelper.GetArgString(arguments, "dealerCode")
            ?? DmsCopilotToolHelper.ExtractDealerCode(query);
        var vin = DmsCopilotToolHelper.GetArgString(arguments, "vin");

        var doPage = await doSvc.SearchAsync(new CarDeliveryOrderSearchFilter
        {
            DeliveryOrderNo = doNo,
            DealerCode = dealerCode,
            DeliveryVIN = vin,
            PageIndex = 0,
            PageSize = 20
        });

        var pivot = await lxxSvc.GetPivotAsync(new PivotLxxExpectFilterDto
        {
            DealerCode = dealerCode,
            VIN = vin,
            PageIndex = 0,
            PageSize = 5
        });

        var pending = doPage.Items.Count(x => x.DeliveryOrderStatus == CarDeliveryOrderConst.Status.Pending);
        var approved = doPage.Items.Count(x => x.DeliveryOrderStatus is CarDeliveryOrderConst.Status.Approved1 or CarDeliveryOrderConst.Status.Approved2);
        var finished = doPage.Items.Count(x => x.DeliveryOrderStatus == CarDeliveryOrderConst.Status.Finished);

        var rows = doPage.Items.Take(8).Select(d => (IReadOnlyList<string>)
        [
            d.DeliveryOrderNo,
            d.DealerCode,
            d.TransportCompanyName ?? "-",
            d.Details.Count.ToString("N0"),
            CarDeliveryOrderConst.Status.Get(d.DeliveryOrderStatus),
            d.CreatedDate.ToString("dd/MM/yyyy")
        ]).ToList();

        return new CopilotToolResult(
            Summary: $"Lệnh xuất xe (Car_DeliveryOrder): tìm thấy {doPage.TotalCount:N0} lệnh (trong danh sách: {pending} Chờ duyệt, {approved} Đã duyệt C1/C2, {finished} Hoàn tất). Pivot dự kiến có LXX ghi nhận {pivot.Summary.TotalCars:N0} xe đủ điều kiện với tỷ lệ hoàn thành nghĩa vụ TB {pivot.Summary.AvgDutyCompletedPercent:N1}%.",
            Table: new CopilotTableData(
                Title: "Danh sách Lệnh xuất xe (Car_DeliveryOrder)",
                Columns: ["Số LXX", "Đại lý", "Đơn vị vận tải", "Số xe", "Trạng thái", "Ngày tạo"],
                Rows: rows),
            ExportLinks:
            [
                new("Tổng hợp DMS Excel", "xlsx", "/api/v1/export/dms-summary.xlsx"),
                new("Tổng hợp DMS PDF", "pdf", "/api/v1/export/dms-summary.pdf")
            ],
            EntityCode: doPage.Items.FirstOrDefault()?.DeliveryOrderNo);
    }
}

/// <summary>
/// Tool 5 (ReadOnly): Tổng hợp chỉ số BI FIS (4 phân hệ) và KPI sát hạch ThiOnline.
/// </summary>
public sealed class GetBiFisAndThiOnlineSummaryTool(IServiceScopeFactory scopeFactory) : IVinaCopilotTool
{
    public string Name => "get_bi_fis_and_thionline_summary";
    public string DisplayName => "Tổng hợp KPI BI FIS & Sát hạch ThiOnline";
    public string Description => "Đọc tổng hợp chỉ số đồng bộ 4 phân hệ API.BI.FIS (TCKT, BHMKT, DICHVU, PTDL_CSKH) và KPI sát hạch TVBH/CSKH từ API.ThiOnline.";
    public CopilotAccessMode AccessMode => CopilotAccessMode.ReadOnly;
    public IReadOnlyList<string> AllowedRoles => ["Sales", "Finance", "Accounting", "Admin"];

    public IReadOnlyList<VinaCopilotParameter> Parameters =>
    [
        new("domainCode", "string", "Phân hệ BI FIS cần lọc (TCKT, BHMKT, DICHVU, PTDL_CSKH)"),
        new("query", "string", "Yêu cầu tổng hợp BI FIS và ThiOnline")
    ];

    public IReadOnlyList<string> VietnameseKeywords =>
    [
        "bi fis", "thi online", "thionline", "chứng chỉ tvbh",
        "chỉ tiêu fis", "tổng hợp bi", "kpi thi online", "bhmkt", "tckt"
    ];

    public async Task<CopilotToolResult> ExecuteAsync(
        IReadOnlyDictionary<string, object?> arguments,
        CopilotActorContext actor,
        CancellationToken ct = default)
    {
        using var scope = DmsCopilotToolHelper.CreateTenantScope(scopeFactory, actor);
        var biFis = scope.ServiceProvider.GetRequiredService<IBiFisService>();
        var thiOnline = scope.ServiceProvider.GetRequiredService<IThiOnlineService>();

        var domainArg = DmsCopilotToolHelper.GetArgString(arguments, "domainCode");
        var fisOverview = await biFis.GetOverviewAsync();
        var thiOverview = await thiOnline.GetOverviewAsync();

        var domainList = fisOverview.Domains.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(domainArg))
        {
            var normalized = BiFisService.NormalizeDomain(domainArg);
            domainList = domainList.Where(d => d.DomainCode.Equals(normalized, StringComparison.OrdinalIgnoreCase));
        }

        var rows = domainList.Select(d => (IReadOnlyList<string>)
        [
            $"BI.FIS · {d.DomainCode}",
            d.DomainTitle,
            $"{d.SyncedCount}/{d.TotalIndicators} đồng bộ",
            $"{d.AvgFulfillmentPercent:N1}%",
            d.WarningCount > 0 ? $"{d.WarningCount} cảnh báo" : "Đạt chuẩn"
        ]).ToList();

        rows.Add(
        [
            "API.ThiOnline",
            "Sát hạch & Cấp chứng chỉ TVBH/CSKH",
            $"{thiOverview.CompletedAttempts} bài thi ({thiOverview.ActiveCandidates} thí sinh)",
            $"{thiOverview.PassRatePercent:N1}% đạt",
            $"{thiOverview.TotalSubjects} môn · {thiOverview.TotalQuestions} câu hỏi"
        ]);

        return new CopilotToolResult(
            Summary: $"Tổng hợp BI FIS & ThiOnline: BI FIS có {fisOverview.TotalIndicators} chỉ tiêu ({fisOverview.SyncedCount} đồng bộ, đạt TB {fisOverview.AvgFulfillmentPercent:N1}%), doanh thu sỉ {fisOverview.TotalWholesaleRevenue:N0} đ trên {fisOverview.ActiveDealers} đại lý. ThiOnline ghi nhận {thiOverview.ActiveCandidates} thí sinh, {thiOverview.PassedAttempts}/{thiOverview.CompletedAttempts} lượt đạt ({thiOverview.PassRatePercent:N1}%), đã cấp {fisOverview.IssuedCertificates} chứng chỉ.",
            Table: new CopilotTableData(
                Title: "Tổng hợp API.BI.FIS & API.ThiOnline",
                Columns: ["Phân hệ", "Mô tả", "Quy mô / Tiến độ", "Tỷ lệ đạt", "Ghi chú"],
                Rows: rows),
            ExportLinks:
            [
                new("Excel BI FIS", "xlsx", "/api/v1/bi-fis/export.xlsx"),
                new("PDF BI FIS", "pdf", "/api/v1/bi-fis/export.pdf"),
                new("PDF ThiOnline", "pdf", "/api/v1/thi-online/export.pdf")
            ],
            EntityCode: "BI-FIS-THIONLINE",
            RawData: new { fisOverview, thiOverview });
    }
}
