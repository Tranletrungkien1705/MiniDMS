using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

[Authorize]
public class HomeController : Controller
{
    // Đăng nhập xong (Identity cookie) → phục vụ trực tiếp SPA React tại "/" (không redirect /index.html). Login/authorize giữ nguyên; api/v1 [Authorize] dùng cookie.
    public IActionResult Index([FromServices] IWebHostEnvironment env)
        => PhysicalFile(Path.Combine(env.WebRootPath, "index.html"), "text/html; charset=utf-8");

    public IActionResult AccessDenied() => View();
}

[Authorize]
public class LegacyController(IReportService report) : Controller
{
    public async Task<IActionResult> Index() { var summary = await report.GetDashboardAsync(); return View("~/Views/Home/Index.cshtml", summary); }
}
