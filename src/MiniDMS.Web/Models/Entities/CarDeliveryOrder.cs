using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho cụm Car_DeliveryOrder — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.BE.cs:753 (ConfirmStatus), CarDeliveryOrderController.cs, Master.Car.1.cs.
/// </summary>
public static class CarDeliveryOrderConst
{
    public static class Status
    {
        public const string Pending = "P";       // Chờ duyệt
        public const string Approved = "A";      // Đã duyệt (detail ConfirmStatus)
        public const string Approved1 = "A1";    // Đã duyệt cấp 1
        public const string Approved2 = "A2";    // Đã duyệt cấp 2
        public const string Finished = "F";      // Hoàn tất (đã nhận xe)
        public const string Rejected = "R";      // Từ chối
        public const string Cancel = "C";        // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved1] = "Đã duyệt cấp 1 (A1)",
            [Approved2] = "Đã duyệt cấp 2 (A2)",
            [Approved] = "Đã duyệt (A)",
            [Finished] = "Hoàn tất (F)",
            [Rejected] = "Từ chối (R)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }
}

/// <summary>
/// Thực thể Car_DeliveryOrder — Quản lý Lệnh xuất xe (LXX).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:12422-12439 (TblCar_DeliveryOrder)
/// - Car_DeliveryOrder.cs:9-31 (19 cột nghiệp vụ)
/// - CarDeliveryOrderController.cs &amp; Master.Car.1.cs
/// Tổng: 19 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class CarDeliveryOrder : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>STT dòng theo kết quả truy vấn nguồn (Car_DeliveryOrder.cs:11 — MyIdxSeq).</summary>
    public long? MyIdxSeq { get; set; }

    /// <summary>Số lệnh xuất xe — khóa nghiệp vụ duy nhất trong Org (Car_DeliveryOrder.cs:12 — DeliveryOrderNo).</summary>
    [Required, MaxLength(50)]
    public string DeliveryOrderNo { get; set; } = "";

    /// <summary>Mã đại lý nhận xe (Car_DeliveryOrder.cs:13 — DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Địa chỉ giao xe (Car_DeliveryOrder.cs:14 — DeliveryAddress).</summary>
    [MaxLength(500)]
    public string? DeliveryAddress { get; set; }

    /// <summary>Tên công ty vận tải (Car_DeliveryOrder.cs:15 — TransportCompanyName).</summary>
    [MaxLength(200)]
    public string? TransportCompanyName { get; set; }

    /// <summary>Số điện thoại công ty vận tải (Car_DeliveryOrder.cs:16 — TransportCompanyPhoneNo).</summary>
    [MaxLength(50)]
    public string? TransportCompanyPhoneNo { get; set; }

    /// <summary>Số Fax công ty vận tải (Car_DeliveryOrder.cs:17 — TransportCompanyFaxNo).</summary>
    [MaxLength(50)]
    public string? TransportCompanyFaxNo { get; set; }

    /// <summary>Trạng thái lệnh xuất xe: P=Chờ duyệt, A1=Duyệt C1, A2=Duyệt C2, F=Hoàn tất, R=Từ chối, C=Hủy (Car_DeliveryOrder.cs:18).</summary>
    [Required, MaxLength(10)]
    public string DeliveryOrderStatus { get; set; } = CarDeliveryOrderConst.Status.Pending;

    /// <summary>Ngày tạo lệnh xuất xe (Car_DeliveryOrder.cs:19 — CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Người tạo lệnh xuất xe (Car_DeliveryOrder.cs:20 — CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Ngày duyệt cấp 1 (Car_DeliveryOrder.cs:21 — ApprovedDate1).</summary>
    public DateTime? ApprovedDate1 { get; set; }

    /// <summary>Người duyệt cấp 1 (Car_DeliveryOrder.cs:22 — ApprovedBy1).</summary>
    [MaxLength(100)]
    public string? ApprovedBy1 { get; set; }

    /// <summary>Ngày duyệt cấp 2 (Car_DeliveryOrder.cs:23 — ApprovedDate2).</summary>
    public DateTime? ApprovedDate2 { get; set; }

