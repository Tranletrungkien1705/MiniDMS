using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiniDMS.Services;

namespace MiniDMS.Controllers;

/// <summary>
/// API Tích hợp Thi Online (API.ThiOnline — Sát hạch CSKH &amp; TVBH, Đồng bộ Mst_SalesMan, Cổng API iTest).
/// </summary>
[ApiController]
[Route("api/v1/thi-online")]
[Authorize]
[Produces("application/json")]
public class ApiThiOnlineController(IThiOnlineService svc) : ControllerBase
{
    private string CurrentUser => User.FindFirst(System.Security.Claims.ClaimTypes.Email)?.Value ?? User.FindFirst("email")?.Value ?? User.FindFirst("sub")?.Value ?? User.Identity?.Name ?? User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? "system";

    [HttpGet("overview")]
    public async Task<IActionResult> GetOverview()
        => Ok(await svc.GetOverviewAsync());

    [HttpGet("subjects")]
    public async Task<IActionResult> SearchSubjects([FromQuery] ThiOnlineFilter filter)
        => Ok(await svc.SearchSubjectsAsync(filter));

    [HttpPost("subjects")]
    public async Task<IActionResult> CreateSubject([FromBody] ThiOnlineSubjectUpsertReq req)
        => await ExecAsync(async () => Ok(await svc.CreateSubjectAsync(req, CurrentUser)));

    [HttpPut("subjects/{subjectCode}")]
    public async Task<IActionResult> UpdateSubject(string subjectCode, [FromBody] ThiOnlineSubjectUpsertReq req)
        => await ExecAsync(async () => Ok(await svc.UpdateSubjectAsync(subjectCode, req, CurrentUser)));

    [HttpDelete("subjects/{subjectCode}")]
    public async Task<IActionResult> DeleteSubject(string subjectCode)
        => await ExecAsync(async () => { await svc.DeleteSubjectAsync(subjectCode); return Ok(new { deleted = subjectCode }); });

    [HttpGet("subjects/{subjectCode}/questions")]
    public async Task<IActionResult> GetQuestions(string subjectCode)
        => Ok(await svc.GetQuestionsAsync(subjectCode));

    [HttpPost("subjects/{subjectCode}/questions")]
    public async Task<IActionResult> AddQuestion(string subjectCode, [FromBody] ThiOnlineQuestionCreateReq req)
        => await ExecAsync(async () => Ok(await svc.AddQuestionAsync(subjectCode, req, CurrentUser)));

    [HttpDelete("questions/{id:int}")]
    public async Task<IActionResult> DeleteQuestion(int id)
        => await ExecAsync(async () => { await svc.DeleteQuestionAsync(id); return Ok(new { deleted = id }); });

    [HttpGet("candidates")]
    public async Task<IActionResult> SearchCandidates([FromQuery] ThiOnlineFilter filter)
        => Ok(await svc.SearchCandidatesAsync(filter));

    [HttpPost("candidates/sync-salesman")]
    public async Task<IActionResult> SyncSalesMan([FromBody] SyncSalesManToThiOnlineReq req)
        => await ExecAsync(async () => Ok(await svc.SyncSalesManAsync(req, CurrentUser)));

    [HttpPost("candidates/batch-sync")]
    public async Task<IActionResult> BatchSync()
        => Ok(new { synced = await svc.BatchSyncActiveSalesMenAsync(CurrentUser) });

    [HttpGet("sessions")]
    public async Task<IActionResult> SearchSessions([FromQuery] ThiOnlineFilter filter)
        => Ok(await svc.SearchSessionsAsync(filter));

    [HttpPost("sessions")]
    public async Task<IActionResult> CreateSession([FromBody] CreateExamSessionReq req)
        => await ExecAsync(async () => Ok(await svc.CreateSessionAsync(req, CurrentUser)));

    [HttpGet("attempts")]
    public async Task<IActionResult> SearchAttempts([FromQuery] ThiOnlineFilter filter)
        => Ok(await svc.SearchAttemptsAsync(filter));

    [HttpPost("attempts/start")]
    public async Task<IActionResult> StartExam([FromBody] StartExamReq req)
        => await ExecAsync(async () => Ok(await svc.StartExamAsync(req, CurrentUser)));

    [HttpPost("attempts/{testId}/submit")]
    public async Task<IActionResult> SubmitExam(string testId, [FromBody] SubmitExamReq req)
        => await ExecAsync(async () => Ok(await svc.SubmitExamAsync(testId, req, CurrentUser)));

    [HttpGet("attempts/{testId}/certificate.pdf")]
    public async Task<IActionResult> ExportAttemptCertificatePdf(string testId)
        => await ExecAsync(async () => File(
            await svc.RenderAttemptCertificatePdfAsync(testId),
            "application/pdf",
            $"ChungChi_ThiOnline_{testId}.pdf"));

    [HttpGet("logs")]
    public async Task<IActionResult> SearchLogs([FromQuery] ThiOnlineFilter filter)
        => Ok(await svc.SearchLogsAsync(filter));

    [HttpGet("export.xlsx")]
    public async Task<IActionResult> ExportExcel([FromQuery] ThiOnlineFilter filter)
        => File(
            await svc.ExportExcelAsync(filter),
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            $"MiniDMS_ThiOnline_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");

    [HttpGet("export.pdf")]
    public async Task<IActionResult> ExportPdf([FromQuery] ThiOnlineFilter filter)
        => File(
            await svc.ExportPdfAsync(filter),
            "application/pdf",
            $"MiniDMS_ThiOnline_{DateTime.Now:yyyyMMdd_HHmm}.pdf");

