using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Dlr_CA — Quản lý chứng thư số (CA) của Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_CA.cs + DlrCAController.cs.
/// </summary>
public class DlrCA : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã chứng thư số CA — khóa nghiệp vụ duy nhất trong Org (Dlr_CA.AutoId).</summary>
    [Required, MaxLength(80)]
    public string AutoId { get; set; } = "";

    /// <summary>Mã đại lý sở hữu chứng thư (Dlr_CA.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên chữ ký / Đơn vị phát hành CA (Dlr_CA.CAIssuer).</summary>
    [Required, MaxLength(250)]
    public string CAIssuer { get; set; } = "";

    /// <summary>Chủ thể / Nhà cung cấp chứng thư số (Dlr_CA.CASubject).</summary>
    [Required, MaxLength(250)]
    public string CASubject { get; set; } = "";

    /// <summary>Trạng thái hiệu lực: 1=Hoạt động, 0=Ngưng hoạt động (Dlr_CA.FlagActive).</summary>
    [Required, MaxLength(2)]
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Thời điểm cập nhật gần nhất (Dlr_CA.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (Dlr_CA.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
