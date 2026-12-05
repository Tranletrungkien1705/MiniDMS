using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cho Dlr_Contract — port 1:1 từ 2023.3.DMS.Sales (Const.Main.cs DlrCtrStatus1).
/// </summary>
public static class DlrContractConst
{
    public static class Status
    {
        public const string Pending = "P";
        public const string Approved = "A";
        public const string Cancel = "C";
        public const string Finish = "F";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Pending] = "Mới tạo (P)",
            [Approved] = "Đã duyệt (A)",
            [Cancel] = "Đã hủy (C)",
            [Finish] = "Hoàn thành (F)",
        };

        public static string Get(string? code) => !string.IsNullOrWhiteSpace(code) && Labels.TryGetValue(code, out var v) ? v : (code ?? "-");
    }

    public static class PmtType
    {
        public const string TienMat = "TM";
        public const string TraGop = "TG";
    }
}

/// <summary>
/// Thực thể Dlr_Contract — Hợp đồng bán lẻ đại lý (kèm điều khoản in Dlr_Contract_UpdContractF).
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_Contract.cs + Dlr_Contract_UpdContractF.cs.
/// </summary>
public class DlrContract : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số HĐ bán lẻ — khóa nghiệp vụ duy nhất trong Org (Dlr_Contract.DlrContractNo).</summary>
    [Required, MaxLength(60)]
    public string DlrContractNo { get; set; } = "";

    /// <summary>Số HĐ bán lẻ User tự nhập (Dlr_Contract.DlrContractNoUser).</summary>
    [MaxLength(80)]
    public string? DlrContractNoUser { get; set; }

    /// <summary>Mã đại lý (Dlr_Contract.DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Vùng đại lý (Dlr_Contract.AreaNameDealer).</summary>
    [MaxLength(150)]
    public string? AreaNameDealer { get; set; }

    /// <summary>Loại khách hàng (Dlr_Contract.SalesGroupType).</summary>
    [MaxLength(50)]
    public string? SalesGroupType { get; set; }

    /// <summary>Tên loại khách hàng (Dlr_Contract.SalesGroupTypeName).</summary>
    [MaxLength(150)]
    public string? SalesGroupTypeName { get; set; }

    /// <summary>Mã kiểu bán lẻ (Dlr_Contract.SalesType).</summary>
    [MaxLength(50)]
    public string? SalesType { get; set; }

    /// <summary>Tên kiểu bán lẻ (Dlr_Contract.SalesTypeNameVN).</summary>
    [MaxLength(150)]
    public string? SalesTypeNameVN { get; set; }

    /// <summary>Cờ bán ngang 0/1 (Dlr_Contract.FlagBanNgang).</summary>
    [MaxLength(5)]
    public string FlagBanNgang { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Mã đại lý mua nếu bán ngang (Dlr_Contract.DealerCodeBuyer).</summary>
    [MaxLength(50)]
    public string? DealerCodeBuyer { get; set; }

    /// <summary>Mã KH sở hữu (Dlr_Contract.CustomerCode).</summary>
    [MaxLength(60)]
    public string? CustomerCode { get; set; }

    /// <summary>Tên KH sở hữu (Dlr_Contract.FullName).</summary>
    [MaxLength(200)]
    public string? FullName { get; set; }

    /// <summary>Địa chỉ KH sở hữu (Dlr_Contract.Address).</summary>
    [MaxLength(400)]
    public string? Address { get; set; }

    /// <summary>SĐT KH sở hữu (Dlr_Contract.PhoneNo).</summary>
    [MaxLength(50)]
    public string? PhoneNo { get; set; }

    /// <summary>Mã tỉnh KH sở hữu (Dlr_Contract.ProvinceCode).</summary>
    [MaxLength(30)]
    public string? ProvinceCode { get; set; }

    /// <summary>Tên tỉnh KH sở hữu (Dlr_Contract.ProvinceName).</summary>
    [MaxLength(150)]
    public string? ProvinceName { get; set; }

    /// <summary>Quận/Huyện KH sở hữu (Dlr_Contract.DistrictName).</summary>
    [MaxLength(150)]
    public string? DistrictName { get; set; }

    /// <summary>Số giấy tờ tùy thân KH sở hữu (Dlr_Contract.IDCardNo).</summary>
    [MaxLength(60)]
    public string? IDCardNo { get; set; }

    /// <summary>Loại giấy tờ tùy thân (Dlr_Contract.IDCardType).</summary>
    [MaxLength(30)]
    public string? IDCardType { get; set; }

    /// <summary>Tên loại GTTT (Dlr_Contract.IDCardTypeName).</summary>
    [MaxLength(100)]
    public string? IDCardTypeName { get; set; }

    /// <summary>Ngày sinh / thành lập KH sở hữu (Dlr_Contract.DateOfBirth).</summary>
    public DateTime? DateOfBirth { get; set; }

    /// <summary>Mã nhân viên bán hàng (Dlr_Contract.SMCode).</summary>
    [MaxLength(60)]
    public string? SMCode { get; set; }

    /// <summary>Tên nhân viên bán hàng (Dlr_Contract.SMName).</summary>
    [MaxLength(150)]
    public string? SMName { get; set; }

    /// <summary>Nhân viên NPP phụ trách (Dlr_Contract.HTCStaffInCharge).</summary>
    [MaxLength(150)]
    public string? HTCStaffInCharge { get; set; }

    /// <summary>Loại thanh toán TM/TG (Dlr_Contract.PmtType).</summary>
    [MaxLength(30)]
    public string? PmtType { get; set; }

    /// <summary>Ngày tạo hợp đồng (Dlr_Contract.CreatedDate).</summary>
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    /// <summary>Mã người giao dịch (Dlr_Contract.TransactorCode).</summary>
    [MaxLength(60)]
    public string? TransactorCode { get; set; }

    /// <summary>Tên người giao dịch (Dlr_Contract.TransactorFullName).</summary>
    [MaxLength(200)]
    public string? TransactorFullName { get; set; }

    /// <summary>Địa chỉ người giao dịch (Dlr_Contract.TransactorAddress).</summary>
    [MaxLength(400)]
    public string? TransactorAddress { get; set; }

    /// <summary>ĐT người giao dịch (Dlr_Contract.TransactorPhoneNo).</summary>
    [MaxLength(50)]
    public string? TransactorPhoneNo { get; set; }

    /// <summary>Mã tỉnh người giao dịch (Dlr_Contract.TransactorProvinceCode).</summary>
    [MaxLength(30)]
    public string? TransactorProvinceCode { get; set; }

    /// <summary>Tên tỉnh người giao dịch (Dlr_Contract.TransactorProvinceName).</summary>
    [MaxLength(150)]
    public string? TransactorProvinceName { get; set; }

    /// <summary>Quận/huyện người giao dịch (Dlr_Contract.TransactorDistrictName).</summary>
    [MaxLength(150)]
    public string? TransactorDistrictName { get; set; }

    /// <summary>GTTT người giao dịch (Dlr_Contract.TransactorIDCardNo).</summary>
    [MaxLength(60)]
    public string? TransactorIDCardNo { get; set; }

    /// <summary>Loại GTTT người giao dịch (Dlr_Contract.TransactorIDCardType).</summary>
    [MaxLength(30)]
    public string? TransactorIDCardType { get; set; }

    /// <summary>Tên loại GTTT người giao dịch (Dlr_Contract.TransactorIDCardTypeName).</summary>
    [MaxLength(100)]
    public string? TransactorIDCardTypeName { get; set; }

    /// <summary>Ngày sinh người giao dịch (Dlr_Contract.TransactorDateOfBirth).</summary>
    public DateTime? TransactorDateOfBirth { get; set; }

    /// <summary>Ngày tạo bản in mới nhất (Dlr_Contract.LastestFormDateTime).</summary>
    public DateTime? LastestFormDateTime { get; set; }

    /// <summary>Mã ngân hàng trả góp (Dlr_Contract.BankCode).</summary>
    [MaxLength(50)]
    public string? BankCode { get; set; }

    /// <summary>Tên ngân hàng trả góp (Dlr_Contract.BankName).</summary>
    [MaxLength(200)]
    public string? BankName { get; set; }

    /// <summary>Ngày ký hợp đồng (Dlr_Contract.ContractDate).</summary>
    public DateTime? ContractDate { get; set; }

    /// <summary>Ngày duyệt hợp đồng (Dlr_Contract.ApproveDTime).</summary>
    public DateTime? ApproveDTime { get; set; }

    /// <summary>Người duyệt hợp đồng (Dlr_Contract.ApproveBy).</summary>
    [MaxLength(100)]
    public string? ApproveBy { get; set; }

    /// <summary>Người tạo (Dlr_Contract.CreateBy).</summary>
    [MaxLength(100)]
    public string? CreateBy { get; set; }

    /// <summary>Ngày cập nhật (Dlr_Contract.UpdateDTime).</summary>
    public DateTime? UpdateDTime { get; set; }

    /// <summary>Người cập nhật (Dlr_Contract.UpdateBy).</summary>
    [MaxLength(100)]
    public string? UpdateBy { get; set; }

    /// <summary>Ngày hủy hợp đồng (Dlr_Contract.CancelDTime).</summary>
    public DateTime? CancelDTime { get; set; }

    /// <summary>Người hủy hợp đồng (Dlr_Contract.CancelBy).</summary>
    [MaxLength(100)]
    public string? CancelBy { get; set; }

    /// <summary>Trạng thái duyệt HĐ: P/A/C/F (Dlr_Contract.DlrCtrStatus).</summary>
    [MaxLength(10)]
    public string DlrCtrStatus { get; set; } = DlrContractConst.Status.Pending;

    /// <summary>Cờ hoàn thành giao dịch 0/1 (Dlr_Contract.FlagDealFinish).</summary>
    [MaxLength(5)]
    public string FlagDealFinish { get; set; } = CarVinConst.Flag.Inactive;

    /// <summary>Số hợp đồng gốc (Dlr_Contract.DlrContractNoBase).</summary>
    [MaxLength(60)]
    public string? DlrContractNoBase { get; set; }

    /// <summary>Mã người quản lý xe (Dlr_Contract.CustomerCode_Driver).</summary>
    [MaxLength(60)]
    public string? CustomerCode_Driver { get; set; }

    /// <summary>Tên người quản lý xe (Dlr_Contract.CustomerName_Driver).</summary>
    [MaxLength(200)]
    public string? CustomerName_Driver { get; set; }

    /// <summary>Địa chỉ người quản lý xe (Dlr_Contract.CustomerAddress_Driver).</summary>
    [MaxLength(400)]
    public string? CustomerAddress_Driver { get; set; }

    /// <summary>ĐT người quản lý xe (Dlr_Contract.CustomerPhone_Driver).</summary>
    [MaxLength(50)]
    public string? CustomerPhone_Driver { get; set; }

    /// <summary>Mã tỉnh người quản lý xe (Dlr_Contract.ProvinceCode_Driver).</summary>
    [MaxLength(30)]
    public string? ProvinceCode_Driver { get; set; }

    /// <summary>Tỉnh người quản lý xe (Dlr_Contract.ProvinceName_Driver).</summary>
    [MaxLength(150)]
    public string? ProvinceName_Driver { get; set; }

    /// <summary>Mã quận huyện người QL xe (Dlr_Contract.DistrictCode_Driver).</summary>
    [MaxLength(30)]
    public string? DistrictCode_Driver { get; set; }

    /// <summary>Quận huyện người QL xe (Dlr_Contract.DistrictName_Driver).</summary>
    [MaxLength(150)]
    public string? DistrictName_Driver { get; set; }

    /// <summary>GTTT người quản lý xe (Dlr_Contract.IDCardNo_Driver).</summary>
    [MaxLength(60)]
    public string? IDCardNo_Driver { get; set; }

    /// <summary>Loại GTTT người QL xe (Dlr_Contract.IDCardType_Driver).</summary>
    [MaxLength(30)]
    public string? IDCardType_Driver { get; set; }

    /// <summary>Tên loại GTTT người QL xe (Dlr_Contract.IDCardTypeName_Driver).</summary>
    [MaxLength(100)]
    public string? IDCardTypeName_Driver { get; set; }

    /// <summary>Ngày sinh người QL xe (Dlr_Contract.DateOfBirth_Driver).</summary>
    public DateTime? DateOfBirth_Driver { get; set; }

    /// <summary>Mã điểm bán hàng (Dlr_Contract.DealerSaleCode).</summary>
    [MaxLength(60)]
    public string? DealerSaleCode { get; set; }

    /// <summary>Tên điểm bán hàng (Dlr_Contract.DealerSaleName).</summary>
    [MaxLength(200)]
    public string? DealerSaleName { get; set; }

    // 17 điều khoản hợp đồng để in (Dlr_Contract_UpdContractF)
    [MaxLength(60)]
    public string? ContractFNo { get; set; }
    [MaxLength(500)]
    public string? Note { get; set; }
    [MaxLength(500)]
    public string? Promotion { get; set; }
    [MaxLength(300)]
    public string? TimePayment { get; set; }
    [MaxLength(300)]
    public string? MethodPayment { get; set; }
    [MaxLength(400)]
    public string? TimeAndAddressDelivery { get; set; }
    [MaxLength(300)]
    public string? TimeOwnerTransfer { get; set; }
    [MaxLength(500)]
    public string? RightAndResponsibilityPartySeller { get; set; }
    [MaxLength(500)]
    public string? RightAndResponsibilityPartyBuyer { get; set; }
    [MaxLength(400)]
    public string? Warrantly { get; set; }
    [MaxLength(500)]
    public string? OtherTerms { get; set; }
    [MaxLength(500)]
    public string? Remark { get; set; }
    [MaxLength(150)]
    public string? DlrDirectorName { get; set; }
    [MaxLength(120)]
    public string? DlrPosition { get; set; }
    [MaxLength(400)]
    public string? DlrNote { get; set; }
    [MaxLength(150)]
    public string? CusAccountBank { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (Dlr_Contract.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (Dlr_Contract.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<DlrContractDtl> Details { get; set; } = [];
    public List<DlrContractCar> Cars { get; set; } = [];
}

/// <summary>
/// Thực thể Dlr_ContractDtl — Chi tiết dòng xe gộp theo Spec/Model/Color của HĐ bán lẻ.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_ContractDtl.cs.
/// </summary>
public class DlrContractDtl : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int DlrContractId { get; set; }
    [JsonIgnore]
    public DlrContract? Header { get; set; }

    /// <summary>Số HĐ bán lẻ (Dlr_ContractDtl.DlrContractNo).</summary>
    [Required, MaxLength(60)]
    public string DlrContractNo { get; set; } = "";

    /// <summary>Mã model (Dlr_ContractDtl.ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Tên model (Dlr_ContractDtl.ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Mã spec (Dlr_ContractDtl.SpecCode).</summary>
    [Required, MaxLength(50)]
    public string SpecCode { get; set; } = "";

    /// <summary>Đặc tả xe (Dlr_ContractDtl.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mã màu (Dlr_ContractDtl.ColorCode).</summary>
    [Required, MaxLength(50)]
    public string ColorCode { get; set; } = "";

    /// <summary>Tên màu TV (Dlr_ContractDtl.ColorPairVn).</summary>
    [MaxLength(150)]
    public string? ColorPairVn { get; set; }

    /// <summary>Tên màu TA (Dlr_ContractDtl.ColorPairEn).</summary>
    [MaxLength(150)]
    public string? ColorPairEn { get; set; }

    /// <summary>Số lượng (Dlr_ContractDtl.Qty).</summary>
    public int Qty { get; set; }

    /// <summary>Số lượng hủy (Dlr_ContractDtl.QtyCancel).</summary>
    public int QtyCancel { get; set; }

    /// <summary>Lý do hủy (Dlr_ContractDtl.ContractUpdateTypeCancel).</summary>
    [MaxLength(100)]
    public string? ContractUpdateTypeCancel { get; set; }

    /// <summary>Số lượng đã giao (Dlr_ContractDtl.QtyDelivery).</summary>
    public int QtyDelivery { get; set; }

    /// <summary>Ngày giao xe dự kiến (Dlr_ContractDtl.DlvExpectedDate).</summary>
    public DateTime? DlvExpectedDate { get; set; }

    /// <summary>Đơn giá bán (Dlr_ContractDtl.UnitPrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UnitPrice { get; set; }

    /// <summary>Thành tiền (Dlr_ContractDtl.TotalPrice).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalPrice { get; set; }
}

/// <summary>
/// Thực thể Dlr_ContractCar — Chi tiết từng xe (per-VIN) trong HĐ bán lẻ.
/// Port 1:1 từ 2023.3.DMS.Sales: Dlr_ContractCar.cs.
/// </summary>
public class DlrContractCar : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int DlrContractId { get; set; }
    [JsonIgnore]
    public DlrContract? Header { get; set; }

    /// <summary>Số HĐ bán lẻ (Dlr_ContractCar.DlrContractNo).</summary>
    [Required, MaxLength(60)]
    public string DlrContractNo { get; set; } = "";

    /// <summary>Mã xe trong HĐ (Dlr_ContractCar.CtrCarId).</summary>
    [Required, MaxLength(60)]
    public string CtrCarId { get; set; } = "";

    /// <summary>Mã spec (Dlr_ContractCar.SpecCode).</summary>
    [Required, MaxLength(50)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã model (Dlr_ContractCar.ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã màu (Dlr_ContractCar.ColorCode).</summary>
    [Required, MaxLength(50)]
    public string ColorCode { get; set; } = "";

    /// <summary>Ngày giao xe dự kiến (Dlr_ContractCar.DlvExpectedDate).</summary>
    public DateTime? DlvExpectedDate { get; set; }

    /// <summary>% VAT (Dlr_ContractCar.VAT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal VAT { get; set; }

    /// <summary>Giá bán trước VAT (Dlr_ContractCar.UPBeforeVAT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UPBeforeVAT { get; set; }

    /// <summary>Tiền VAT (Dlr_ContractCar.ValVAT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal ValVAT { get; set; }

    /// <summary>Giá bán sau VAT (Dlr_ContractCar.UPAfterVAT).</summary>
    [Column(TypeName = "decimal(18,2)")]
    public decimal UPAfterVAT { get; set; }

    /// <summary>Cờ hủy xe Y/N hoặc 1/0 (Dlr_ContractCar.FlagCancel).</summary>
    [MaxLength(5)]
    public string FlagCancel { get; set; } = "0";

    /// <summary>Cờ đã giao xe Y/N hoặc 1/0 (Dlr_ContractCar.FlagDelivery).</summary>
    [MaxLength(5)]
    public string FlagDelivery { get; set; } = "0";

    /// <summary>Tên model hiển thị (Dlr_ContractCar.ModelName).</summary>
    [MaxLength(150)]
    public string? ModelName { get; set; }

    /// <summary>Đặc tả xe hiển thị (Dlr_ContractCar.SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Tên màu TV (Dlr_ContractCar.ColorPairVn).</summary>
    [MaxLength(150)]
    public string? ColorPairVn { get; set; }

    /// <summary>Tên màu TA (Dlr_ContractCar.ColorPairEn).</summary>
    [MaxLength(150)]
    public string? ColorPairEn { get; set; }

    /// <summary>Thời điểm cập nhật hệ thống (Dlr_ContractCar.LogLUDateTime).</summary>
    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    /// <summary>Người cập nhật hệ thống (Dlr_ContractCar.LogLUBy).</summary>
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
