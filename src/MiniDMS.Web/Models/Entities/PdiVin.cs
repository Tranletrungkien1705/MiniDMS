using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho PDI_VIN — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs PDIStorageStatus).
/// </summary>
public static class PdiVinConst
{
    public static class StorageStatus
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Cancel = "C";
        public const string Finished = "F";
        public const string Rejected = "R";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Cancel] = "Đã hủy (C)",
            [Finished] = "Hoàn thành (F)",
            [Rejected] = "Từ chối (R)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể PDI_VIN — Quản lý VIN nhập kho PDI nhà máy / ghép Packing List.
/// Port 1:1 từ 2023.3.DMS.Sales: PDI_VIN.cs.
/// </summary>
public class PdiVin : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số khung VIN — khóa nghiệp vụ duy nhất trong Org (PDI_VIN.VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã model (PDI_VIN.ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã spec (PDI_VIN.SpecCode).</summary>
    [Required, MaxLength(50)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã màu (PDI_VIN.ColorCode).</summary>
    [Required, MaxLength(50)]
    public string ColorCode { get; set; } = "";

    /// <summary>Số ĐH MMS sản xuất (PDI_VIN.OrderNoMMS).</summary>
    [MaxLength(60)]
    public string? OrderNoMMS { get; set; }

    /// <summary>Loại ĐH MMS SX (PDI_VIN.OrdCategoryTypeMMS).</summary>
    [MaxLength(30)]
    public string? OrdCategoryTypeMMS { get; set; }

    /// <summary>Tháng ĐH MMS SX (PDI_VIN.OrdMonthMMS).</summary>
    [MaxLength(20)]
    public string? OrdMonthMMS { get; set; }

    /// <summary>Số ĐH MMS giao (PDI_VIN.OrderNoMMSDelivery).</summary>
    [MaxLength(60)]
    public string? OrderNoMMSDelivery { get; set; }

    /// <summary>Loại ĐH MMS giao (PDI_VIN.OrdCategoryTypeMMSDelivery).</summary>
    [MaxLength(30)]
    public string? OrdCategoryTypeMMSDelivery { get; set; }

    /// <summary>Tháng ĐH MMS giao (PDI_VIN.OrdMonthMMSDelivery).</summary>
    [MaxLength(20)]
    public string? OrdMonthMMSDelivery { get; set; }

    /// <summary>Tháng sản xuất thực tế (PDI_VIN.OrderMonthActual).</summary>
    [MaxLength(20)]
    public string? OrderMonthActual { get; set; }

    /// <summary>Ngày nhập kho MMS (PDI_VIN.FinishDTime).</summary>
    public DateTime? FinishDTime { get; set; }

    /// <summary>Số máy (PDI_VIN.EngineNo).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Mã chìa khóa (PDI_VIN.KeyNo).</summary>
    [MaxLength(60)]
    public string? KeyNo { get; set; }

    /// <summary>Ngày tạo (PDI_VIN.CreatedDTime).</summary>
    public DateTime CreatedDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (PDI_VIN.CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày ghép PL (PDI_VIN.PLDTime).</summary>
    public DateTime? PLDTime { get; set; }

    /// <summary>Người ghép PL (PDI_VIN.PLBy).</summary>
    [MaxLength(100)]
    public string? PLBy { get; set; }

    /// <summary>Trạng thái hoạt động 1/0 (PDI_VIN.FlagActive).</summary>
    [MaxLength(5)]
    public string FlagActive { get; set; } = CarVinConst.Flag.Active;

    /// <summary>Trạng thái kho PDI: P/A/C/F/R (PDI_VIN.PDIStorageStatus).</summary>
    [MaxLength(10)]
    public string PDIStorageStatus { get; set; } = PdiVinConst.StorageStatus.Pending;

    /// <summary>Ghi chú xe (PDI_VIN.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Serial AVN (PDI_VIN.AVNSerialNo).</summary>
    [MaxLength(80)]
    public string? AVNSerialNo { get; set; }

    /// <summary>Số bình ắc quy / pin (PDI_VIN.BatteryNo).</summary>
    [MaxLength(80)]
    public string? BatteryNo { get; set; }

    /// <summary>Mã AVN (PDI_VIN.AVNCode).</summary>
    [MaxLength(60)]
    public string? AVNCode { get; set; }

    /// <summary>Ngày gắn AVN (PDI_VIN.AVNDate).</summary>
    public DateTime? AVNDate { get; set; }

    /// <summary>Cờ thanh toán AVN (PDI_VIN.FlagPmtAVN).</summary>
    [MaxLength(5)]
    public string? FlagPmtAVN { get; set; }

    /// <summary>Năm VIN (PDI_VIN.VINYear).</summary>
    [MaxLength(10)]
    public string? VINYear { get; set; }

    /// <summary>Mã StdOpt (PDI_VIN.StdOptCode).</summary>
    [MaxLength(50)]
    public string? StdOptCode { get; set; }

    /// <summary>Mã Grade (PDI_VIN.GradeCode).</summary>
    [MaxLength(50)]
    public string? GradeCode { get; set; }

    /// <summary>Mã OCN (PDI_VIN.OCNCode).</summary>
    [MaxLength(50)]
    public string? OCNCode { get; set; }

    /// <summary>Trạng thái lắp ráp CKD/CBU (PDI_VIN.AssemblyStatus).</summary>
    [MaxLength(30)]
    public string? AssemblyStatus { get; set; }

    /// <summary>Mã xuất xứ (PDI_VIN.OriginNo).</summary>
    [MaxLength(50)]
    public string? OriginNo { get; set; }

    /// <summary>Cờ tính TTC theo ngày bán lẻ (PDI_VIN.FlagDepositPmt).</summary>
    [MaxLength(5)]
    public string? FlagDepositPmt { get; set; }

    /// <summary>Mô tả spec (PDI_VIN.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Cờ hóa đơn nhà máy (PDI_VIN.FlagInvoiceFactory).</summary>
    [MaxLength(5)]
    public string? FlagInvoiceFactory { get; set; }

    /// <summary>Spec gốc (PDI_VIN.RootSpec).</summary>
    [MaxLength(50)]
    public string? RootSpec { get; set; }

    /// <summary>Cờ xe cứu thương (PDI_VIN.FlagAmbulance).</summary>
    [MaxLength(5)]
    public string? FlagAmbulance { get; set; }

    /// <summary>Số chỗ ngồi (PDI_VIN.NumberOfSeats).</summary>
    public int? NumberOfSeats { get; set; }

    /// <summary>Ngày quota (PDI_VIN.QuotaDate).</summary>
    public DateTime? QuotaDate { get; set; }

    /// <summary>Loại màu ngoại thất (PDI_VIN.ColorExtType).</summary>
    [MaxLength(30)]
    public string? ColorExtType { get; set; }

    /// <summary>Mã màu ngoại thất (PDI_VIN.ColorExtCode).</summary>
    [MaxLength(30)]
    public string? ColorExtCode { get; set; }

    /// <summary>Tên màu ngoại thất (PDI_VIN.ColorExtName).</summary>
    [MaxLength(150)]
    public string? ColorExtName { get; set; }

    /// <summary>Tên màu ngoại thất TV (PDI_VIN.ColorExtNameVN).</summary>
    [MaxLength(150)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Mã màu nội thất (PDI_VIN.ColorIntCode).</summary>
    [MaxLength(30)]
    public string? ColorIntCode { get; set; }

    /// <summary>Tên màu nội thất (PDI_VIN.ColorIntName).</summary>
    [MaxLength(150)]
    public string? ColorIntName { get; set; }

    /// <summary>Tên màu nội thất TV (PDI_VIN.ColorIntNameVN).</summary>
    [MaxLength(150)]
    public string? ColorIntNameVN { get; set; }

    /// <summary>Phí màu (PDI_VIN.ColorFee).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal? ColorFee { get; set; }

    /// <summary>Mã sản xuất model (PDI_VIN.ModelProductionCode).</summary>
    [MaxLength(50)]
    public string? ModelProductionCode { get; set; }

    /// <summary>Tên model (PDI_VIN.ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Phân khúc xe (PDI_VIN.SegmentType).</summary>
    [MaxLength(50)]
    public string? SegmentType { get; set; }

    /// <summary>Cờ kế hoạch kinh doanh (PDI_VIN.FlagBusinessPlan).</summary>
    [MaxLength(5)]
    public string? FlagBusinessPlan { get; set; }

    /// <summary>Số RefNo PI (PDI_VIN.RefNo).</summary>
    [MaxLength(60)]
    public string? RefNo { get; set; }

    /// <summary>Lệnh sản xuất (PDI_VIN.WorkOrderNo).</summary>
    [MaxLength(60)]
    public string? WorkOrderNo { get; set; }

    /// <summary>Tổng (PDI_VIN.Total).</summary>
    public int? Total { get; set; }

    /// <summary>Tên màu (PDI_VIN.ColorName).</summary>
    [MaxLength(150)]
    public string? ColorName { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (PDI_VIN.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (PDI_VIN.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
