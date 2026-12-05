using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Car_TestCar — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs:18300 TestCarStatus / TestCarStatusDtl).
/// </summary>
public static class CarTestCarConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Finished = "F";
        public const string Reject = "R";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Finished] = "Hoàn thành (F)",
            [Reject] = "Từ chối (R)",
            [Cancel] = "Đã hủy (C)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể Car_TestCar — Đề nghị đăng ký xe lái thử.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:13619-13635 (TblCar_TestCar) + Car_TestCar.cs.
/// </summary>
public class CarTestCar : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đề nghị xe lái thử — khóa nghiệp vụ duy nhất trong Org (TblCar_TestCar.TestCarCode :13621).</summary>
    [Required, MaxLength(60)]
    public string TestCarCode { get; set; } = "";

    /// <summary>Mã đại lý tạo đề nghị (TblCar_TestCar.DealerCode :13622).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (Car_TestCar.MD_DealerName :14).</summary>
    [MaxLength(200)]
    public string? MD_DealerName { get; set; }

    /// <summary>Ngày tạo đề nghị (TblCar_TestCar.CreatedDate :13623).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo đề nghị (TblCar_TestCar.CreatedBy :13624).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất nghiệp vụ (TblCar_TestCar.LUDateTime :13625).</summary>
    public DateTime? LUDateTime { get; set; }

    /// <summary>Người cập nhật nghiệp vụ (TblCar_TestCar.LUBy :13626).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Ngày duyệt đề nghị (TblCar_TestCar.ApprovedDate :13627).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt đề nghị (TblCar_TestCar.ApprovedBy :13628).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Ngày hoàn thành đề nghị (TblCar_TestCar.FinishedDate :13633).</summary>
    public DateTime? FinishedDate { get; set; }

    /// <summary>Người hoàn thành đề nghị (TblCar_TestCar.FinishedBy :13634).</summary>
    [MaxLength(100)]
    public string? FinishedBy { get; set; }

    /// <summary>Trạng thái đề nghị: P / A / F / R (TblCar_TestCar.TestCarStatus :13629).</summary>
    [MaxLength(10)]
    public string TestCarStatus { get; set; } = CarTestCarConst.Status.Pending;

    /// <summary>Ghi chú (TblCar_TestCar.Remark :13630).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblCar_TestCar.LogLUDateTime :13631).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblCar_TestCar.LogLUBy :13632).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<CarTestCarDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Car_TestCarDtl — Chi tiết xe đăng ký lái thử.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:13637-13646 (TblCar_TestCarDtl) + Car_TestCarDtl.cs.
/// </summary>
public class CarTestCarDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int CarTestCarId { get; set; }
    [JsonIgnore]
    public CarTestCar? Header { get; set; }

    /// <summary>Số đề nghị xe lái thử (TblCar_TestCarDtl.TestCarCode :13639).</summary>
    [Required, MaxLength(60)]
    public string TestCarCode { get; set; } = "";

    /// <summary>Mã xe (TblCar_TestCarDtl.CarId :13640).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Thời gian ĐK lái thử từ (TblCar_TestCarDtl.EffDateStart :13641).</summary>
    public DateTime EffDateStart { get; set; }

    /// <summary>Thời gian ĐK lái thử đến (TblCar_TestCarDtl.EffDateEnd :13642).</summary>
    public DateTime EffDateEnd { get; set; }

    /// <summary>Trạng thái chi tiết: P / A / F / R / C (TblCar_TestCarDtl.TestCarStatusDtl :13643).</summary>
    [MaxLength(10)]
    public string TestCarStatusDtl { get; set; } = CarTestCarConst.Status.Pending;

    /// <summary>Thời điểm cập nhật hệ thống (TblCar_TestCarDtl.LogLUDateTime :13644).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblCar_TestCarDtl.LogLUBy :13645).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
