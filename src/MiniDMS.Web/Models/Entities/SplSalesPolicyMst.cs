using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Hằng số nghiệp vụ cụm SPL_SalesPolicyMst — port nguyên văn từ 2023.3.DMS.Sales:
/// Const.Main.cs:19058-19062 (SPSRType).
/// </summary>
public static class SplSalesPolicyConst
{
    public static class PolicyType
    {
        public const string Moi = "MOI";       // Chính sách mới
        public const string GiaHan = "GIAHAN"; // Chính sách gia hạn (bắt buộc SPSRRoot)

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Moi] = "Chính sách mới (MOI)",
            [GiaHan] = "Gia hạn (GIAHAN)"
        };

        public static string Get(string? type)
            => type != null && Labels.TryGetValue(type, out var label) ? label : (type ?? "");
    }

    public static class ValidFlag
    {
        public const string Valid = "1";
        public const string Invalid = "0";

        public static readonly Dictionary<string, string> Labels = new(StringComparer.OrdinalIgnoreCase)
        {
            [Valid] = "Hiệu lực (1)",
            [Invalid] = "Hết hiệu lực (0)"
        };

        public static string Get(string? flag)
            => flag != null && Labels.TryGetValue(flag, out var label) ? label : (flag ?? "");
    }
}

/// <summary>
/// Thực thể SPL_SalesPolicyMst — Danh mục Chính sách bán hàng hỗ trợ Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales:
/// - Const.Main.cs:14262-14279 (TblSPL_SalesPolicyMst)
/// - SPL_SalesPolicyMst.cs &amp; SPLSalesPolicyMstController.cs &amp; SalesPolicy.cs
/// </summary>
public class SplSalesPolicyMst : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>Số chính sách — khóa nghiệp vụ duy nhất trong Org (SPSRCode).</summary>
    [Required, MaxLength(50)]
    public string SPSRCode { get; set; } = "";

    /// <summary>Số hiệu văn bản quyết định (SPNo).</summary>
    [MaxLength(100)]
    public string? SPNo { get; set; }

    /// <summary>Đường dẫn file đính kèm (FilePath).</summary>
    [MaxLength(500)]
    public string? FilePath { get; set; }

    /// <summary>Tên file đính kèm hiển thị (FileName).</summary>
    [MaxLength(200)]
    public string? FileName { get; set; }

    /// <summary>Ngày áp dụng từ (StartDate).</summary>
    public DateTime StartDate { get; set; } = DateTime.Today;

    /// <summary>Ngày áp dụng đến (EndDate).</summary>
    public DateTime EndDate { get; set; } = DateTime.Today.AddMonths(1);

    /// <summary>Loại chính sách: MOI hoặc GIAHAN (SPSRType).</summary>
    [Required, MaxLength(20)]
    public string SPSRType { get; set; } = SplSalesPolicyConst.PolicyType.Moi;

    /// <summary>Hình thức hỗ trợ kinh doanh (FormBusinessSupportCode).</summary>
    [Required, MaxLength(50)]
    public string FormBusinessSupportCode { get; set; } = "HTBL";

    /// <summary>Số chính sách gốc nếu là GIAHAN (SPSRRoot).</summary>
    [MaxLength(50)]
    public string? SPSRRoot { get; set; }

    /// <summary>Về việc / mô tả chính sách (Remark).</summary>
    [MaxLength(500)]
    public string? Remark { get; set; }

    /// <summary>Trạng thái hiệu lực: 1=Hiệu lực, 0=Không hiệu lực (FlagMstValid).</summary>
    [Required, MaxLength(5)]
    public string FlagMstValid { get; set; } = SplSalesPolicyConst.ValidFlag.Valid;

    /// <summary>Cờ hoạt động hệ thống (FlagActive).</summary>
    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    public List<SplSalesPolicyMstDetail> Details { get; set; } = [];
    public List<SplSalesPolicyMstDetailDealer> DealerDetails { get; set; } = [];
}

/// <summary>
/// Thực thể SPL_SalesPolicyMstDetail — Chi tiết mức hỗ trợ chung theo Model + Spec.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:14280-14292 (TblSPL_SalesPolicyMstDetail).
/// </summary>
public class SplSalesPolicyMstDetail : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int SplSalesPolicyMstId { get; set; }

    [JsonIgnore]
    public SplSalesPolicyMst? Policy { get; set; }

    /// <summary>Số chính sách (SPSRCode).</summary>
    [Required, MaxLength(50)]
    public string SPSRCode { get; set; } = "";

    /// <summary>Mã Model xe (ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã Spec xe (SpecCode).</summary>
    [Required, MaxLength(50)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mô tả Spec xe (SpecDescription).</summary>
    [MaxLength(200)]
    public string? SpecDescription { get; set; }

    /// <summary>Mức hỗ trợ VNĐ (AmountSupport).</summary>
    public decimal AmountSupport { get; set; }

    /// <summary>Năm sản xuất áp dụng, phân cách dấu phẩy (YearOfManufacture).</summary>
    [MaxLength(100)]
    public string? YearOfManufacture { get; set; }

    /// <summary>Ghi chú dòng chi tiết (Remark).</summary>
    [MaxLength(300)]
    public string? Remark { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}

/// <summary>
/// Thực thể SPL_SalesPolicyMstDetailDealer — Chi tiết mức hỗ trợ riêng theo từng Đại lý.
/// Port 1:1 từ 2023.3.DMS.Sales: Const.Main.cs:14293-14306 (TblSPL_SalesPolicyMstDetailDealer).
/// </summary>
public class SplSalesPolicyMstDetailDealer : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int SplSalesPolicyMstId { get; set; }

    [JsonIgnore]
    public SplSalesPolicyMst? Policy { get; set; }

    /// <summary>Số chính sách (SPSRCode).</summary>
    [Required, MaxLength(50)]
    public string SPSRCode { get; set; } = "";

    /// <summary>Mã Model xe (ModelCode).</summary>
    [Required, MaxLength(50)]
    public string ModelCode { get; set; } = "";

    /// <summary>Mã Spec xe (SpecCode).</summary>
    [Required, MaxLength(50)]
    public string SpecCode { get; set; } = "";

    /// <summary>Mã đại lý áp dụng (DealerCode).</summary>
    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    /// <summary>Mức hỗ trợ riêng cho đại lý (AmountSupport).</summary>
    public decimal AmountSupport { get; set; }

    /// <summary>Năm sản xuất áp dụng (YearOfManufacture).</summary>
    [MaxLength(100)]
    public string? YearOfManufacture { get; set; }

    /// <summary>Ghi chú (Remark).</summary>
    [MaxLength(300)]
    public string? Remark { get; set; }

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? LogLUBy { get; set; }
}
