using System.Globalization;
using MiniDMS.Data;
using OfficeOpenXml;

namespace MiniDMS.Services;

/// <summary>Tiện ích dùng chung cho Wave 15 (LIKE escape, chuẩn hóa tháng, transaction, EPPlus export).</summary>
internal static class Wave15Util
{
    static Wave15Util() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    public static string LikePat(string raw)
        => $"%{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public static string PrefixPat(string raw)
        => $"{raw.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";

    public static string NormalizeMonth(string? raw, string errEmpty, string errInvalid)
    {
        var s = (raw ?? "").Trim();
        if (string.IsNullOrWhiteSpace(s))
            throw new CarDomainException(errEmpty, "Tháng thanh toán (PmtMonth) không được rỗng.");
        if (s.Length == 7 && DateTime.TryParseExact(s + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var ym))
            return ym.ToString("yyyy-MM-01");
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return new DateTime(dt.Year, dt.Month, 1).ToString("yyyy-MM-01");
        throw new CarDomainException(errInvalid, $"Tháng thanh toán '{s}' không hợp lệ.");
    }

    public static DateTime ParseDateReq(string? raw, string errEmpty, string errInvalid, string label)
    {
        var s = (raw ?? "").Trim();
        if (string.IsNullOrWhiteSpace(s))
            throw new CarDomainException(errEmpty, $"{label} không được rỗng.");
        if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
            return dt.Date;
        throw new CarDomainException(errInvalid, $"{label} '{s}' không đúng định dạng ngày.");
    }

    public static async Task<T> ExecTxAsync<T>(AppDbContext db, Func<Task<T>> body)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var res = await body();
            await tx.CommitAsync();
            return res;
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public static async Task ExecTxAsync(AppDbContext db, Func<Task> body)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            await body();
            await tx.CommitAsync();
        }
        catch
        {
            await tx.RollbackAsync();
            db.ChangeTracker.Clear();
            throw;
        }
    }

    public static byte[] ExportExcel<T>(string sheetName, string[] headers, IEnumerable<T> rows, Func<T, object?[]> mapRow)
    {
        using var pkg = new ExcelPackage();
        var ws = pkg.Workbook.Worksheets.Add(sheetName);
        for (var i = 0; i < headers.Length; i++)
        {
            ws.Cells[1, i + 1].Value = headers[i];
            ws.Cells[1, i + 1].Style.Font.Bold = true;
        }
        var r = 2;
        foreach (var item in rows)
        {
            var vals = mapRow(item);
            for (var c = 0; c < vals.Length; c++)
                ws.Cells[r, c + 1].Value = vals[c];
            r++;
        }
        if (headers.Length > 0) ws.Cells[1, 1, Math.Max(1, r - 1), headers.Length].AutoFitColumns();
        return pkg.GetAsByteArray();
    }
}
