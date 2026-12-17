using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Bộ lọc tìm kiếm Config_MapVINCarCarInput — port 1:1 ConfigMapVINCarCarInputController.Search.</summary>
public class ConfigMapVinCarCarInputSearchFilter
{
    public string? ModelCode { get; set; }
    public string? FlagActive { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class ConfigMapVinCarCarInputCreateReq
{
    public string? CfgATMVIpCode { get; set; }
    public string ModelCode { get; set; } = "";
    public DateTime? EffDateStart { get; set; }
    public List<ConfigMapVinCarCarInputDtlInput> Details { get; set; } = [];
}

public class ConfigMapVinCarCarInputDtlInput
{
    public string DCPType { get; set; } = "";
    public string? DCPTypeName { get; set; }
    public decimal ValPmtDepositPercentFrom { get; set; }
    public decimal ValPmtDepositPercentTo { get; set; }
    public string FlagIsExistGuarantee { get; set; } = CarVinConst.Flag.Inactive;
}

public class ConfigMapVinCarCarInputUpdateItem
{
    public string CfgATMVIpCode { get; set; } = "";
    public string ModelCode { get; set; } = "";
    public string FlagActive { get; set; } = CarVinConst.Flag.Inactive;
}

public interface IConfigMapVinCarCarInputService
{
    Task<PagedResult<ConfigMapVinCarCarInput>> SearchAsync(ConfigMapVinCarCarInputSearchFilter filter);
    Task<ConfigMapVinCarCarInput?> GetByIdAsync(int id);
    Task<ConfigMapVinCarCarInput?> GetByKeyAsync(string cfgAtmvIpCode, string modelCode);
    Task<string> GetSeqAsync();
    Task<ConfigMapVinCarCarInput> CreateAsync(ConfigMapVinCarCarInputCreateReq req, string user);
    Task<List<ConfigMapVinCarCarInput>> UpdateAsync(List<ConfigMapVinCarCarInputUpdateItem> items, string user);
    Task<byte[]> ExportExcelAsync(ConfigMapVinCarCarInputSearchFilter filter);
}

public class ConfigMapVinCarCarInputService(AppDbContext db) : IConfigMapVinCarCarInputService
{
    static ConfigMapVinCarCarInputService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public async Task<PagedResult<ConfigMapVinCarCarInput>> SearchAsync(ConfigMapVinCarCarInputSearchFilter f)
    {
        var q = db.ConfigMapVinCarCarInputs.AsNoTracking().Include(x => x.Details).AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.ModelCode))
        {
            var k = f.ModelCode.Trim();
            q = q.Where(x => x.ModelCode == k);
        }
        if (!string.IsNullOrWhiteSpace(f.FlagActive))
        {
            var k = f.FlagActive.Trim();
            q = q.Where(x => x.FlagActive == k);
        }

        var total = await q.CountAsync();
        var size = f.PageSize <= 0 ? 50 : Math.Min(f.PageSize, 200);
        var idx = Math.Max(0, f.PageIndex);
        var items = await q.OrderByDescending(x => x.CreateDTime).ThenByDescending(x => x.Id)
            .Skip(idx * size).Take(size).AsNoTracking().ToListAsync();
        return new PagedResult<ConfigMapVinCarCarInput>(items, total, idx, size);
    }

    public Task<ConfigMapVinCarCarInput?> GetByIdAsync(int id)
        => db.ConfigMapVinCarCarInputs.AsNoTracking().Include(x => x.Details).FirstOrDefaultAsync(x => x.Id == id);

    public Task<ConfigMapVinCarCarInput?> GetByKeyAsync(string cfgAtmvIpCode, string modelCode)
    {
        var c = (cfgAtmvIpCode ?? "").Trim();
        var m = (modelCode ?? "").Trim();
        return db.ConfigMapVinCarCarInputs.AsNoTracking().Include(x => x.Details)
            .FirstOrDefaultAsync(x => x.CfgATMVIpCode == c && x.ModelCode == m);
    }

    public async Task<string> GetSeqAsync()
    {
        var prefix = $"{DateTime.Now:yyMM}CFG";
        var existing = await db.ConfigMapVinCarCarInputs.AsNoTracking()
            .Where(x => x.CfgATMVIpCode.StartsWith(prefix))
            .Select(x => x.CfgATMVIpCode).ToListAsync();
        var next = 1;
        foreach (var c in existing)
            if (int.TryParse(c[prefix.Length..], out var n) && n >= next) next = n + 1;
        return $"{prefix}{next:D5}";
    }

