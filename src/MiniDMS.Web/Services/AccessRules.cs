using System.Security.Claims;
using MiniDMS.Data;

namespace MiniDMS.Services;

/// <summary>Phân biệt người đã được cấp vai trong hệ thống với tài khoản bên ngoài.</summary>
public static class AccessRules
{
    // Liệt kê vai được phép (vai của MiniDMS và danh mục vai của MiniSSO): vai lạ, "service" hoặc không vai là bên ngoài.
    private static readonly HashSet<string> Known = new([.. DbSeeder.Roles, "SuperAdmin", "SystemTenantAdmin", "NetworkAdmin", "CompanyAdmin",
        "Manager", "Director", "HR", "Accountant", "DropshipManager", "User"], StringComparer.OrdinalIgnoreCase);

    public static bool IsExternal(ClaimsPrincipal user) =>
        user.Claims.Any(c => c.Type == "tenant" && c.Value.Equals("CHUA-GAN", StringComparison.OrdinalIgnoreCase)) // tự đăng ký ở MiniSSO, chưa được gán tổ chức
        || !user.Claims.Where(c => c.Type is "role" or "roles" or ClaimTypes.Role)
            .SelectMany(c => c.Value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)).Any(Known.Contains);
}
