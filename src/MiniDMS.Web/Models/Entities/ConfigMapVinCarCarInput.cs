using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Config_MapVINCarCarInput — Cấu hình điều kiện đầu vào CẦU ghép VIN tự động theo ModelCode.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:15871-15882 (TblConfig_MapVINCarCarInput) + Config_MapVINCarCarInput.cs.
/// </summary>
public class ConfigMapVinCarCarInput : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã cấu hình ATM VIN Input (TblConfig_MapVINCarCarInput.CfgATMVIpCode :15873).</summary>
    [Required, MaxLength(60)]
    public string CfgATMVIpCode { get; set; } = "";

    /// <summary>Mã dòng xe ModelCode (TblConfig_MapVINCarCarInput.ModelCode :15874).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Ngày hiệu lực bắt đầu (TblConfig_MapVINCarCarInput.EffDateStart :15875).</summary>
    public DateTime EffDateStart { get; set; }

    /// <summary>Ngày hiệu lực kết thúc (TblConfig_MapVINCarCarInput.EffDateEnd :15876).</summary>
    public DateTime? EffDateEnd { get; set; }

    /// <summary>Thời điểm tạo (TblConfig_MapVINCarCarInput.CreateDTime :15877).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (TblConfig_MapVINCarCarInput.CreateBy :15878).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Trạng thái hiệu lực: '1'=Active, '0'=Inactive (TblConfig_MapVINCarCarInput.FlagActive :15879).</summary>
    [MaxLength(5)]
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Thời điểm cập nhật gần nhất (TblConfig_MapVINCarCarInput.LogLUDateTime :15880).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (TblConfig_MapVINCarCarInput.LogLUBy :15881).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<ConfigMapVinCarCarInputDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Config_MapVINCarCarInputDtl — Chi tiết cấu hình theo loại hình thanh toán (DCPType).
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:15883-15894 (TblConfig_MapVINCarCarInputDtl).
/// </summary>
public class ConfigMapVinCarCarInputDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int ConfigMapVinCarCarInputId { get; set; }
    [JsonIgnore]
    public ConfigMapVinCarCarInput? Header { get; set; }

    /// <summary>Mã cấu hình ATM VIN Input (TblConfig_MapVINCarCarInputDtl.CfgATMVIpCode :15885).</summary>
    [Required, MaxLength(60)]
    public string CfgATMVIpCode { get; set; } = "";

    /// <summary>Mã dòng xe ModelCode (TblConfig_MapVINCarCarInputDtl.ModelCode :15886).</summary>
    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    /// <summary>Loại hình thanh toán DlrCtr_PaymentType (TblConfig_MapVINCarCarInputDtl.DCPType :15887).</summary>
    [Required, MaxLength(30)]
    public string DCPType { get; set; } = "";

    /// <summary>Tên loại hình thanh toán (DlrCtr_PaymentType.DCPTypeName :12).</summary>
    [MaxLength(120)]
    public string? DCPTypeName { get; set; }

    /// <summary>% đặt cọc từ (TblConfig_MapVINCarCarInputDtl.ValPmtDepositPercentFrom :15888).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal ValPmtDepositPercentFrom { get; set; }

    /// <summary>% đặt cọc đến (TblConfig_MapVINCarCarInputDtl.ValPmtDepositPercentTo :15889).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal ValPmtDepositPercentTo { get; set; }

    /// <summary>Cờ bắt buộc có bảo lãnh '1'/'0' (TblConfig_MapVINCarCarInputDtl.FlagIsExistGuarantee :15890).</summary>
    [MaxLength(5)]
    public string FlagIsExistGuarantee { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Trạng thái hiệu lực '1'/'0' (TblConfig_MapVINCarCarInputDtl.FlagActive :15891).</summary>
    [MaxLength(5)]
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Thời điểm cập nhật gần nhất (TblConfig_MapVINCarCarInputDtl.LogLUDateTime :15892).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (TblConfig_MapVINCarCarInputDtl.LogLUBy :15893).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