    public async Task<ConfigMapVinCarCarInput> CreateAsync(ConfigMapVinCarCarInputCreateReq req, string user)
    {
        var code = string.IsNullOrWhiteSpace(req.CfgATMVIpCode) ? await GetSeqAsync() : req.CfgATMVIpCode.Trim();
        if (string.IsNullOrWhiteSpace(code))
            throw new CarDomainException("ErridNDMSSales.ConfigMapVINCarCarInput_Create_CfgATMVIpCodeIsNullOrEmpty", "Mã cấu hình (CfgATMVIpCode) không được trống.");

        var modelCode = (req.ModelCode ?? "").Trim();
        if (string.IsNullOrWhiteSpace(modelCode))
            throw new CarDomainException("ErridNDMSSales.ConfigMapVINCarCarInput_Create_ModelCodeIsNullOrEmpty", "Mã dòng xe (ModelCode) không được trống.");

        if (!req.EffDateStart.HasValue)
            throw new CarDomainException("ErridNDMSSales.ConfigMapVINCarCarInput_Create_EffDateStartIsNullOrEmpty", "Ngày hiệu lực bắt đầu (EffDateStart) không được trống.");

        var effStart = req.EffDateStart.Value.Date;
        if (effStart < DateTime.Today)
            throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Add_InvalidEffDateStartAfterSysDate", "Ngày hiệu lực bắt đầu (EffDateStart) không được nhỏ hơn ngày hiện tại.");

        if (await db.ConfigMapVinCarCarInputs.AnyAsync(x => x.CfgATMVIpCode == code && x.ModelCode == modelCode))
            throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_CheckDB_CfgATMVIpCodeExist", $"Cấu hình '{code} / {modelCode}' đã tồn tại.");

        if (req.Details == null || req.Details.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Add_Input_MapVINCarCarInputDtlInvalid", "Danh sách chi tiết loại hình thanh toán không được trống.");

        var now = DateTime.UtcNow;

        // Nếu modelCode đã có cấu hình đang active -> đóng cấu hình cũ (EffDateEnd = effStart - 1 ngày, FlagActive = '0')
        var activePrev = await db.ConfigMapVinCarCarInputs.Include(x => x.Details)
            .Where(x => x.ModelCode == modelCode && x.FlagActive == CarVinConst.Flag.Active)
            .ToListAsync();
        if (activePrev.Count > 1)
            throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Add_MoreThanOneCfgATMVIpCodeActive", $"Model '{modelCode}' đang có nhiều hơn 1 cấu hình hiệu lực.");
        foreach (var prev in activePrev)
        {
            if (prev.EffDateStart.Date > effStart)
                throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Add_InvalidEffDateStart", $"EffDateStart '{effStart:yyyy-MM-dd}' nhỏ hơn EffDateStart đang hiệu lực '{prev.EffDateStart:yyyy-MM-dd}'.");
            prev.FlagActive = CarVinConst.Flag.Inactive;
            prev.EffDateEnd = effStart.AddDays(-1);
            prev.LogLUDateTime = now;
            prev.LogLUBy = user;
            foreach (var pd in prev.Details)
            {
                pd.FlagActive = CarVinConst.Flag.Inactive;
                pd.LogLUDateTime = now;
                pd.LogLUBy = user;
            }
        }

        var master = new ConfigMapVinCarCarInput
        {
            CfgATMVIpCode = code,
            ModelCode = modelCode,
            EffDateStart = effStart,
            CreateDTime = now,
            CreateBy = user,
            FlagActive = CarVinConst.Flag.Active,
            LogLUDateTime = now,
            LogLUBy = user
        };

        var seenDcp = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var d in req.Details)
        {
            var dcp = (d.DCPType ?? "").Trim();
            if (string.IsNullOrWhiteSpace(dcp) || !seenDcp.Add(dcp))
                throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Add_InvalidValue", $"Loại hình thanh toán '{dcp}' trống hoặc trùng.");
            if (d.ValPmtDepositPercentFrom < 0 || d.ValPmtDepositPercentTo > 100 || d.ValPmtDepositPercentFrom > d.ValPmtDepositPercentTo)
                throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Add_InvalidValue", $"Tỷ lệ đặt cọc cho '{dcp}' không hợp lệ (0 <= From <= To <= 100).");
            if (d.FlagIsExistGuarantee != CarVinConst.Flag.Active && d.FlagIsExistGuarantee != CarVinConst.Flag.Inactive)
                throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Add_InvalidValue", $"FlagIsExistGuarantee cho '{dcp}' phải là '0' hoặc '1'.");

            master.Details.Add(new ConfigMapVinCarCarInputDtl
            {
                CfgATMVIpCode = code,
                ModelCode = modelCode,
                DCPType = dcp,
                DCPTypeName = string.IsNullOrWhiteSpace(d.DCPTypeName) ? dcp : d.DCPTypeName.Trim(),
                ValPmtDepositPercentFrom = d.ValPmtDepositPercentFrom,
                ValPmtDepositPercentTo = d.ValPmtDepositPercentTo,
                FlagIsExistGuarantee = d.FlagIsExistGuarantee,
                FlagActive = CarVinConst.Flag.Active,
                LogLUDateTime = now,
                LogLUBy = user
            });
        }

        db.ConfigMapVinCarCarInputs.Add(master);
        await db.SaveChangesAsync();
        return master;
    }

