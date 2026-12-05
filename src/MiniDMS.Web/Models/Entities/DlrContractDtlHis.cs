using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Dlr_ContractDtlHis — Lịch sử điều chỉnh/hủy chi tiết hợp đồng bán lẻ đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Dlr_ContractDtlHis.cs &amp; Dlr_ContractHis.cs
/// - DlrContractDtlHisController.cs &amp; DealerRetail.cs:12580-12790
/// </summary>
public class DlrContractDtlHis : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã đại lý (Dlr_ContractHis.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Số hợp đồng bán lẻ (Dlr_ContractDtlHis.DlrContractNo).</summary>
    [Required, MaxLength(60)]
    public string DlrContractNo { get; set; } = "";

    /// <summary>Số hợp đồng bán lẻ User (Dlr_ContractHis.DlrContractNoUser).</summary>
    [MaxLength(80)]
    public string? DlrContractNoUser { get; set; }

    /// <summary>Tên khách hàng (Dlr_ContractHis.FullName).</summary>
    [MaxLength(200)]
    public string? FullName { get; set; }

    /// <summary>Thời điểm phiên bản lịch sử (VersionDTimeCurr).</summary>
    [Required, MaxLength(30)]
    public string VersionDTimeCurr { get; set; } = "";

    /// <summary>Người thực hiện điều chỉnh/hủy (UpdateBy).</summary>
    [Required, MaxLength(100)]
    public string UpdateBy { get; set; } = "";

    /// <summary>Tên người thực hiện (UserName).</summary>
    [MaxLength(150)]
    public string? UserName { get; set; }

    /// <summary>Mã model (ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tên model (ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Mã spec (SpecCode).</summary>
    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    /// <summary>Đặc tả xe (SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu (ColorCode).</summary>
    [Required, MaxLength(30)]
    public string ColorCode { get; set; } = "";

    /// <summary>Tên màu tiếng Việt (ColorPairVn).</summary>
    [MaxLength(150)]
    public string? ColorPairVn { get; set; }

    /// <summary>Tên màu tiếng Anh (ColorPairEn).</summary>
    [MaxLength(150)]
    public string? ColorPairEn { get; set; }

    /// <summary>Số lượng (Qty).</summary>
    public decimal Qty { get; set; }

    /// <summary>Loại cập nhật / lý do hủy (ContractUpdateType).</summary>
    [MaxLength(100)]
    public string? ContractUpdateType { get; set; }

    /// <summary>Ngày giao xe dự kiến (DlvExpectedDate).</summary>
    [MaxLength(30)]
    public string? DlvExpectedDate { get; set; }

    /// <summary>Thời điểm ghi nhận bản ghi (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
}
