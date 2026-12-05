using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Car_InvoiceList — Bảng kê hóa đơn bán xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:16415-16422 (TblCar_InvoiceList) + Car_InvoiceList.cs.
/// </summary>
public class CarInvoiceList : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số tham chiếu bảng kê hóa đơn — khóa nghiệp vụ duy nhất trong Org (TblCar_InvoiceList.InvoiceListCode :16417).</summary>
    [Required, MaxLength(60)]
    public string InvoiceListCode { get; set; } = "";

    /// <summary>Ngày tạo bảng kê (TblCar_InvoiceList.CreatedDate :16418).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo bảng kê (TblCar_InvoiceList.CreatedBy :16419).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất (TblCar_InvoiceList.LogLUDateTime :16420).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (TblCar_InvoiceList.LogLUBy :16421).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<CarInvoiceListDetail> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Car_InvoiceListDetail — Chi tiết bảng kê hóa đơn theo CarId.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:16423-16432 (TblCar_InvoiceListDetail).
/// </summary>
public class CarInvoiceListDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int CarInvoiceListId { get; set; }
    [JsonIgnore]
    public CarInvoiceList? Header { get; set; }

    /// <summary>Mã xe (TblCar_InvoiceListDetail.CarId :16425).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số tham chiếu bảng kê (TblCar_InvoiceListDetail.InvoiceListCode :16426).</summary>
    [Required, MaxLength(60)]
    public string InvoiceListCode { get; set; } = "";

    /// <summary>Số VIN tại thời điểm lập bảng kê (Car_InvoiceListDetail.VIN :17).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Số hóa đơn (TblCar_InvoiceListDetail.InvoiceNo :16427).</summary>
    [Required, MaxLength(80)]
    public string InvoiceNo { get; set; } = "";

    /// <summary>Ngày hóa đơn (TblCar_InvoiceListDetail.InvoiceDate :16428).</summary>
    public DateTime InvoiceDate { get; set; }

    /// <summary>Mã đại lý xuất hóa đơn (TblCar_InvoiceListDetail.InvoiceDealerCode :16429).</summary>
    [Required, MaxLength(50)]
    public string InvoiceDealerCode { get; set; } = "";

    /// <summary>Thời điểm cập nhật gần nhất (TblCar_InvoiceListDetail.LogLUDateTime :16430).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất (TblCar_InvoiceListDetail.LogLUBy :16431).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
