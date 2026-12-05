using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Dlr_StorageLocal — Quản lý kho nội bộ của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_StorageLocal.cs + DlrStorageLocalController.cs.
/// </summary>
public class DlrStorageLocal : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã kho nội bộ (Dlr_StorageLocal.StorageCode — cặp khóa duy nhất cùng DealerCode).</summary>
    [Required, MaxLength(50)]
    public string StorageCode { get; set; } = "";

    /// <summary>Tên kho nội bộ (Dlr_StorageLocal.StorageName).</summary>
    [Required, MaxLength(200)]
    public string StorageName { get; set; } = "";

    /// <summary>Mã đại lý (Dlr_StorageLocal.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (Dlr_StorageLocal.DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Trạng thái hoạt động: 1=Active, 0=Inactive (Dlr_StorageLocal.FlagActive).</summary>
    [Required, MaxLength(2)]
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Thời điểm cập nhật UTC gần nhất (Dlr_StorageLocal.LogLUDTimeUTC).</summary>
    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (Dlr_StorageLocal.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
