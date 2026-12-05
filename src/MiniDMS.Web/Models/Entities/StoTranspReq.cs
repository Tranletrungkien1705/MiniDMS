using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho cụm Sto_TranspReq — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:18324 (TranspReqType), Const.Main.cs:60 (Stage).
/// </summary>
public static class StoTranspReqConst
{
    public static class Status
    {
        public const string Pending = "P";     // Chờ duyệt
        public const string Approved = "A";    // Đã duyệt
        public const string Finished = "F";    // Hoàn tất
        public const string Rejected = "R";    // Từ chối / Hủy duyệt
        public const string Cancel = "C";      // Đã hủy

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Finished] = "Hoàn tất (F)",
            [Rejected] = "Từ chối / Hủy (R)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => status != null && Labels.TryGetValue(status, out var label) ? label : (status ?? "");
    }

    public static class TranspReqType
    {
        public const string CarTransport = "CARTRANSPORT";          // Yêu cầu vận tải xuất xe
        public const string StorageRearrange = "STORAGEREARRANGE";  // Điều chuyển nội bộ
        public const string CarRetrieve = "CARRETRIEVE";            // Thu hồi xe
        public const string StorageRearrCB = "STORAGEREARRCB";      // Điều chuyển đóng thùng

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [CarTransport] = "CARTRANSPORT — Vận tải xuất xe",
            [StorageRearrange] = "STORAGEREARRANGE — Điều chuyển nội bộ",
            [CarRetrieve] = "CARRETRIEVE — Thu hồi xe",
            [StorageRearrCB] = "STORAGEREARRCB — Điều chuyển đóng thùng"
        };
    }
}

/// <summary>
/// Thực thể Sto_TranspReq — Quản lý Yêu cầu Vận tải (YCVT) xe phía HQ.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:17540-17553 (TblStoTranspReq)
/// - Sto_TranspReq.cs:9-24 (13 cột model + LogLUDateTime, LogLUBy, Remark)
/// - StoTranspReqController.cs &amp; Storage.cs
/// Tổng: 16 cột nghiệp vụ + Id, OrgId (multi-tenant).
/// </summary>
public class StoTranspReq : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số Yêu cầu Vận tải — khóa nghiệp vụ duy nhất trong Org (Sto_TranspReq.cs:11 — TranspReqNo).</summary>
    [Required, MaxLength(50)]
    public string TranspReqNo { get; set; } = "";

    /// <summary>Mã đại lý đích nhận xe (Sto_TranspReq.cs:12 — DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mã đơn vị vận tải (Sto_TranspReq.cs:13 — TransporterCode).</summary>
    [Required, MaxLength(50)]
    public string TransporterCode { get; set; } = "";

    /// <summary>Trạng thái YCVT: P=Chờ duyệt, A=Đã duyệt, F=Hoàn tất, R=Hủy/Từ chối (Sto_TranspReq.cs:14 — TranspReqStatus).</summary>
    [Required, MaxLength(10)]
    public string TranspReqStatus { get; set; } = StoTranspReqConst.Status.Pending;

    /// <summary>Ngày duyệt / xác nhận / từ chối YCVT (Sto_TranspReq.cs:15 — ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt / xác nhận / từ chối YCVT (Sto_TranspReq.cs:16 — ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ngày tạo YCVT (Sto_TranspReq.cs:17 — CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Người tạo YCVT (Sto_TranspReq.cs:18 — CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Số hợp đồng vận tải trên YCVT (Sto_TranspReq.cs:19 — TransportContractNo).</summary>
    [MaxLength(80)]
    public string? TransportContractNo { get; set; }

    /// <summary>Số hợp đồng vận tải cache từ Mst_Transporter (Sto_TranspReq.cs:20 — MTSTransportContractNo).</summary>
    [MaxLength(80)]
    public string? MTSTransportContractNo { get; set; }

    /// <summary>Tên đơn vị vận tải cache từ Mst_Transporter (Sto_TranspReq.cs:21 — TransporterName).</summary>
    [MaxLength(200)]
    public string? TransporterName { get; set; }

    /// <summary>Loại YCVT: CARTRANSPORT / STORAGEREARRANGE / CARRETRIEVE / STORAGEREARRCB (Sto_TranspReq.cs:22).</summary>
    [Required, MaxLength(30)]
    public string TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.CarTransport;

    /// <summary>Mã đơn vị/đại lý chuyển đi (Sto_TranspReq.cs:23 — FDealerCode, mặc định HTCVN khi load BBGN).</summary>
    [MaxLength(50)]
    public string? FDealerCode { get; set; }

    /// <summary>Ghi chú YCVT.</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblStoTranspReq.LogLUDateTime :17551).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblStoTranspReq.LogLUBy :17552).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<StoTranspReqDtl> Details { get; set; } = [];
}

