using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ Dlr_ContractCancel — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs:18503).
/// </summary>
public static class DlrContractCancelConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Cancel = "C";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Chờ duyệt (P)",
            [Approved] = "Đã duyệt (A)",
            [Cancel] = "Đã hủy (C)"
        };

        public static string Get(string? status)
            => !string.IsNullOrWhiteSpace(status) && Labels.TryGetValue(status, out var label) ? label : (status ?? "-");
    }

    public static class CancelReasonType
    {
        public const string Other = "RC5"; // Ghi chú hủy bắt buộc khi CtrCType = RC5
    }
}

/// <summary>
/// Thực thể Dlr_ContractCancel — Đề nghị hủy hợp đồng bán lẻ.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_ContractCancel.cs + DlrContractCancelController.cs.
/// </summary>
public class DlrContractCancel : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số đề nghị hủy — khóa nghiệp vụ duy nhất trong Org (Dlr_ContractCancel.ContractCNo).</summary>
    [Required, MaxLength(60)]
    public string ContractCNo { get; set; } = "";

    /// <summary>Ngày tạo đề nghị hủy (Dlr_ContractCancel.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Người tạo đề nghị hủy (CreatedBy).</summary>
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    /// <summary>Mã đại lý (Dlr_ContractCancel.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Tên đại lý (Dlr_ContractCancel.DealerName).</summary>
    [MaxLength(200)]
    public string? DealerName { get; set; }

    /// <summary>Ngày duyệt hủy (Dlr_ContractCancel.ApprovedDate).</summary>
    public DateTime? ApprovedDate { get; set; }

    /// <summary>Người duyệt hủy (ApprovedBy).</summary>
    [MaxLength(100)]
    public string? ApprovedBy { get; set; }

    /// <summary>Trạng thái đề nghị hủy: P / A / C (Dlr_ContractCancel.ContractCancelStatus).</summary>
    [Required, MaxLength(10)]
    public string ContractCancelStatus { get; set; } = DlrContractCancelConst.Status.Approved;

    /// <summary>Ghi chú đề nghị hủy (Dlr_ContractCancel.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Nhân sự HTV phụ trách (Dlr_ContractCancel.md_HTCStaffInCharge).</summary>
    [MaxLength(100)]
    public string? md_HTCStaffInCharge { get; set; }

    /// <summary>Mã miền đại lý (Dlr_ContractCancel.ma_AreaCode).</summary>
    [MaxLength(50)]
    public string? ma_AreaCode { get; set; }

    /// <summary>Tên miền đại lý (Dlr_ContractCancel.ma_AreaName).</summary>
    [MaxLength(150)]
    public string? ma_AreaName { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<DlrContractCancelCar> Cars { get; set; } = [];
    public List<DlrContractCancelDtl> Details { get; set; } = [];
}

