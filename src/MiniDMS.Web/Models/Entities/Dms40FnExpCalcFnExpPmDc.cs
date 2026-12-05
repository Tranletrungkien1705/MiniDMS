using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho DMS40_FnExp_Calc_FnExp_PmDc — port 1:1 từ 2023.3.DMS.Sales:
/// Const.Main.cs:18072 (DlrSignStatus), :18089 (HTCSignStatus), :18232 (FnExpStatus).
/// </summary>
public static class CalcFnExpPmDcConst
{
    public static class SignStatus
    {
        public const string Pending = "P";
        public const string Approved1 = "A1";
        public const string Approved2 = "A2";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ ký (P)",
            [Approved1] = "Đã duyệt C1 (A1)",
            [Approved2] = "Đã ký C2 (A2)",
            [Cancel] = "Đã hủy (C)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public static class FnExpStatus
    {
        public const string NotSign = "NS";
        public const string Signed = "S";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [NotSign] = "Chưa ký (NS)",
            [Signed] = "Đã ký (S)",
            [Cancel] = "Đã hủy (C)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }
}

/// <summary>
/// Thực thể DMS40_FnExp_Calc_FnExp_PmDc — Bảng tính Chi phí tài chính (CPTC) và Chiết khấu thanh toán (CKTT) đại lý TCG.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:14390-14422 (TblDMS40_FnExp_Calc_FnExp_PmDc) + DMS40_FnExp_Calc_FnExp_PmDc.cs.
/// </summary>
public class Dms40FnExpCalcFnExpPmDc : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số bảng tính chi phí — khóa nghiệp vụ duy nhất trong Org (TblDMS40_FnExp_Calc_FnExp_PmDc.CaNo :14392).</summary>
    [Required, MaxLength(60)]
    public string CaNo { get; set; } = "";

    /// <summary>Mã đại lý (TblDMS40_FnExp_Calc_FnExp_PmDc.DealerCode :14393).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (DMS40_FnExp_Calc_FnExp_PmDc.DealerName :19).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Tên bảng tính (TblDMS40_FnExp_Calc_FnExp_PmDc.CAName :14417).</summary>
    [MaxLength(200)]
    public string? CAName { get; set; }

    /// <summary>Kỳ tính CPTC hiện tại - từ ngày (TblDMS40_FnExp_Calc_FnExp_PmDc.TermFrom :14413).</summary>
    public DateTime TermFrom { get; set; }

    /// <summary>Kỳ tính CPTC hiện tại - đến ngày (TblDMS40_FnExp_Calc_FnExp_PmDc.TermTo :14414).</summary>
    public DateTime TermTo { get; set; }

    /// <summary>Kỳ tính CPTC trước - từ ngày (TblDMS40_FnExp_Calc_FnExp_PmDc.TermPrevFrom :14415).</summary>
    public DateTime TermPrevFrom { get; set; }

    /// <summary>Kỳ tính CPTC trước - đến ngày (TblDMS40_FnExp_Calc_FnExp_PmDc.TermPrevTo :14416).</summary>
    public DateTime TermPrevTo { get; set; }

    /// <summary>Lãi suất CPTC % (0-100) (TblDMS40_FnExp_Calc_FnExp_PmDc.FnExpPercent :14420).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal FnExpPercent { get; set; }

    /// <summary>Lãi suất CKTT % (0-100) (TblDMS40_FnExp_Calc_FnExp_PmDc.PmtDsTCGPercent :14421).</summary>
    [Column(TypeName = "decimal(18,4)")]
    public decimal PmtDsTCGPercent { get; set; }

    /// <summary>Pháp nhân: 1=HTC, 2=HTV (CalcFnExpPmDcController.Search).</summary>
    [MaxLength(5)]
    public string FlagisHTC { get; set; } = CarVinConst.FlagIsHtc.HTC;

    /// <summary>Đường dẫn file chứng từ CPTC (TblDMS40_FnExp_Calc_FnExp_PmDc.FilePathFnExp :14394).</summary>
    [MaxLength(500)]
    public string? FilePathFnExp { get; set; }

    /// <summary>Đường dẫn file chứng từ CKTT (TblDMS40_FnExp_Calc_FnExp_PmDc.FilePathPmtDC :14395).</summary>
    [MaxLength(500)]
    public string? FilePathPmtDC { get; set; }

    /// <summary>Trạng thái ký đại lý: P / A1 / A2 (TblDMS40_FnExp_Calc_FnExp_PmDc.DlrSignStatus :14410).</summary>
    [MaxLength(10)]
    public string DlrSignStatus { get; set; } = CalcFnExpPmDcConst.SignStatus.Pending;

    /// <summary>Trạng thái ký HTC: P / A1 / A2 (TblDMS40_FnExp_Calc_FnExp_PmDc.HTCSignStatus :14411).</summary>
    [MaxLength(10)]
    public string HTCSignStatus { get; set; } = CalcFnExpPmDcConst.SignStatus.Pending;