    /// <summary>Người duyệt cấp 2 (Car_DeliveryOrder.cs:24 — ApprovedBy2).</summary>
    [MaxLength(100)]
    public string? ApprovedBy2 { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (Car_DeliveryOrder.cs:25 — LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (Car_DeliveryOrder.cs:26 — LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    /// <summary>Tên đại lý cache từ Mst_Dealer phục vụ hiển thị/in (Car_DeliveryOrder.cs:27 — md_DealerName).</summary>
    [MaxLength(200)]
    public string? md_DealerName { get; set; }

    /// <summary>Điện thoại đại lý cache từ Mst_Dealer (Car_DeliveryOrder.cs:28 — md_DealerPhoneNo).</summary>
    [MaxLength(50)]
    public string? md_DealerPhoneNo { get; set; }

    /// <summary>Số Fax đại lý cache từ Mst_Dealer (Car_DeliveryOrder.cs:29 — md_DealerFaxNo).</summary>
    [MaxLength(50)]
    public string? md_DealerFaxNo { get; set; }

    public List<CarDeliveryOrderDetail> Details { get; set; } = [];
}

/// <summary>
/// Chi tiết Lệnh xuất xe (Car_DeliveryOrderDetail).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:12440-12460 (TblCar_DeliveryOrderDetail)
/// - Car_DeliveryOrderDetail.cs:9-52 (37 cột nghiệp vụ)
/// Tổng: 37 cột nghiệp vụ + Id, OrgId, CarDeliveryOrderId.
/// </summary>
public class CarDeliveryOrderDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int CarDeliveryOrderId { get; set; }

    [JsonIgnore]
    public CarDeliveryOrder? DeliveryOrder { get; set; }

    /// <summary>STT dòng chi tiết (Car_DeliveryOrderDetail.cs:11 — MyIdxSeq).</summary>
    public long? MyIdxSeq { get; set; }

    /// <summary>Số lệnh xuất xe tham chiếu master (Car_DeliveryOrderDetail.cs:12 — DeliveryOrderNo).</summary>
    [Required, MaxLength(50)]
    public string DeliveryOrderNo { get; set; } = "";

    /// <summary>Mã xe CarId (Car_DeliveryOrderDetail.cs:13 — CarId).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Mã kho xuất tại thời điểm tạo LXX (Car_DeliveryOrderDetail.cs:14 — StorageCode).</summary>
    [MaxLength(50)]
    public string? StorageCode { get; set; }

    /// <summary>Mã kho hiện tại của VIN từ Car_VIN.StorageCodeCurrent (Car_DeliveryOrderDetail.cs:15).</summary>
    [MaxLength(50)]
    public string? CVStorageCodeCurrent { get; set; }

    /// <summary>Số khung VIN giao xe (Car_DeliveryOrderDetail.cs:16 — DeliveryVIN).</summary>
    [MaxLength(50)]
    public string? DeliveryVIN { get; set; }

    /// <summary>Ngày bắt đầu vận tải (Car_DeliveryOrderDetail.cs:17 — DeliveryStartDate).</summary>
    public DateTime? DeliveryStartDate { get; set; }

    /// <summary>Ngày xuất kho (Car_DeliveryOrderDetail.cs:18 — DeliveryOutDate).</summary>
    public DateTime? DeliveryOutDate { get; set; }

    /// <summary>Ngày nhận xe dự kiến (Car_DeliveryOrderDetail.cs:19 — DeliveryExpectedDate).</summary>
    public DateTime? DeliveryExpectedDate { get; set; }

    /// <summary>Ngày dự kiến lập biên bản giao nhận (Car_DeliveryOrderDetail.cs:20 — TransportMinutesExpectedDate).</summary>
    public DateTime? TransportMinutesExpectedDate { get; set; }

    /// <summary>Ngày nhận xe thực tế (Car_DeliveryOrderDetail.cs:21 — DeliveryEndDate).</summary>
    public DateTime? DeliveryEndDate { get; set; }

    /// <summary>Ghi chú khi tạo lệnh xuất xe (Car_DeliveryOrderDetail.cs:22 — DeliveryRemark).</summary>
    [MaxLength(500)]
    public string? DeliveryRemark { get; set; }

    /// <summary>Ghi chú khi xác nhận nhận xe (Car_DeliveryOrderDetail.cs:23 — ConfirmRemark).</summary>
    [MaxLength(500)]
    public string? ConfirmRemark { get; set; }

    /// <summary>Trạng thái xác nhận chi tiết: P=Chờ, A=Đã duyệt LXX, F=Đã nhận xe, R=Từ chối, C=Hủy (Car_DeliveryOrderDetail.cs:24).</summary>
    [Required, MaxLength(10)]
    public string ConfirmStatus { get; set; } = CarDeliveryOrderConst.Status.Pending;

    /// <summary>Ngày xác nhận nhận xe (Car_DeliveryOrderDetail.cs:25 — ConfirmDate).</summary>
    public DateTime? ConfirmDate { get; set; }

    /// <summary>Người xác nhận nhận xe (Car_DeliveryOrderDetail.cs:26 — ConfirmBy).</summary>
    [MaxLength(100)]
    public string? ConfirmBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (Car_DeliveryOrderDetail.cs:27 — LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (Car_DeliveryOrderDetail.cs:28 — LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    /// <summary>Mã dòng xe ModelCode (Car_DeliveryOrderDetail.cs:30 — ModelCode).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mã màu kế hoạch (Car_DeliveryOrderDetail.cs:31 — ColorCode).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Mã đặc tả xe kế hoạch (Car_DeliveryOrderDetail.cs:32 — SpecCode).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mô tả đặc tả xe (Car_DeliveryOrderDetail.cs:33 — SpecDescription).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã đặc tả thực tế của VIN (Car_DeliveryOrderDetail.cs:34 — ActualSpec).</summary>
    [MaxLength(60)]
    public string? ActualSpec { get; set; }

    /// <summary>Mô tả đặc tả thực tế (Car_DeliveryOrderDetail.cs:35 — AC_SpecDescription).</summary>
    [MaxLength(250)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>Số bảo lãnh ngân hàng liên kết xe (Car_DeliveryOrderDetail.cs:36 — PMGBankGuaranteeNo).</summary>
    [MaxLength(80)]
    public string? PMGBankGuaranteeNo { get; set; }

    /// <summary>Mã màu thực tế trên VIN (Car_DeliveryOrderDetail.cs:37 — VINColorCode).</summary>
    [MaxLength(40)]
    public string? VINColorCode { get; set; }

    /// <summary>Tên màu thực tế tiếng Việt kết hợp ngoại/nội thất (Car_DeliveryOrderDetail.cs:38 — VIN_Color_VN_Combined).</summary>
    [MaxLength(150)]
    public string? VIN_Color_VN_Combined { get; set; }

    /// <summary>Số máy động cơ trên VIN (Car_DeliveryOrderDetail.cs:39 — CVEngineNo).</summary>
    [MaxLength(60)]
    public string? CVEngineNo { get; set; }

    /// <summary>Tỷ lệ % đã thanh toán trên giá xe thực tế (Car_DeliveryOrderDetail.cs:40 — PaymentPercent).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PaymentPercent { get; set; }

    /// <summary>Tỷ lệ % đã bảo lãnh trên giá xe thực tế (Car_DeliveryOrderDetail.cs:41 — GuaranteePercent).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal GuaranteePercent { get; set; }

    /// <summary>Số đơn hàng bán Ord_SalesOrder.SOCode (Car_DeliveryOrderDetail.cs:42 — OSOSOCode).</summary>
    [MaxLength(60)]
    public string? OSOSOCode { get; set; }

    /// <summary>Vị trí xe trong kho bãi (Car_DeliveryOrderDetail.cs:43 — CVLocation).</summary>
    [MaxLength(80)]
    public string? CVLocation { get; set; }

    /// <summary>Ngày đến hạn trả xe cho đại lý (Car_DeliveryOrderDetail.cs:44 — OSODCarDueDate).</summary>
    public DateTime? OSODCarDueDate { get; set; }

    /// <summary>Mã OCN xe (Car_DeliveryOrderDetail.cs:45 — OCNCode).</summary>
    [MaxLength(60)]
    public string? OCNCode { get; set; }

    /// <summary>Giá thực tế xe (Car_DeliveryOrderDetail.cs:48 — UnitPriceActual).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceActual { get; set; }

    /// <summary>Mã ngân hàng bảo lãnh (Car_DeliveryOrderDetail.cs:49 — BankCode).</summary>
    [MaxLength(50)]
    public string? BankCode { get; set; }

    /// <summary>Ngày duyệt cấp 2 của LXX cha (Car_DeliveryOrderDetail.cs:50 — cdo_ApprovedDate2).</summary>
    public DateTime? cdo_ApprovedDate2 { get; set; }
}
