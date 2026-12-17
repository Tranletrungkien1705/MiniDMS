using Microsoft.EntityFrameworkCore;
using MiniDMS.Data;
using MiniDMS.Models.Entities;

namespace MiniDMS.Services;

public class ESignSearchFilter
{
    public string? KeyWord { get; set; }
    public string? BusinessCode { get; set; }
    public string? SignStep { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 50;
}

public class ESignUploadReq
{
    public string FileName { get; set; } = "";
    public long FileSizeBytes { get; set; }
    public string? BusinessCode { get; set; }
    public string? RecordKey { get; set; }
    public string? SignStep { get; set; }
    public string? FilePath { get; set; }
}

public interface IESignService
{
    Task<PagedResult<ESignFile>> SearchAsync(ESignSearchFilter filter);
    Task<ESignFile?> GetByIdAsync(int id);
    Task<ESignFile> UploadFileAsync(ESignUploadReq req, string user);
    Task DeleteAsync(int id);
}

/// <summary>
/// Dịch vụ upload &amp; quản lý tệp PDF ký số — port 1:1 ESignController.cs.
/// </summary>
public class ESignService(AppDbContext db) : IESignService
{
    private const long MaxPdfSizeBytes = 10L * 1024 * 1024;

    public async Task<PagedResult<ESignFile>> SearchAsync(ESignSearchFilter f)
    {
        var q = db.ESignFiles.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = Wave15Util.LikePat(f.KeyWord);
            q = q.Where(x => EF.Functions.Like(x.FileName, pat, "\\")
                || (x.RecordKey != null && EF.Functions.Like(x.RecordKey, pat, "\\")));
        }
        if (!string.IsNullOrWhiteSpace(f.BusinessCode))
        {
            var bc = f.BusinessCode.Trim();
            q = q.Where(x => x.BusinessCode == bc);
        }
        if (!string.IsNullOrWhiteSpace(f.SignStep))
        {
            var ss = f.SignStep.Trim();
            q = q.Where(x => x.SignStep == ss);
        }

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.Id)
            .Skip(f.PageIndex * f.PageSize).Take(f.PageSize).AsNoTracking().ToListAsync();
        return new PagedResult<ESignFile>(items, total, f.PageIndex, f.PageSize);
    }

    public async Task<ESignFile?> GetByIdAsync(int id)
        => await db.ESignFiles.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<ESignFile> UploadFileAsync(ESignUploadReq req, string user)
    {
        var rawName = (req.FileName ?? "").Trim();
        if (req.FileSizeBytes <= 0 || req.FileSizeBytes > MaxPdfSizeBytes)
            throw new CarDomainException("ErridNDMSSales.ESignUploadFile_InvalidFileSize", $"Dung lượng tệp ({req.FileSizeBytes} bytes) không hợp lệ (1B .. 10MB).");

        var ext = Path.GetExtension(rawName).ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(rawName) || ext != ".pdf")
            throw new CarDomainException("ErridNDMSSales.ESignUploadFile_InvalidPdfFile", $"Tệp '{rawName}' phải có định dạng .pdf.");

        var fileId = Guid.NewGuid().ToString("D");
        var storedName = $"{Path.GetFileNameWithoutExtension(rawName)}_{fileId[..8]}{ext}";
        var now = DateTime.UtcNow;
        var entity = new ESignFile
        {
            FileName = storedName,
            FileType = ext,
            FilePath = string.IsNullOrWhiteSpace(req.FilePath) ? $"/TempFiles/{fileId}{ext}" : req.FilePath.Trim(),
            FileDate = now.ToString("yyyy-MM-dd HH:mm:ss"),
            BusinessCode = req.BusinessCode?.Trim(),
            RecordKey = req.RecordKey?.Trim(),
            SignStep = req.SignStep?.Trim(),
            FileSizeBytes = req.FileSizeBytes,
            UploadBy = user,
            UploadDTime = now
        };
        db.ESignFiles.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteAsync(int id)
    {
        var e = await db.ESignFiles.FirstOrDefaultAsync(x => x.Id == id);
        if (e == null) throw new CarDomainException("ErridNDMSSales.ESign_WriteLogX", $"Không tìm thấy tệp ESign #{id}.", 404);
        db.ESignFiles.Remove(e);
        await db.SaveChangesAsync();
    }
}