    /// <summary>Trạng thái bảng tính: NS=Chưa ký, S=Đã ký, C=Đã hủy (TblDMS40_FnExp_Calc_FnExp_PmDc.FnExpStatus :14412).</summary>
    [MaxLength(10)]
    public string FnExpStatus { get; set; } = CalcFnExpPmDcConst.FnExpStatus.NotSign;

    /// <summary>Thời điểm tạo (TblDMS40_FnExp_Calc_FnExp_PmDc.CreateDTime :14396).</summary>
    public DateTime CreateDTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo (TblDMS40_FnExp_Calc_FnExp_PmDc.CreateBy :14397).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất nghiệp vụ (TblDMS40_FnExp_Calc_FnExp_PmDc.LUDTime :14398).</summary>
    public DateTime? LUDTime { get; set; }

    /// <summary>Người cập nhật nghiệp vụ (TblDMS40_FnExp_Calc_FnExp_PmDc.LUBy :14399).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Thời điểm đại lý xác nhận C1 (TblDMS40_FnExp_Calc_FnExp_PmDc.DlrAppr1DTime :14400).</summary>
    public DateTime? DlrAppr1DTime { get; set; }

    /// <summary>Người đại lý xác nhận C1 (TblDMS40_FnExp_Calc_FnExp_PmDc.DlrAppr1By :14401).</summary>
    [MaxLength(100)]
    public string? DlrAppr1By { get; set; }

    /// <summary>Thời điểm đại lý ký C2 (TblDMS40_FnExp_Calc_FnExp_PmDc.DlrAppr2DTime :14402).</summary>
    public DateTime? DlrAppr2DTime { get; set; }

    /// <summary>Người đại lý ký C2 (TblDMS40_FnExp_Calc_FnExp_PmDc.DlrAppr2By :14403).</summary>
    [MaxLength(100)]
    public string? DlrAppr2By { get; set; }

    /// <summary>Thời điểm HTC duyệt C1 (TblDMS40_FnExp_Calc_FnExp_PmDc.HTCAppr1DTime :14404).</summary>
    public DateTime? HTCAppr1DTime { get; set; }

    /// <summary>Người HTC duyệt C1 (TblDMS40_FnExp_Calc_FnExp_PmDc.HTCAppr1By :14405).</summary>
    [MaxLength(100)]
    public string? HTCAppr1By { get; set; }

    /// <summary>Thời điểm HTC ký C2 (TblDMS40_FnExp_Calc_FnExp_PmDc.HTCAppr2DTime :14406).</summary>
    public DateTime? HTCAppr2DTime { get; set; }

    /// <summary>Người HTC ký C2 (TblDMS40_FnExp_Calc_FnExp_PmDc.HTCAppr2By :14407).</summary>
    [MaxLength(100)]
    public string? HTCAppr2By { get; set; }

    /// <summary>Thời điểm hủy duyệt (TblDMS40_FnExp_Calc_FnExp_PmDc.CancelDTime :14408).</summary>
    public DateTime? CancelDTime { get; set; }

    /// <summary>Người hủy duyệt (TblDMS40_FnExp_Calc_FnExp_PmDc.CancelBy :14409).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>ID file CPTC trên File Center (DMS40_FnExp_Calc_FnExp_PmDc.FileCPTCId :31).</summary>
    [MaxLength(100)]
    public string? FileCPTCId { get; set; }

    /// <summary>Loại file CPTC (DMS40_FnExp_Calc_FnExp_PmDc.FileCPTCType :32).</summary>
    [MaxLength(50)]
    public string? FileCPTCType { get; set; }

    /// <summary>Tên đầy đủ file CPTC (DMS40_FnExp_Calc_FnExp_PmDc.FileCPTCFullName :33).</summary>
    [MaxLength(250)]
    public string? FileCPTCFullName { get; set; }

    /// <summary>URL File Service CPTC (DMS40_FnExp_Calc_FnExp_PmDc.FileCPTCUrlFS :34).</summary>
    [MaxLength(500)]
    public string? FileCPTCUrlFS { get; set; }

    /// <summary>ID file CKTT trên File Center (DMS40_FnExp_Calc_FnExp_PmDc.FileCKTTId :35).</summary>
    [MaxLength(100)]
    public string? FileCKTTId { get; set; }

    /// <summary>Loại file CKTT (DMS40_FnExp_Calc_FnExp_PmDc.FileCKTTType :36).</summary>
    [MaxLength(50)]
    public string? FileCKTTType { get; set; }

    /// <summary>Tên đầy đủ file CKTT (DMS40_FnExp_Calc_FnExp_PmDc.FileCKTTFullName :37).</summary>
    [MaxLength(250)]
    public string? FileCKTTFullName { get; set; }