    // ═══════════════════════════════════════════════════════════════════════
    // Cổng tương thích giao thức iTest gốc (Hướng dẫn tích hợp.pdf)
    // Chấp nhận application/x-www-form-urlencoded qua [AllowAnonymous] khi có auth_token hợp lệ hoặc user đã đăng nhập
    // ═══════════════════════════════════════════════════════════════════════

    [AllowAnonymous]
    [HttpPost("itest/createsubj")]
    public async Task<IActionResult> ItestCreateSubj()
    {
        var form = await ReadItestParamsAsync();
        if (!AuthorizedItest(form, out var err)) return err!;
        form.TryGetValue("subj_name", out var name);
        form.TryGetValue("subj_code", out var code);
        var res = await svc.HandleItestCreateSubjAsync(name, code, User.Identity?.Name ?? "itest-api");
        return Content(res, "text/plain; charset=utf-8");
    }

    [AllowAnonymous]
    [HttpPost("itest/importstd")]
    public async Task<IActionResult> ItestImportStd()
    {
        var form = await ReadItestParamsAsync();
        if (!AuthorizedItest(form, out var err)) return err!;
        form.TryGetValue("std_list", out var stdList);
        form.TryGetValue("list_name", out var listName);
        var res = await svc.HandleItestImportStdAsync(stdList, listName, User.Identity?.Name ?? "itest-api");
        return res is string s ? Content(s, "text/plain; charset=utf-8") : Ok(res);
    }

    [AllowAnonymous]
    [HttpPost("itest/updatestd")]
    public async Task<IActionResult> ItestUpdateStd()
    {
        var form = await ReadItestParamsAsync();
        if (!AuthorizedItest(form, out var err)) return err!;
        form.TryGetValue("std_list", out var stdList);
        var res = await svc.HandleItestUpdateStdAsync(stdList, User.Identity?.Name ?? "itest-api");
        return res is string s ? Content(s, "text/plain; charset=utf-8") : Ok(res);
    }

    [AllowAnonymous]
    [HttpPost("itest/deletestd")]
    public async Task<IActionResult> ItestDeleteStd()
    {
        var form = await ReadItestParamsAsync();
        if (!AuthorizedItest(form, out var err)) return err!;
        form.TryGetValue("std_list", out var stdList);
        var res = await svc.HandleItestDeleteStdAsync(stdList, User.Identity?.Name ?? "itest-api");
        return res is string s ? Content(s, "text/plain; charset=utf-8") : Ok(res);
    }

    [AllowAnonymous]
    [HttpPost("itest/chliststd")]
    public async Task<IActionResult> ItestChListStd()
    {
        var form = await ReadItestParamsAsync();
        if (!AuthorizedItest(form, out var err)) return err!;
        form.TryGetValue("std_list", out var stdList);
        form.TryGetValue("list_name", out var listName);
        var res = await svc.HandleItestChListStdAsync(stdList, listName, User.Identity?.Name ?? "itest-api");
        return res is string s ? Content(s, "text/plain; charset=utf-8") : Ok(res);
    }

    [AllowAnonymous]
    [HttpPost("itest/importpbt")]
    public async Task<IActionResult> ItestImportPbt()
    {
        var form = await ReadItestParamsAsync();
        if (!AuthorizedItest(form, out var err)) return err!;
        form.TryGetValue("contestant_list", out var list);
        form.TryGetValue("subj_code", out var subjCode);
        var res = await svc.HandleItestImportPbtAsync(list, subjCode, User.Identity?.Name ?? "itest-api");
        return Content(res, "text/plain; charset=utf-8");
    }

    [AllowAnonymous]
    [HttpPost("itest/testscore")]
    public async Task<IActionResult> ItestTestScore()
    {
        var form = await ReadItestParamsAsync();
        if (!AuthorizedItest(form, out var err)) return err!;
        form.TryGetValue("test_id", out var tid);
        form.TryGetValue("test_gid", out var gid);
        return Ok(await svc.HandleItestTestScoreAsync(tid, gid));
    }

    private async Task<Dictionary<string, string>> ReadItestParamsAsync()
    {
        var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (Request.HasFormContentType)
        {
            var form = await Request.ReadFormAsync();
            foreach (var kv in form) dict[kv.Key] = kv.Value.ToString();
            return dict;
        }
        try
        {
            using var doc = await System.Text.Json.JsonDocument.ParseAsync(Request.Body);
            if (doc.RootElement.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                foreach (var p in doc.RootElement.EnumerateObject())
                    dict[p.Name] = p.Value.ValueKind == System.Text.Json.JsonValueKind.String ? (p.Value.GetString() ?? "") : p.Value.ToString();
            }
        }
        catch (Exception ex) { Console.Error.WriteLine($"[MiniDMS] ApiThiOnlineController malformed body parse: {ex.GetType().Name}"); }
        return dict;
    }

    private bool AuthorizedItest(Dictionary<string, string> p, out IActionResult? errorResult)
    {
        // Class đã [Authorize]; khóa itest/* thêm: user đăng nhập HOẶC auth_token khớp env ITEST_TOKEN (không còn token mặc định).
        if (User.Identity?.IsAuthenticated == true)
        {
            errorResult = null;
            return true;
        }
        if (p.TryGetValue("auth_token", out var token) && ThiOnlineService.ValidateItestToken(token))
        {
            errorResult = null;
            return true;
        }
        errorResult = Content("INVALID_TOKEN", "text/plain; charset=utf-8");
        return false;
    }

    private async Task<IActionResult> ExecAsync(Func<Task<IActionResult>> fn)
    {
        try { return await fn(); }
        catch (CarDomainException ex)
        {
            return StatusCode(ex.StatusCode, new { errorCode = ex.ErrorCode, error = ex.Message });
        }
    }
}
