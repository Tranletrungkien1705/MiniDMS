namespace MiniDMS.Services;

/// <summary>
/// Ngoại lệ nghiệp vụ mang mã lỗi nguồn chuẩn ErridNDMSSales.* từ 2023.3.DMS.Sales
/// để cả MVC lẫn REST API trả đúng HTTP status code (400/404/409) + errorCode + message.
/// </summary>
public class CarDomainException(string errorCode, string message, int statusCode = 400) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
    public int StatusCode { get; } = statusCode;
}

/// <summary>Kết quả phân trang chung cho các truy vấn Search Car_VIN / Car_Car.</summary>
public record PagedResult<T>(List<T> Items, int TotalCount, int PageIndex, int PageSize)
{
    public int PageCount => PageSize <= 0 ? 1 : (int)Math.Ceiling(TotalCount / (double)PageSize);
}