    /// <summary>URL File Service CKTT (DMS40_FnExp_Calc_FnExp_PmDc.FileCKTTUrlFS :38).</summary>
    [MaxLength(500)]
    public string? FileCKTTUrlFS { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblDMS40_FnExp_Calc_FnExp_PmDc.LogLUDateTime :14418).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblDMS40_FnExp_Calc_FnExp_PmDc.LogLUBy :14419).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<Dms40FnExpCalcFnExpPmDcDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể DMS40_FnExp_Calc_FnExp_PmDcDtl — Chi tiết tính CPTC/CKTT từng xe.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:14423-14448 (TblDMS40_FnExp_Calc_FnExp_PmDcDtl).
/// </summary>
public class Dms40FnExpCalcFnExpPmDcDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int Dms40FnExpCalcFnExpPmDcId { get; set; }
    [JsonIgnore]
    public Dms40FnExpCalcFnExpPmDc? Header { get; set; }

    /// <summary>Số bảng tính (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.CaNo :14425).</summary>
    [Required, MaxLength(60)]
    public string CaNo { get; set; } = "";

    /// <summary>Mã xe (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.CarId :14426).</summary>
    [Required, MaxLength(50)]
    public string CarId { get; set; } = "";

    /// <summary>Số VIN (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.VIN :14427).</summary>
    [MaxLength(50)]
    public string? VIN { get; set; }

    /// <summary>Mã đại lý (DMS40_FnExp_Calc_FnExp_PmDcDtl.DealerCode :44).</summary>
    [MaxLength(50)]
    public string? DealerCode { get; set; }

    /// <summary>Số đơn hàng (DMS40_FnExp_Calc_FnExp_PmDcDtl.SOCode :61).</summary>
    [MaxLength(60)]
    public string? SOCode { get; set; }

    /// <summary>Mã model (DMS40_FnExp_Calc_FnExp_PmDcDtl.ModelCode :62).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mô tả xe (DMS40_FnExp_Calc_FnExp_PmDcDtl.SpecDescription :65).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Loại lắp ráp CBU/CKD (DMS40_FnExp_Calc_FnExp_PmDcDtl.AssemblyStatus :66).</summary>
    [MaxLength(10)]
    public string? AssemblyStatus { get; set; }

    /// <summary>Cờ xe sắp hủy (DMS40_FnExp_Calc_FnExp_PmDcDtl.FlagEarlyCancel :67).</summary>
    [MaxLength(5)]
    public string? FlagEarlyCancel { get; set; }

    /// <summary>Giá thực tế cuối cùng (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.UnitPriceActual :14430).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPriceActual { get; set; }

    /// <summary>Ngày hủy xe (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.CarCancelDate :14431).</summary>
    public DateTime? CarCancelDate { get; set; }

    /// <summary>Ngày duyệt đơn hàng (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.SodApprovedDate :14432).</summary>
    public DateTime? SodApprovedDate { get; set; }

    /// <summary>Ngày hết hạn TT cọc (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.SodDepositDutyEndDate :14433).</summary>
    public DateTime? SodDepositDutyEndDate { get; set; }

    /// <summary>Ngày TT lớn hơn 100% giá trị xe (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.TotalCompletedDate :14434).</summary>
    public DateTime? TotalCompletedDate { get; set; }

    /// <summary>Ngày hiệu lực (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.DateStart :14435).</summary>
    public DateTime? DateStart { get; set; }

    /// <summary>Ngày kết thúc (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.DateEnd :14436).</summary>
    public DateTime? DateEnd { get; set; }

    /// <summary>Kỳ hạn thực tế (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.TermActual :14437).</summary>
    public int? TermActual { get; set; }

    /// <summary>Số ngày tính CPTC cọc (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.FnDepositCountDate :14438).</summary>
    public int FnDepositCountDate { get; set; }

    /// <summary>Số tiền CPTC cọc (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.FnDepositAmount :14439).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal FnDepositAmount { get; set; }

    /// <summary>Số ngày tính CPTC bảo lãnh (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.FnGrtCountDate :14440).</summary>
    public int FnGrtCountDate { get; set; }

    /// <summary>Số tiền CPTC bảo lãnh (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.FnGrtAmount :14441).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal FnGrtAmount { get; set; }

    /// <summary>Tổng tiền CPTC (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.FnTotalAmount :14442).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal FnTotalAmount { get; set; }

    /// <summary>Số ngày tính CKTT (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.PDCountDate :14443).</summary>
    public int PDCountDate { get; set; }

    /// <summary>Số tiền CKTT (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.PDAmount :14444).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal PDAmount { get; set; }

    /// <summary>Trạng thái chi tiết (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.FnExpStatusDtl :14445).</summary>
    [MaxLength(10)]
    public string FnExpStatusDtl { get; set; } = CalcFnExpPmDcConst.SignStatus.Pending;

    /// <summary>Thời điểm cập nhật nghiệp vụ (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.LUDTime :14428).</summary>
    public DateTime? LUDTime { get; set; }

    /// <summary>Người cập nhật nghiệp vụ (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.LUBy :14429).</summary>
    [MaxLength(100)]
    public string? LUBy { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.LogLUDateTime :14446).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (TblDMS40_FnExp_Calc_FnExp_PmDcDtl.LogLUBy :14447).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
