using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể DLS_LogCarSv — Nhật ký gọi dịch vụ đồng bộ xe giao dịch bán lẻ.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:5870-5881 (TblDLS_LogCarSv)
/// - DLS_LogCarSv.cs:72-83 (9 cột)
/// - DLSLogCarSvController.cs &amp; DealerRetail.cs:33160-33280
/// </summary>
public class DLSLogCarSv : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tự tăng nguồn (TblDLS_LogCarSv.AutoID :5872).</summary>
    public long AutoID { get; set; }

    /// <summary>Mã đại lý (TblDLS_LogCarSv.DealerCode :5873).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Số giao dịch bán lẻ (TblDLS_LogCarSv.DealNo :5874).</summary>
    [Required, MaxLength(60)]
    public string DealNo { get; set; } = "";

    /// <summary>Mã xe (TblDLS_LogCarSv.CarId :5875).</summary>
    [Required, MaxLength(60)]
    public string CarId { get; set; } = "";

    /// <summary>Số khung VIN (TblDLS_LogCarSv.VIN :5876).</summary>
    [Required, MaxLength(40)]
    public string VIN { get; set; } = "";

    /// <summary>Mã hàm/chức năng gọi dịch vụ (TblDLS_LogCarSv.FuncCode :5877).</summary>
    [MaxLength(100)]
    public string? FuncCode { get; set; }

    /// <summary>Mã lỗi trả về nếu có (TblDLS_LogCarSv.ErrCode :5878).</summary>
    [MaxLength(150)]
    public string? ErrCode { get; set; }

    /// <summary>Thời điểm ghi nhận log (TblDLS_LogCarSv.CreatedDateTime :5879).</summary>
    public DateTime CreatedDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo log (TblDLS_LogCarSv.CreatedBy :5880).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }
}
