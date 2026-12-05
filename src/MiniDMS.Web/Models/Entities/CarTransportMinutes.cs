using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Car_TransportMinutes — port 1:1 từ 2023.3.DMS.Sales:
/// Const.Main.cs:18346 (DLTransportMinutesStatus), :18352 (HTCTransportMinutesStatus), :18360 (TransportMinutesStatus).
/// </summary>
public static class CarTransportMinutesConst
{
    public static class DlStatus
    {
        public const string Pending = "P";
        public const string Approve = "A";
    }

    public static class HtcStatus
    {
        public const string Pending = "P";
        public const string Approve1 = "A1";
        public const string Approve2 = "A2";
        public const string Cancel = "C";
    }

    public static class Status
    {
        public const string Pending = "P";
        public const string Approve = "A";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approve] = "Đã duyệt (A)",
            [Cancel] = "Đã hủy (C)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể Car_TransportMinutes — Biên bản bàn giao xe (BBBG) giữ/chờ ngân hàng.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:16714-16735 (TblCar_TransportMinutes) + Car_TransportMinutes.cs.
/// </summary>
public class CarTransportMinutes : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số BBBG — khóa nghiệp vụ duy nhất trong Org (TblCar_TransportMinutes.TransportMinutesNo :16716).</summary>
    [Required, MaxLength(60)]
    public string TransportMinutesNo { get; set; } = "";

    /// <summary>Mã đại lý (TblCar_TransportMinutes.DealerCode :16717).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Người đại lý duyệt (TblCar_TransportMinutes.DLApprBy :16718).</summary>
    [MaxLength(100)]
    public string? DLApprBy { get; set; }

    /// <summary>Thời điểm đại lý duyệt (TblCar_TransportMinutes.DLApprDateTime :16719).</summary>
    public DateTime? DLApprDateTime { get; set; }

    /// <summary>Người đại lý tạo (TblCar_TransportMinutes.DLCreatedBy :16720).</summary>
    [MaxLength(100)]
    public string? DLCreatedBy { get; set; }

    /// <summary>Thời điểm đại lý tạo (TblCar_TransportMinutes.DLCreatedDateTime :16721).</summary>
    public DateTime DLCreatedDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Trạng thái ký đại lý: P / A (TblCar_TransportMinutes.DLTransportMinutesStatus :16722).</summary>
    [MaxLength(10)]
    public string DLTransportMinutesStatus { get; set; } = CarTransportMinutesConst.DlStatus.Pending;

    /// <summary>Đường dẫn file BBBG đã ký (TblCar_TransportMinutes.FilePath :16723).</summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>Tên file BBBG (Car_TransportMinutes.FileName :31).</summary>
    [MaxLength(250)]
    public string? FileName { get; set; }

    /// <summary>Link file BBBG (Car_TransportMinutes.FileUrl :32).</summary>
    [MaxLength(500)]
    public string? FileUrl { get; set; }

    /// <summary>Người HTC duyệt C1 (TblCar_TransportMinutes.HTCAppr1By :16724).</summary>
    [MaxLength(100)]
    public string? HTCAppr1By { get; set; }

    /// <summary>Thời điểm HTC duyệt C1 (TblCar_TransportMinutes.HTCAppr1DateTime :16725).</summary>
    public DateTime? HTCAppr1DateTime { get; set; }

    /// <summary>Người HTC ký C2 (TblCar_TransportMinutes.HTCAppr2By :16726).</summary>
    [MaxLength(100)]
    public string? HTCAppr2By { get; set; }

    /// <summary>Thời điểm HTC ký C2 (TblCar_TransportMinutes.HTCAppr2DateTime :16727).</summary>
    public DateTime? HTCAppr2DateTime { get; set; }

    /// <summary>Người HTC hủy BBBG (TblCar_TransportMinutes.HTCCancelBy :16728).</summary>
    [MaxLength(100)]
    public string? HTCCancelBy { get; set; }

    /// <summary>Thời điểm HTC hủy BBBG (TblCar_TransportMinutes.HTCCancelDateTime :16729).</summary>
    public DateTime? HTCCancelDateTime { get; set; }

