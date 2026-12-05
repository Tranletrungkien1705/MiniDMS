using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể CT_ContractOversea — Hợp đồng ngoại nhập khẩu xe/linh kiện.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:13402-13409 (TblCT_ContractOversea), CTContractOverseaController.cs, Contract.cs.
/// </summary>
public class CtContractOversea : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số hợp đồng ngoại — khóa duy nhất trong Org (ContractNo).</summary>
    [Required, MaxLength(60)]
    public string ContractNo { get; set; } = "";

    /// <summary>Ngày tạo hợp đồng (CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo hợp đồng (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<CtContractOverseaDetail> Details { get; set; } = [];
}

/// <summary>
/// Chi tiết hợp đồng ngoại ánh xạ dòng Proforma Invoice / LC tạm (Ord_PerformanceInvoiceDetail).
/// </summary>
public class CtContractOverseaDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int CtContractOverseaId { get; set; }

    [JsonIgnore]
    public CtContractOversea? ContractOversea { get; set; }

    /// <summary>Số hợp đồng ngoại (ContractNo).</summary>
    [Required, MaxLength(60)]
    public string ContractNo { get; set; } = "";

    /// <summary>Số tham chiếu PI (RefNo).</summary>
    [Required, MaxLength(60)]
    public string RefNo { get; set; } = "";

    /// <summary>Mã LC tạm trên PI (LCTemp).</summary>
    [Required, MaxLength(60)]
    public string LCTemp { get; set; } = "";

    /// <summary>Mã dòng xe (ModelCode).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mã đặc tả xe (SpecCode).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mã màu (ColorCode).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Số lượng xe trên dòng PI (Quantity).</summary>
    public int Quantity { get; set; }

    /// <summary>Mã cảng nhập (PortCode).</summary>
    [MaxLength(40)]
    public string? PortCode { get; set; }

    /// <summary>Mã nhà máy xuất (PlantCode).</summary>
    [MaxLength(40)]
    public string? PlantCode { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
