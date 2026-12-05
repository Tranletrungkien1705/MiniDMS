using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể ESignFile — Hồ sơ tệp PDF ký số tạm/đã lưu (ESign).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Models/DMSSales/ESignFile.cs
/// - ESignController.cs
/// </summary>
public class ESignFile : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Tên tệp PDF ký số (FileName).</summary>
    [Required, MaxLength(260)]
    public string FileName { get; set; } = "";

    /// <summary>Loại tệp mở rộng, ví dụ .pdf (FileType).</summary>
    [Required, MaxLength(20)]
    public string FileType { get; set; } = ".pdf";

    /// <summary>Đường dẫn / URL tệp ký số (FilePath).</summary>
    [Required, MaxLength(500)]
    public string FilePath { get; set; } = "";

    /// <summary>Ngày giờ tệp ký số yyyy-MM-dd HH:mm:ss (FileDate).</summary>
    [Required, MaxLength(30)]
    public string FileDate { get; set; } = "";

    /// <summary>Mã nghiệp vụ ký số (BusinessCode).</summary>
    [MaxLength(60)]
    public string? BusinessCode { get; set; }

    /// <summary>Mã chứng từ liên quan (RecordKey).</summary>
    [MaxLength(80)]
    public string? RecordKey { get; set; }

    /// <summary>Bước ký số: TCMS / NPP / DLR (SignStep).</summary>
    [MaxLength(30)]
    public string? SignStep { get; set; }

    /// <summary>Dung lượng tệp tính bằng byte (FileSizeBytes).</summary>
    public long FileSizeBytes { get; set; }

    /// <summary>Người tải lên (UploadBy).</summary>
    [MaxLength(100)]
    public string? UploadBy { get; set; }

    /// <summary>Thời điểm tải lên (UploadDTime).</summary>
    public DateTime UploadDTime { get; set; } = DateTime.UtcNow;
}
