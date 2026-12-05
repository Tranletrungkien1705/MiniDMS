using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm Auto_MapVIN — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs (ATMVType, DemandType).
/// </summary>
public static class AutoMapVinConst
{
    public static class AtmvType
    {
        public const string Normal = "NORMAL";
        public const string Manual = "MANUAL";
        public const string SONG = "SONG";
        public const string NewDealer = "NEWDEALER";
        public const string NewSpec = "NEWSPEC";
        public const string Special = "SPECIAL";
        public const string SupplyDistributionSum = "SUPPLYDBSUM";
        public const string SupplyRemain1Sum = "SUPPLYRM1SUM";
        public const string SupplyRemain2Sum = "SUPPLYRM2SUM";
        public const string SONGFirst = "SONGFIRST";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Normal] = "Map thường (NORMAL)",
            [Manual] = "Map thủ công (MANUAL)",
            [SONG] = "Đơn hàng ngoại giao (SONG)",
            [SONGFirst] = "ĐHNG ưu tiên (SONGFIRST)",
            [NewDealer] = "Đại lý mới (NEWDEALER)",
            [NewSpec] = "Spec mới (NEWSPEC)",
            [Special] = "Map đặc biệt (SPECIAL)",
            [SupplyDistributionSum] = "Tính Quota chính (SUPPLYDBSUM)",
            [SupplyRemain1Sum] = "Tính Quota dư 1 (SUPPLYRM1SUM)",
            [SupplyRemain2Sum] = "Tính Quota dư 2 (SUPPLYRM2SUM)"
        };

        public static string Get(string? type)
            => type != null && Labels.TryGetValue(type, out var label) ? label : (type ?? "");
    }
}

/// <summary>
/// Thực thể Auto_MapVIN — Đợt chạy ghép VIN tự động & tính Quota phân bổ.
/// Port 1:1 từ 2023.3.DMS.Sales: Auto_MapVIN.cs, AutoMapVINController.cs, DMS40.0.20.MapVIN.cs.
/// </summary>
public class AutoMapVin : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Chỉ số thứ tự truy vấn (MyIdxSeq).</summary>
    public long MyIdxSeq { get; set; }

    /// <summary>Số đợt ghép VIN tự động — khóa duy nhất trong Org (ATMVNo).</summary>
    [Required, MaxLength(60)]
    public string ATMVNo { get; set; } = "";

    /// <summary>Thời điểm tạo đợt ghép VIN (CreateDTime).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo đợt ghép VIN (CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Loại đợt ghép VIN: NORMAL, SONG, SONGFIRST, NEWDEALER, NEWSPEC, SPECIAL, SUPPLYDBSUM... (ATMVType).</summary>
    [Required, MaxLength(30)]
    public string ATMVType { get; set; } = AutoMapVinConst.AtmvType.Normal;

    /// <summary>Thời điểm xử lý hoàn tất đợt ghép VIN (ProcessDTime).</summary>
    public DateTime? ProcessDTime { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<AutoMapVinCarCar> DetailsCar { get; set; } = [];
    public List<AutoMapVinCarVin> DetailsVin { get; set; } = [];
    public List<AutoMapVinCarCarHist> HistoryCar { get; set; } = [];
}