/// <summary>
/// Chi tiết Yêu cầu Vận tải (Sto_TranspReqDtl).
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:17555-17565 (TblStoTranspReqDtl)
/// - Sto_TranspReqDtl.cs:9-29 (18 cột model + LogLUDateTime, LogLUBy)
/// Tổng: 20 cột nghiệp vụ + Id, OrgId, StoTranspReqId.
/// </summary>
public class StoTranspReqDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int StoTranspReqId { get; set; }

    [JsonIgnore]
    public StoTranspReq? TranspReq { get; set; }

    /// <summary>Số Yêu cầu Vận tải tham chiếu master (Sto_TranspReqDtl.cs:11 — TranspReqNo).</summary>
    [Required, MaxLength(50)]
    public string TranspReqNo { get; set; } = "";

    /// <summary>Loại YCVT: CARTRANSPORT / ... (Sto_TranspReqDtl.cs:12 — TranspReqType).</summary>
    [Required, MaxLength(30)]
    public string TranspReqType { get; set; } = StoTranspReqConst.TranspReqType.CarTransport;

    /// <summary>Số lệnh tham chiếu — với CARTRANSPORT là DeliveryOrderNo của Car_DeliveryOrder (Sto_TranspReqDtl.cs:13 — RefOrdNo).</summary>
    [Required, MaxLength(50)]
    public string RefOrdNo { get; set; } = "";

    /// <summary>Số khung VIN (Sto_TranspReqDtl.cs:14 — VIN).</summary>
    [Required, MaxLength(50)]
    public string VIN { get; set; } = "";

    /// <summary>Mã xe CarId (Sto_TranspReqDtl.cs:15 — CarId).</summary>
    [MaxLength(50)]
    public string? CarId { get; set; }

    /// <summary>Mô tả đặc tả xe (Sto_TranspReqDtl.cs:16 — SpecDescription).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Mô tả đặc tả thực tế (Sto_TranspReqDtl.cs:17 — AC_SpecDescription).</summary>
    [MaxLength(250)]
    public string? AC_SpecDescription { get; set; }

    /// <summary>Số Serial thùng/xe (Sto_TranspReqDtl.cs:18 — SerialNo).</summary>
    [MaxLength(80)]
    public string? SerialNo { get; set; }

    /// <summary>Số máy động cơ (Sto_TranspReqDtl.cs:19 — CVEngineNo).</summary>
    [MaxLength(60)]
    public string? CVEngineNo { get; set; }

    /// <summary>Mã màu xe (Sto_TranspReqDtl.cs:20 — CVColorCode).</summary>
    [MaxLength(40)]
    public string? CVColorCode { get; set; }

    /// <summary>Mã đại lý của Car_Car (Sto_TranspReqDtl.cs:21 — CCDealerCode).</summary>
    [MaxLength(50)]
    public string? CCDealerCode { get; set; }

    /// <summary>Mã kho xuất từ Car_DeliveryOrderDetail.StorageCode (Sto_TranspReqDtl.cs:22 — CDODStorageCode).</summary>
    [MaxLength(50)]
    public string? CDODStorageCode { get; set; }

    /// <summary>Trạng thái chi tiết YCVT: P / A / F / R / C (Sto_TranspReqDtl.cs:23 — TranspReqDtlStatus).</summary>
    [Required, MaxLength(10)]
    public string TranspReqDtlStatus { get; set; } = StoTranspReqConst.Status.Pending;

    /// <summary>Mã đặc tả xe từ Car_VIN.SpecCode (Sto_TranspReqDtl.cs:24 — CVSpecCode).</summary>
    [MaxLength(60)]
    public string? CVSpecCode { get; set; }

    /// <summary>Mã dòng xe từ Car_VIN.ModelCode (Sto_TranspReqDtl.cs:25 — CVModelCode).</summary>
    [MaxLength(60)]
    public string? CVModelCode { get; set; }

    /// <summary>Mã kho nhận (Sto_TranspReqDtl.cs:26 — TStorageCode).</summary>
    [MaxLength(50)]
    public string? TStorageCode { get; set; }

    /// <summary>Mã tỉnh giao hàng (Sto_TranspReqDtl.cs:27 — FProvinceCode).</summary>
    [MaxLength(30)]
    public string? FProvinceCode { get; set; }

    /// <summary>Mã tỉnh nhận hàng (Sto_TranspReqDtl.cs:28 — TProvinceCode).</summary>
    [MaxLength(30)]
    public string? TProvinceCode { get; set; }

    // ── Cột mở rộng cho luồng Đóng thùng (Sto_TranspReqDtl_DongThung.cs) ──

    /// <summary>Số lệnh điều chuyển liên quan (StorageRearrangeNo).</summary>
    [MaxLength(60)]
    public string? StorageRearrangeNo { get; set; }

    /// <summary>Ngày bắt đầu vận tải điều chuyển (RearrangeStartDate).</summary>
    public DateTime? RearrangeStartDate { get; set; }

    /// <summary>Ngày xuất kho điều chuyển (RearrangeOutDate).</summary>
    public DateTime? RearrangeOutDate { get; set; }

    /// <summary>Ngày nhận xe điều chuyển (RearrangeEndDate).</summary>
    public DateTime? RearrangeEndDate { get; set; }

    /// <summary>Ngày vận tải dự kiến (ExpectedStartDate).</summary>
    public DateTime? ExpectedStartDate { get; set; }

    /// <summary>Ngày dự kiến nhận xe (ExpectedEndDate).</summary>
    public DateTime? ExpectedEndDate { get; set; }

    /// <summary>Loại thùng (SCDLoaiThung).</summary>
    [MaxLength(80)]
    public string? SCDLoaiThung { get; set; }

    /// <summary>Trạng thái đóng thùng (TypeCB).</summary>
    [MaxLength(30)]
    public string? TypeCB { get; set; }

    /// <summary>Tên màu ngoại thất (ColorExtNameVN).</summary>
    [MaxLength(100)]
    public string? ColorExtNameVN { get; set; }

    /// <summary>Số lệnh điều chuyển đóng thùng (StoRearCBNo).</summary>
    [MaxLength(60)]
    public string? StoRearCBNo { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblStoTranspReqDtl.LogLUDateTime :17563).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.Now;

    /// <summary>Người cập nhật gần nhất (TblStoTranspReqDtl.LogLUBy :17564).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