    /// <summary>Trạng thái ký HTC: P / A1 / A2 / C (TblCar_TransportMinutes.HTCTransportMinutesStatus :16730).</summary>
    [MaxLength(10)]
    public string HTCTransportMinutesStatus { get; set; } = CarTransportMinutesConst.HtcStatus.Pending;

    /// <summary>Ngày BBBG (TblCar_TransportMinutes.TransportMinutesDate :16731).</summary>
    public DateTime? TransportMinutesDate { get; set; }

    /// <summary>Trạng thái tổng BBBG: P / A / C (TblCar_TransportMinutes.TransportMinutesStatus :16732).</summary>
    [MaxLength(10)]
    public string TransportMinutesStatus { get; set; } = CarTransportMinutesConst.Status.Pending;

    /// <summary>Người cập nhật gần nhất (TblCar_TransportMinutes.LogLUBy :16733).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblCar_TransportMinutes.LogLUDateTime :16734).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    public List<CarTransportMinutesDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Car_TransportMinutesDetail — Chi tiết xe trong BBBG.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:16737-16754 (TblCar_TransportMinutesDetail).
/// </summary>
public class CarTransportMinutesDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int CarTransportMinutesId { get; set; }
    [JsonIgnore]
    public CarTransportMinutes? Header { get; set; }

    /// <summary>Số BBBG (TblCar_TransportMinutesDetail.TransportMinutesNo :16739).</summary>
    [Required, MaxLength(60)]
    public string TransportMinutesNo { get; set; } = "";

    /// <summary>Mã xe (TblCar_TransportMinutesDetail.CarId :16740).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số khung VIN (TblCar_TransportMinutesDetail.VIN :16741).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Mô tả xe thực tế (TblCar_TransportMinutesDetail.ActualSpec :16742).</summary>
    [MaxLength(200)]
    public string? ActualSpec { get; set; }

    /// <summary>Mã màu (TblCar_TransportMinutesDetail.ColorCode :16743).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Tên màu (TblCar_TransportMinutesDetail.VIN_COLOR_VN_COMBINED :16744).</summary>
    [MaxLength(120)]
    public string? VIN_Color_Vn_Combined { get; set; }

    /// <summary>Số máy (TblCar_TransportMinutesDetail.EngineNo :16745).</summary>
    [MaxLength(60)]
    public string? EngineNo { get; set; }

    /// <summary>Ngày nhận xe (TblCar_TransportMinutesDetail.DeliveryEndDate :16746).</summary>
    public DateTime? DeliveryEndDate { get; set; }

    /// <summary>Số lệnh xuất xe (TblCar_TransportMinutesDetail.DeliveryOrderNo :16747).</summary>
    [MaxLength(60)]
    public string? DeliveryOrderNo { get; set; }

    /// <summary>Số đơn hàng (TblCar_TransportMinutesDetail.SOCode :16748).</summary>
    [MaxLength(60)]
    public string? SOCode { get; set; }

    /// <summary>Số hợp đồng đại lý (TblCar_TransportMinutesDetail.DlrCtrNo :16749).</summary>
    [MaxLength(80)]
    public string? DlrCtrNo { get; set; }

    /// <summary>Số bảo lãnh ngân hàng (TblCar_TransportMinutesDetail.GuaranteeNo :16750).</summary>
    [MaxLength(60)]
    public string? GuaranteeNo { get; set; }

    /// <summary>Ngân hàng bảo lãnh (TblCar_TransportMinutesDetail.BankCode :16751).</summary>
    [MaxLength(50)]
    public string? BankCode { get; set; }

    /// <summary>Ngân hàng giám sát (TblCar_TransportMinutesDetail.BankCodeMonitor :16752).</summary>
    [MaxLength(50)]
    public string? BankCodeMonitor { get; set; }

    /// <summary>Trạng thái chi tiết BBBG: P / A / C (TblCar_TransportMinutesDetail.TransportMinutesDtlStatus :16753).</summary>
    [MaxLength(10)]
    public string TransportMinutesDtlStatus { get; set; } = CarTransportMinutesConst.Status.Pending;
}