/// <summary>
/// Thực thể Dlr_ContractCancelCar — Danh sách xe hủy theo CtrCarId trong Đề nghị hủy HĐBL.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_ContractCancelCar.cs.
/// </summary>
public class DlrContractCancelCar : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int DlrContractCancelId { get; set; }

    [JsonIgnore]
    public DlrContractCancel? Header { get; set; }

    /// <summary>Số đề nghị hủy (Dlr_ContractCancelCar.ContractCNo).</summary>
    [Required, MaxLength(60)]
    public string ContractCNo { get; set; } = "";

    /// <summary>Số hợp đồng bán lẻ (Dlr_ContractCancelCar.DlrContractNo).</summary>
    [Required, MaxLength(60)]
    public string DlrContractNo { get; set; } = "";

    /// <summary>Mã đặc tả xe (Dlr_ContractCancelCar.SpecCode).</summary>
    [MaxLength(60)]
    public string? SpecCode { get; set; }

    /// <summary>Mã model (Dlr_ContractCancelCar.ModelCode).</summary>
    [MaxLength(60)]
    public string? ModelCode { get; set; }

    /// <summary>Mã màu (Dlr_ContractCancelCar.ColorCode).</summary>
    [MaxLength(40)]
    public string? ColorCode { get; set; }

    /// <summary>Id xe trong hợp đồng bán lẻ — đơn vị hủy (Dlr_ContractCancelCar.CtrCarId).</summary>
    [Required, MaxLength(60)]
    public string CtrCarId { get; set; } = "";

    /// <summary>Mã lý do hủy chi tiết (Dlr_ContractCancelCar.CtrCTDNo).</summary>
    [Required, MaxLength(50)]
    public string CtrCTDNo { get; set; } = "";

    /// <summary>Nhóm lý do hủy (Dlr_ContractCancelCar.CtrCType — RC5 bắt buộc Remark).</summary>
    [MaxLength(50)]
    public string? CtrCType { get; set; }

    /// <summary>Ghi chú hủy xe (Dlr_ContractCancelCar.Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Ngày giao dự kiến (Dlr_ContractCancelCar.DlvExpectedDate).</summary>
    public DateTime? DlvExpectedDate { get; set; }

    /// <summary>Mô tả spec hiển thị (SpecDescription).</summary>
    [MaxLength(250)]
    public string? SpecDescription { get; set; }

    /// <summary>Tên model hiển thị (ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Tên màu tiếng Việt (TenMauTV).</summary>
    [MaxLength(100)]
    public string? TenMauTV { get; set; }

    /// <summary>Tên màu tiếng Anh (TenMauTA).</summary>
    [MaxLength(100)]
    public string? TenMauTA { get; set; }

    /// <summary>Tên lý do hủy chi tiết (mcctd_CtrCTDName).</summary>
    [MaxLength(250)]
    public string? mcctd_CtrCTDName { get; set; }

    /// <summary>Alias export tên model (mcm_ModelName).</summary>
    [MaxLength(150)]
    public string? mcm_ModelName { get; set; }

    /// <summary>Alias export mô tả spec (mcs_SpecDescription).</summary>
    [MaxLength(250)]
    public string? mcs_SpecDescription { get; set; }

    /// <summary>Alias export tên màu TV (mcc_ColorName).</summary>
    [MaxLength(100)]
    public string? mcc_ColorName { get; set; }

    /// <summary>Alias export tên màu TA (mcc_ColorNameEN).</summary>
    [MaxLength(100)]
    public string? mcc_ColorNameEN { get; set; }

    /// <summary>Thời điểm cập nhật gần nhất.</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật gần nhất.</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thực thể Dlr_ContractCancelDtl — Chi tiết đề nghị hủy HĐBL (phục vụ Search/Export).
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_ContractCancelDtl.cs.
/// </summary>
public class DlrContractCancelDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }
    public int DlrContractCancelId { get; set; }

    [JsonIgnore]
    public DlrContractCancel? Header { get; set; }

    [Required, MaxLength(60)]
    public string ContractCNo { get; set; } = "";

    [Required, MaxLength(60)]
    public string DlrContractNo { get; set; } = "";

    [MaxLength(80)]
    public string? DC_DlrContractNoUser { get; set; }

    public DateTime? DC_CreatedDate { get; set; }

    [MaxLength(60)]
    public string? ModelCode { get; set; }

    [MaxLength(150)]
    public string? MCM_ModelName { get; set; }

    [MaxLength(60)]
    public string? SpecCode { get; set; }

    [MaxLength(250)]
    public string? MCS_SpecDescription { get; set; }

    [MaxLength(40)]
    public string? ColorCode { get; set; }

    [MaxLength(100)]
    public string? MCC_ColorName { get; set; }

    public int QtyRemain { get; set; }
    public int Qty { get; set; } = 1;

    [MaxLength(50)]
    public string? ContractUpdateType { get; set; }

    [MaxLength(500)]
    public string? Remark { get; set; }

    [MaxLength(60)]
    public string? DDC_CustomerCode { get; set; }

    [MaxLength(200)]
    public string? DDC_FullName { get; set; }

    [MaxLength(300)]
    public string? DDC_Address { get; set; }

    [MaxLength(30)]
    public string? DDC_PhoneNo { get; set; }

    [MaxLength(50)]
    public string? DDC_IDCardNo { get; set; }

    public DateTime? DDC_DateOfBirth { get; set; }

    [MaxLength(60)]
    public string? SMCode { get; set; }

    [MaxLength(150)]
    public string? MSM_SMName { get; set; }

    [MaxLength(150)]
    public string? ma_AreaName { get; set; }

    [MaxLength(100)]
    public string? md_HTCStaffInCharge { get; set; }

    [MaxLength(120)]
    public string? MP_PROVINCENAME { get; set; }

    [MaxLength(120)]
    public string? MD_DISTRICTNAME { get; set; }

    [MaxLength(150)]
    public string? MB_BANKNAME { get; set; }

    [MaxLength(200)]
    public string? DDC2_FULLNAME { get; set; }

    [MaxLength(300)]
    public string? DDC2_ADDRESS { get; set; }

    [MaxLength(30)]
    public string? DDC2_PHONENO { get; set; }

    public DateTime? DLVEXPECTEDDATE { get; set; }
}
