using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>Ảnh lưu bền vững trong DB (không theo tenant để GET ảnh ẩn danh dùng được cho thẻ img).</summary>
public class MediaAsset
{
    [Key, MaxLength(64)] public string Id { get; set; } = "";
    [Required, MaxLength(40)] public string OwnerType { get; set; } = "";
    [Required, MaxLength(80)] public string OwnerId { get; set; } = "";
    [Required, MaxLength(80)] public string ContentType { get; set; } = "";
    [Required] public string Base64Data { get; set; } = "";
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}