    public async Task<List<ConfigMapVinCarCarInput>> UpdateAsync(List<ConfigMapVinCarCarInputUpdateItem> items, string user)
    {
        if (items == null || items.Count == 0)
            throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Update_InvalidInput", "Danh sách cấu hình cần cập nhật không được trống.");

        var now = DateTime.UtcNow;
        var res = new List<ConfigMapVinCarCarInput>();
        foreach (var item in items)
        {
            var code = (item.CfgATMVIpCode ?? "").Trim();
            var modelCode = (item.ModelCode ?? "").Trim();
            var flag = (item.FlagActive ?? "").Trim();

            if (string.IsNullOrWhiteSpace(code))
                throw new CarDomainException("ErridNDMSSales.ConfigMapVINCarCarInput_Update_CfgATMVIpCodeIsNullOrEmpty", "CfgATMVIpCode không được trống.");
            if (string.IsNullOrWhiteSpace(modelCode))
                throw new CarDomainException("ErridNDMSSales.ConfigMapVINCarCarInput_Update_ModelCodeIsNullOrEmpty", "ModelCode không được trống.");
            if (string.IsNullOrWhiteSpace(flag))
                throw new CarDomainException("ErridNDMSSales.ConfigMapVINCarCarInput_Update_FlagActiveIsNullOrEmpty", "FlagActive không được trống.");
            if (flag != CarVinConst.Flag.Inactive)
                throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_Update_InvalidValue", "Chỉ hỗ trợ cập nhật ngừng hiệu lực (FlagActive='0').");

            var m = await db.ConfigMapVinCarCarInputs.Include(x => x.Details)
                .FirstOrDefaultAsync(x => x.CfgATMVIpCode == code && x.ModelCode == modelCode)
                ?? throw new CarDomainException("ErridNDMSSales.Config_MapVINCarCarInput_CheckDB_CfgATMVIpCodeNotFound", $"Không tìm thấy cấu hình '{code} / {modelCode}'.", 404);

            m.FlagActive = CarVinConst.Flag.Inactive;
            m.EffDateEnd = DateTime.Today;
            m.LogLUDateTime = now;
            m.LogLUBy = user;
            foreach (var d in m.Details)
            {
                d.FlagActive = CarVinConst.Flag.Inactive;
                d.LogLUDateTime = now;
                d.LogLUBy = user;
            }
            res.Add(m);
        }
        await db.SaveChangesAsync();
        return res;
    }

    public async Task<byte[]> ExportExcelAsync(ConfigMapVinCarCarInputSearchFilter filter)
    {
        filter.PageIndex = 0;
        filter.PageSize = 5000;
        var res = await SearchAsync(filter);
        using var pkg = new ExcelPackage();
        var ws1 = pkg.Workbook.Worksheets.Add("Config_MapVINCarCarInput");
        string[] h1 = ["CfgATMVIpCode", "ModelCode", "EffDateStart", "EffDateEnd", "FlagActive", "CreateDTime", "CreateBy"];
        for (int c = 0; c < h1.Length; c++) ws1.Cells[1, c + 1].Value = h1[c];
        var ws2 = pkg.Workbook.Worksheets.Add("Config_MapVINCarCarInputDtl");
        string[] h2 = ["CfgATMVIpCode", "ModelCode", "DCPType", "ValPmtDepositPercentFrom", "ValPmtDepositPercentTo", "FlagIsExistGuarantee", "FlagActive"];
        for (int c = 0; c < h2.Length; c++) ws2.Cells[1, c + 1].Value = h2[c];
        int r1 = 2, r2 = 2;
        foreach (var m in res.Items)
        {
            ws1.Cells[r1, 1].Value = m.CfgATMVIpCode;
            ws1.Cells[r1, 2].Value = m.ModelCode;
            ws1.Cells[r1, 3].Value = m.EffDateStart.ToString("yyyy-MM-dd");
            ws1.Cells[r1, 4].Value = m.EffDateEnd?.ToString("yyyy-MM-dd");
            ws1.Cells[r1, 5].Value = m.FlagActive;
            ws1.Cells[r1, 6].Value = m.CreateDTime.ToString("yyyy-MM-dd HH:mm");
            ws1.Cells[r1, 7].Value = m.CreateBy;
            r1++;
            foreach (var d in m.Details)
            {
                ws2.Cells[r2, 1].Value = d.CfgATMVIpCode;
                ws2.Cells[r2, 2].Value = d.ModelCode;
                ws2.Cells[r2, 3].Value = d.DCPType;
                ws2.Cells[r2, 4].Value = d.ValPmtDepositPercentFrom;
                ws2.Cells[r2, 5].Value = d.ValPmtDepositPercentTo;
                ws2.Cells[r2, 6].Value = d.FlagIsExistGuarantee;
                ws2.Cells[r2, 7].Value = d.FlagActive;
                r2++;
            }
        }
        return pkg.GetAsByteArray();
    }
}