/// <summary>
/// Thực thể Auto_MapVIN_Car_Car — Danh sách xe Cầu (CarID) trong đợt ghép VIN tự động.
/// Port 1:1 từ Auto_MapVIN_Car_Car.cs (32 cột nghiệp vụ).
/// </summary>
public class AutoMapVinCarCar : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int AutoMapVinId { get; set; }

    [JsonIgnore]
    public AutoMapVin? AutoMapVin { get; set; }

    public long MyIdxSeq { get; set; }

    [Required, MaxLength(60)]
    public string ATMVNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    [MaxLength(60)]
    public string? SOCode { get; set; }

    [Required, MaxLength(60)]
    public string SpecCode { get; set; } = "";

    [Required, MaxLength(60)]
    public string ModelCode { get; set; } = "";

    [MaxLength(40)]
    public string? ColorCode { get; set; }

    [MaxLength(40)]
    public string? ColorExtCode { get; set; }

    public DateTime? CreatedDate { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public DateTime? DepositDutyEndDate { get; set; }
    public DateTime? COCOnly_CompletedDate { get; set; }

    [MaxLength(30)]
    public string? DemandType { get; set; }

    [MaxLength(50)]
    public string? VIN { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public DateTime? ApprovedDateInit { get; set; }

    [MaxLength(30)]
    public string? ProvinceCode { get; set; }

    [MaxLength(30)]
    public string? AreaRootCode { get; set; }

    [MaxLength(30)]
    public string? AreaRootCodeInit { get; set; }

    [MaxLength(30)]
    public string? MapByAreaRootCode { get; set; }

    [MaxLength(50)]
    public string? StorageCode { get; set; }

    public int? MapRoundSpecIdx { get; set; }

    [MaxLength(30)]
    public string? DCPType { get; set; }

    [MaxLength(60)]
    public string? CMVCCIDT_CfgAtmVipCode { get; set; }

    [MaxLength(60)]
    public string? CMVCCIDT_ModelCode { get; set; }

    [MaxLength(30)]
    public string? CMVCCIDT_DCPType { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? CMVCCIDT_ValPmtDepositPercentFrom { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal? CMVCCIDT_ValPmtDepositPercentTo { get; set; }

    [MaxLength(5)]
    public string? CMVCCIDT_FlagIsExistGuarantee { get; set; }

    [MaxLength(5)]
    public string? CMVCCIDT_FlagActive { get; set; }
}

/// <summary>
/// Thực thể Auto_MapVIN_Car_VIN — Danh sách xe Cung (VIN) trong đợt ghép VIN tự động.
/// Port 1:1 từ Auto_MapVIN_Car_VIN.cs (14 cột nghiệp vụ).
/// </summary>
public class AutoMapVinCarVin : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int AutoMapVinId { get; set; }

    [JsonIgnore]
    public AutoMapVin? AutoMapVin { get; set; }

    public long MyIdxSeq { get; set; }

    [Required, MaxLength(60)]
    public string ATMVNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    [MaxLength(60)]
    public string? SpecCode { get; set; }

    [MaxLength(60)]
    public string? ModelCode { get; set; }

    [MaxLength(40)]
    public string? ColorCode { get; set; }

    [MaxLength(40)]
    public string? ColorExtCode { get; set; }

    [MaxLength(20)]
    public string? ProductionMonth { get; set; }

    public DateTime? StoreDate { get; set; }

    [MaxLength(50)]
    public string? StorageCodeCurrent { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public DateTime? ApprovedDate { get; set; }

    [MaxLength(30)]
    public string? AreaRootCode { get; set; }
}

/// <summary>
/// Thực thể Auto_MapVIN_Car_CarHist — Lịch sử ghép VIN từng vòng của đợt ghép VIN tự động.
/// Port 1:1 từ Auto_MapVIN_Car_CarHist.cs (29 cột nghiệp vụ).
/// </summary>
public class AutoMapVinCarCarHist : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int AutoMapVinId { get; set; }

    [JsonIgnore]
    public AutoMapVin? AutoMapVin { get; set; }

    public long MyIdxSeq { get; set; }
    public long AutoID { get; set; }
    public int RoundID { get; set; }

    [MaxLength(40)]
    public string? ATMVHistType { get; set; }

    [Required, MaxLength(60)]
    public string ATMVNo { get; set; } = "";

    [Required, MaxLength(50)]
    public string CarID { get; set; } = "";

    [MaxLength(50)]
    public string? DealerCode { get; set; }

    [MaxLength(60)]
    public string? SOCode { get; set; }

    [MaxLength(60)]
    public string? SpecCode { get; set; }

    [MaxLength(60)]
    public string? ModelCode { get; set; }

    [MaxLength(40)]
    public string? ColorCode { get; set; }

    [MaxLength(40)]
    public string? ColorExtCode { get; set; }

    public DateTime? CreatedDate { get; set; }
    public DateTime? ApprovedDate { get; set; }
    public DateTime? DepositDutyEndDate { get; set; }
    public DateTime? COCOnly_CompletedDate { get; set; }

    [MaxLength(30)]
    public string? DemandType { get; set; }

    [MaxLength(50)]
    public string? VIN { get; set; }

    [MaxLength(60)]
    public string? RefCode00 { get; set; }

    [MaxLength(60)]
    public string? RefCode01 { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public DateTime? ApprovedDateInit { get; set; }

    [MaxLength(30)]
    public string? ProvinceCode { get; set; }

    [MaxLength(30)]
    public string? AreaRootCode { get; set; }

    [MaxLength(30)]
    public string? AreaRootCodeInit { get; set; }

    [MaxLength(30)]
    public string? MapByAreaRootCode { get; set; }

    [MaxLength(50)]
    public string? StorageCode { get; set; }

    public int? MapRoundSpecIdx { get; set; }
}
