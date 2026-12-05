using System.ComponentModel.DataAnnotations;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Thực thể Mst_Area — Danh mục khu vực địa lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Area.cs &amp; MstAreaController.cs.
/// </summary>
public class MstArea : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã khu vực (AreaCode).</summary>
    [Required, MaxLength(40)]
    public string AreaCode { get; set; } = "";

    /// <summary>Tên khu vực (AreaName).</summary>
    [Required, MaxLength(150)]
    public string AreaName { get; set; } = "";

    /// <summary>Mã khu vực cha (AreaRootCode).</summary>
    [MaxLength(40)]
    public string? AreaRootCode { get; set; }

    /// <summary>Cấp độ khu vực (Level).</summary>
    [MaxLength(10)]
    public string? Level { get; set; }

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDTimeUTC { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thực thể Mst_Province — Danh mục tỉnh/thành phố.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/Mst_Province.cs &amp; MstProvinceController.cs.
/// </summary>
public class MstProvince : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Mã tỉnh/thành phố (ProvinceCode).</summary>
    [Required, MaxLength(40)]
    public string ProvinceCode { get; set; } = "";

    /// <summary>Mã khu vực (AreaCode).</summary>
    [MaxLength(40)]
    public string? AreaCode { get; set; }

    /// <summary>Tên tỉnh/thành phố (ProvinceName).</summary>
    [Required, MaxLength(150)]
    public string ProvinceName { get; set; } = "";

    /// <summary>Cờ hoạt động 1/0 (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thực thể Mst_Bank — Danh mục ngân hàng / chi nhánh ngân hàng.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_Bank.cs &amp; MstBankController.cs.
/// </summary>
public class MstBank : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(40)]
    public string BankCode { get; set; } = "";

    [MaxLength(40)]
    public string? BankCodeParent { get; set; }

    [Required, MaxLength(200)]
    public string BankName { get; set; } = "";

    [MaxLength(60)]
    public string? BankBUCode { get; set; }
    [MaxLength(60)]
    public string? BankBUPattern { get; set; }

    /// <summary>Ngân hàng nhận thanh toán 1/0 (FlagPaymentBank).</summary>
    [Required, MaxLength(5)]
    public string FlagPaymentBank { get; set; } = "0";

    /// <summary>Ngân hàng thế chấp/bảo lãnh 1/0 (FlagMortageBank).</summary>
    [Required, MaxLength(5)]
    public string FlagMortageBank { get; set; } = "0";

    /// <summary>Ngân hàng giám sát 1/0 — chỉ hội sở BankCodeParent=ALL (FlagMonitorBank).</summary>
    [Required, MaxLength(5)]
    public string FlagMonitorBank { get; set; } = "0";

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(40)]
    public string? PhoneNo { get; set; }
    [MaxLength(40)]
    public string? FaxNo { get; set; }
    [MaxLength(300)]
    public string? Address { get; set; }
    [MaxLength(120)]
    public string? PICName { get; set; }
    [MaxLength(40)]
    public string? PICPhoneNo { get; set; }
    [MaxLength(150)]
    public string? PICEmail { get; set; }
    [MaxLength(300)]
    public string? Remark { get; set; }
    [MaxLength(40)]
    public string? ProvinceCode { get; set; }
    [MaxLength(150)]
    public string? ProvinceName { get; set; }
    [MaxLength(40)]
    public string? BenBankCode { get; set; }

    /// <summary>Số ngày đề nghị gia hạn bảo lãnh (NumberOfGuaranteeExt).</summary>
    public int NumberOfGuaranteeExt { get; set; }

    /// <summary>Đối tượng sử dụng: BANK.HO / BANK.CN (BizUserType).</summary>
    [MaxLength(30)]
    public string? BizUserType { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thực thể Mst_BankAccount — Tài khoản ngân hàng theo Đại lý / HTC.
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_BankAccount.cs &amp; MstBankAccountController.cs.
/// </summary>
public class MstBankAccount : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string AccountNo { get; set; } = "";

    [Required, MaxLength(40)]
    public string BankCode { get; set; } = "";

    [MaxLength(60)]
    public string? DealerCode { get; set; }

    [Required, MaxLength(200)]
    public string AccountName { get; set; } = "";

    /// <summary>Là tài khoản công văn đòi nợ bảo lãnh 1/0 (FlagAccGrtClaim).</summary>
    [Required, MaxLength(5)]
    public string FlagAccGrtClaim { get; set; } = "0";

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    [MaxLength(60)]
    public string? AccountNoHTC { get; set; }
    [MaxLength(200)]
    public string? DealerName { get; set; }
    [MaxLength(200)]
    public string? BankName { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thực thể Mst_BankDealer — Ngân hàng liên kết đại lý (bảo lãnh &amp; thanh toán).
/// Port 1:1 từ 2023.3.DMS.Sales: Models/DMSSales/Mst_BankDealer.cs &amp; MstBankDealerController.cs.
/// </summary>
public class MstBankDealer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string DealerCode { get; set; } = "";

    [Required, MaxLength(40)]
    public string BankCode { get; set; } = "";

    [MaxLength(200)]
    public string? BankName { get; set; }
    [MaxLength(200)]
    public string? DealerName { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    /// <summary>Là ngân hàng bảo lãnh 1/0 (FlagBankGrt).</summary>
    [Required, MaxLength(5)]
    public string FlagBankGrt { get; set; } = "1";

    /// <summary>Là ngân hàng thanh toán 1/0 (FlagBankPmt).</summary>
    [Required, MaxLength(5)]
    public string FlagBankPmt { get; set; } = "1";

    [MaxLength(300)]
    public string? Remark { get; set; }
    [MaxLength(60)]
    public string? BankBranchCode { get; set; }
    [MaxLength(200)]
    public string? BankBranchName { get; set; }
    [MaxLength(80)]
    public string? CreditContractNo { get; set; }
    [MaxLength(20)]
    public string? CreditContractDate { get; set; }
    public decimal CreditAmount { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
