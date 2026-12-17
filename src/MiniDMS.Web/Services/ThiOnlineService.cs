using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using MiniDMS.Controllers;
using MiniDMS.Data;
using MiniDMS.Models.Entities;
using OfficeOpenXml;

namespace MiniDMS.Services;

public class ThiOnlineFilter
{
    public string? KeyWord { get; set; }
    public string? SubjectCode { get; set; }
    public string? DealerCode { get; set; }
    public string? Status { get; set; }
    public string? Operation { get; set; }
    public int? Page { get; set; }
    public int PageIndex { get; set; } = 0;
    public int PageSize { get; set; } = 15;
}

public class ThiOnlineSubjectUpsertReq
{
    public string SubjectCode { get; set; } = "";
    public string SubjectName { get; set; } = "";
    public string? Category { get; set; } = "TVBH";
    public int DurationMinutes { get; set; } = 30;
    public decimal PassScore { get; set; } = 80m;
    public decimal MaxScore { get; set; } = 100m;
    public string? CertificateCode { get; set; }
    public string? Description { get; set; }
    public string? FlagActive { get; set; } = "1";
}

public class ThiOnlineQuestionCreateReq
{
    public string? QuestionCode { get; set; }
    public string QuestionText { get; set; } = "";
    public string OptionA { get; set; } = "";
    public string OptionB { get; set; } = "";
    public string OptionC { get; set; } = "";
    public string OptionD { get; set; } = "";
    public string CorrectOption { get; set; } = "A";
    public decimal Points { get; set; } = 20m;
    public string? Difficulty { get; set; } = "Cơ bản";
}

public class SyncSalesManToThiOnlineReq
{
    public string? SMCode { get; set; }
    public string? IdentityCardNo { get; set; }
    public string? FullName { get; set; }
    public string? PhoneNo { get; set; }
    public string? Email { get; set; }
    public string? DealerCode { get; set; }
    public string? DealerName { get; set; }
    public string? PositionName { get; set; }
    /// <summary>CREATE | INACTIVE | REACTIVATE | UPDATE</summary>
    public string Mode { get; set; } = "CREATE";
    /// <summary>Xác nhận kích hoạt lại khi gặp Rule A2 (đã Inactive ở cùng đại lý).</summary>
    public bool ConfirmReactivate { get; set; } = false;
}

public sealed record SyncSalesManToThiOnlineRes(
    string RuleCode,
    string Operation,
    string Message,
    ThiOnlineCandidate Candidate,
    ThiOnlineSyncLog Log);

public class CreateExamSessionReq
{
    public string? TestGid { get; set; }
    public string SubjectCode { get; set; } = "";
    public string SessionName { get; set; } = "";
    public string? ExamDate { get; set; }
    public string? ShiftNo { get; set; } = "1";
    public string? RoomCode { get; set; } = "P-CSKH-01";
}

public class StartExamReq
{
    public string SubjectCode { get; set; } = "";
    public string SMCode { get; set; } = "";
    public string? TestGid { get; set; }
}

public class ExamAnswerItem
{
    public int QuestionId { get; set; }
    public string SelectedOption { get; set; } = "";
}

public class SubmitExamReq
{
    public List<ExamAnswerItem> Answers { get; set; } = [];
}

public sealed record ExamQuestionPublicDto(
    int Id,
    string QuestionCode,
    string QuestionText,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    decimal Points,
    string Difficulty);

public sealed record StartExamRes(
    ThiOnlineAttempt Attempt,
    ThiOnlineSubject Subject,
    List<ExamQuestionPublicDto> Questions);

public sealed record ExamGradedItem(
    int QuestionId,
    string QuestionCode,
    string QuestionText,
    string SelectedOption,
    string CorrectOption,
    bool IsCorrect,
    decimal EarnedPoints,
    decimal MaxPoints);

public sealed record SubmitExamRes(
    ThiOnlineAttempt Attempt,
    ThiOnlineSubject Subject,
    MstSalesManCertificate? IssuedCertificate,
    List<ExamGradedItem> Breakdown);

public sealed record ThiOnlineOverviewRes(
    DateTime GeneratedAt,
    int TotalSubjects,
    int TotalQuestions,
    int ActiveCandidates,
    int DeletedGroupCandidates,
    int TotalSessions,
    int CompletedAttempts,
    int PassedAttempts,
    decimal PassRatePercent,
    int TotalSyncLogs);

public sealed record ThiOnlineExamItemDto(
    string SubjectCode,
    string SubjectName,
    string Category,
    int DurationMinutes,
    decimal PassScore,
    decimal MaxScore,
    string? CertificateCode,
    int QuestionCount,
    int OpenSessions,
    int TotalAttempts,
    decimal PassRatePercent,
    string FlagActive,
    List<ExamQuestionPublicDto> SampleQuestions);

public sealed record ThiOnlineExamListRes(
    DateTime GeneratedAt,
    int TotalExams,
    List<ThiOnlineExamItemDto> Items);

public sealed record ThiOnlineResultItemDto(
    string TestId,
    string TestGid,
    string SubjectCode,
    string SubjectName,
    string SMCode,
    string FullName,
    string DealerCode,
    string DealerName,
    decimal NumericScore,
    decimal MaxScore,
    string ScoreText,
    string Status,
    bool Passed,
    string? IssuedCertificateNo,
    DateTime StartedAt,
    DateTime? SubmittedAt);

public sealed record ThiOnlineResultListRes(
    DateTime GeneratedAt,
    int TotalCount,
    int PassedCount,
    int FailedCount,
    decimal PassRatePercent,
    int CertificatesIssued,
    int Page,
    int PageSize,
    List<ThiOnlineResultItemDto> Items);

public class IntegrationExamAnswerItem
{
    public int? QuestionId { get; set; }
    public string? QuestionCode { get; set; }
    public string SelectedOption { get; set; } = "";
}

public class IntegrationSubmitExamReq
{
    public string? TestId { get; set; }
    public string? SubjectCode { get; set; }
    public string? SMCode { get; set; }
    public string? TestGid { get; set; }
    public List<IntegrationExamAnswerItem> Answers { get; set; } = [];
}

public interface IThiOnlineService
{
    Task<ThiOnlineOverviewRes> GetOverviewAsync();
    Task<ThiOnlineExamListRes> GetIntegrationExamsAsync(string? category = null, string? keyword = null);
    Task<ThiOnlineResultListRes> GetIntegrationResultsAsync(string? dealerCode = null, string? subjectCode = null, string? smCode = null, bool? passed = null, int page = 1, int pageSize = 20);
    Task<SubmitExamRes> SubmitIntegrationExamAsync(IntegrationSubmitExamReq req, string user);
    Task<PagedResult<ThiOnlineSubject>> SearchSubjectsAsync(ThiOnlineFilter filter);
    Task<ThiOnlineSubject> CreateSubjectAsync(ThiOnlineSubjectUpsertReq req, string user);
    Task<ThiOnlineSubject> UpdateSubjectAsync(string subjectCode, ThiOnlineSubjectUpsertReq req, string user);
    Task DeleteSubjectAsync(string subjectCode);
    Task<List<ThiOnlineQuestion>> GetQuestionsAsync(string subjectCode);
    Task<ThiOnlineQuestion> AddQuestionAsync(string subjectCode, ThiOnlineQuestionCreateReq req, string user);
    Task DeleteQuestionAsync(int questionId);
    Task<PagedResult<ThiOnlineCandidate>> SearchCandidatesAsync(ThiOnlineFilter filter);
    Task<SyncSalesManToThiOnlineRes> SyncSalesManAsync(SyncSalesManToThiOnlineReq req, string user);
    Task<int> BatchSyncActiveSalesMenAsync(string user);
    Task<PagedResult<ThiOnlineExamSession>> SearchSessionsAsync(ThiOnlineFilter filter);
    Task<ThiOnlineExamSession> CreateSessionAsync(CreateExamSessionReq req, string user);
    Task<PagedResult<ThiOnlineAttempt>> SearchAttemptsAsync(ThiOnlineFilter filter);
    Task<StartExamRes> StartExamAsync(StartExamReq req, string user);
    Task<SubmitExamRes> SubmitExamAsync(string testId, SubmitExamReq req, string user);
    Task<byte[]> RenderAttemptCertificatePdfAsync(string testId);
    Task<PagedResult<ThiOnlineSyncLog>> SearchLogsAsync(ThiOnlineFilter filter);

    // 7 iTest Protocol Handlers (Hướng dẫn tích hợp.pdf)
    Task<string> HandleItestCreateSubjAsync(string? subjName, string? subjCode, string actor);
    Task<object> HandleItestImportStdAsync(string? stdListCsv, string? listName, string actor);
    Task<object> HandleItestUpdateStdAsync(string? stdListCsv, string actor);
    Task<object> HandleItestDeleteStdAsync(string? stdListCsv, string actor);
    Task<object> HandleItestChListStdAsync(string? stdListCsv, string? listName, string actor);
    Task<string> HandleItestImportPbtAsync(string? contestantListCsv, string? subjCode, string actor);
    Task<List<Dictionary<string, string>>> HandleItestTestScoreAsync(string? testId, string? testGid);

    Task<byte[]> ExportExcelAsync(ThiOnlineFilter filter);
    Task<byte[]> ExportPdfAsync(ThiOnlineFilter filter);
}

public partial class ThiOnlineService(AppDbContext db) : IThiOnlineService
{
    public const string DeletedGroupName = "Nhóm Xóa";

    static ThiOnlineService() => ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

    [GeneratedRegex(@"^[A-Za-z0-9-]+$")]
    private static partial Regex SubjectCodeRegex();

    public static bool ValidateItestToken(string? token)
    {
        // Không có token mặc định: bắt buộc cấu hình ITEST_TOKEN (hoặc ITEST_AUTH_TOKEN cũ) trong env.
        var expected = Environment.GetEnvironmentVariable("ITEST_TOKEN");
        if (string.IsNullOrWhiteSpace(expected)) expected = Environment.GetEnvironmentVariable("ITEST_AUTH_TOKEN");
        if (string.IsNullOrWhiteSpace(expected) || string.IsNullOrWhiteSpace(token)) return false;
        return System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
            System.Text.Encoding.UTF8.GetBytes(token.Trim()), System.Text.Encoding.UTF8.GetBytes(expected.Trim()));
    }

    private static (int Idx, int Sz) ResolvePaging(ThiOnlineFilter f)
    {
        var sz = f.PageSize <= 0 ? 15 : Math.Min(f.PageSize, 200);
        var idx = f.Page.HasValue && f.Page.Value >= 1 ? f.Page.Value - 1 : Math.Max(0, f.PageIndex);
        return (idx, sz);
    }

    public async Task<ThiOnlineOverviewRes> GetOverviewAsync()
    {
        var subjects = await db.ThiOnlineSubjects.AsNoTracking().CountAsync(x => x.FlagActive == "1");
        var questions = await db.ThiOnlineQuestions.AsNoTracking().CountAsync(x => x.FlagActive == "1");
        var candidates = await db.ThiOnlineCandidates.AsNoTracking().ToListAsync();
        var sessions = await db.ThiOnlineExamSessions.AsNoTracking().CountAsync();
        var attempts = await db.ThiOnlineAttempts.AsNoTracking().ToListAsync();
        var logs = await db.ThiOnlineSyncLogs.AsNoTracking().CountAsync();

        var completed = attempts.Where(a => a.Status is "PASSED" or "FAILED").ToList();
        var passed = completed.Count(a => a.Passed);
        var passRate = completed.Count > 0 ? Math.Round(passed * 100m / completed.Count, 1) : 0m;

        return new ThiOnlineOverviewRes(
            DateTime.UtcNow,
            subjects,
            questions,
            candidates.Count(c => c.Status == "1"),
            candidates.Count(c => c.Status == "0" || c.ListName == DeletedGroupName),
            sessions,
            completed.Count,
            passed,
            passRate,
            logs);
    }

    public async Task<PagedResult<ThiOnlineSubject>> SearchSubjectsAsync(ThiOnlineFilter f)
    {
        var q = db.ThiOnlineSubjects.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.SubjectCode, pat) || EF.Functions.Like(x.SubjectName, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.Status))
            q = q.Where(x => x.FlagActive == f.Status.Trim());

        var (idx, sz) = ResolvePaging(f);
        var total = await q.CountAsync();
        var items = await q.OrderBy(x => x.SubjectCode).Skip(idx * sz).Take(sz).AsNoTracking().ToListAsync();
        return new PagedResult<ThiOnlineSubject>(items, total, idx, sz);
    }

    public async Task<ThiOnlineSubject> CreateSubjectAsync(ThiOnlineSubjectUpsertReq req, string user)
    {
        var code = (req.SubjectCode ?? "").Trim().ToUpperInvariant();
        var name = (req.SubjectName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code) || code.Length > 50 || !SubjectCodeRegex().IsMatch(code))
            throw new CarDomainException("ErrDMS.ThiOnline_InvalidSubjectCode", "Mã môn thi chỉ chứa chữ cái, số, dấu '-' và tối đa 50 ký tự.");
        if (string.IsNullOrWhiteSpace(name) || name.Length > 100)
            throw new CarDomainException("ErrDMS.ThiOnline_InvalidSubjectName", "Tên môn thi không được rỗng và tối đa 100 ký tự.");
        if (await db.ThiOnlineSubjects.AsNoTracking().AnyAsync(x => x.SubjectCode == code))
            throw new CarDomainException("ErrDMS.ThiOnline_SubjectExist", $"Môn thi '{code}' đã tồn tại.", 409);

        var entity = new ThiOnlineSubject
        {
            SubjectCode = code,
            SubjectName = name,
            Category = string.IsNullOrWhiteSpace(req.Category) ? "TVBH" : req.Category.Trim(),
            DurationMinutes = Math.Clamp(req.DurationMinutes, 5, 180),
            PassScore = req.PassScore <= 0 ? 80m : req.PassScore,
            MaxScore = req.MaxScore <= 0 ? 100m : req.MaxScore,
            CertificateCode = string.IsNullOrWhiteSpace(req.CertificateCode) ? $"CC-{code}" : req.CertificateCode.Trim().ToUpperInvariant(),
            Description = req.Description?.Trim(),
            FlagActive = string.IsNullOrWhiteSpace(req.FlagActive) ? "1" : req.FlagActive.Trim(),
            CreatedDate = DateTime.UtcNow,
            CreatedBy = user,
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = user
        };
        db.ThiOnlineSubjects.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<ThiOnlineSubject> UpdateSubjectAsync(string subjectCode, ThiOnlineSubjectUpsertReq req, string user)
    {
        var code = (subjectCode ?? "").Trim().ToUpperInvariant();
        var entity = await db.ThiOnlineSubjects.FirstOrDefaultAsync(x => x.SubjectCode == code)
            ?? throw new CarDomainException("ErrDMS.ThiOnline_SubjectNotFound", $"Không tìm thấy môn thi '{code}'.", 404);
        if (!string.IsNullOrWhiteSpace(req.SubjectName))
        {
            if (req.SubjectName.Trim().Length > 100)
                throw new CarDomainException("ErrDMS.ThiOnline_InvalidSubjectName", "Tên môn thi tối đa 100 ký tự.");
            entity.SubjectName = req.SubjectName.Trim();
        }
        if (!string.IsNullOrWhiteSpace(req.Category)) entity.Category = req.Category.Trim();
        if (req.DurationMinutes >= 5) entity.DurationMinutes = Math.Min(req.DurationMinutes, 180);
        if (req.PassScore > 0) entity.PassScore = req.PassScore;
        if (req.MaxScore > 0) entity.MaxScore = req.MaxScore;
        if (req.CertificateCode is not null) entity.CertificateCode = req.CertificateCode.Trim().ToUpperInvariant();
        if (req.Description is not null) entity.Description = req.Description.Trim();
        if (!string.IsNullOrWhiteSpace(req.FlagActive)) entity.FlagActive = req.FlagActive.Trim();
        entity.LogLUDateTime = DateTime.UtcNow;
        entity.LogLUBy = user;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task DeleteSubjectAsync(string subjectCode)
    {
        var code = (subjectCode ?? "").Trim().ToUpperInvariant();
        var entity = await db.ThiOnlineSubjects.FirstOrDefaultAsync(x => x.SubjectCode == code)
            ?? throw new CarDomainException("ErrDMS.ThiOnline_SubjectNotFound", $"Không tìm thấy môn thi '{code}'.", 404);
        db.ThiOnlineSubjects.Remove(entity);
        await db.SaveChangesAsync();
    }

    public async Task<List<ThiOnlineQuestion>> GetQuestionsAsync(string subjectCode)
    {
        var code = (subjectCode ?? "").Trim().ToUpperInvariant();
        return await db.ThiOnlineQuestions.AsNoTracking()
            .Where(x => x.SubjectCode == code && x.FlagActive == "1")
            .OrderBy(x => x.QuestionCode)
            .ToListAsync();
    }

    public async Task<ThiOnlineQuestion> AddQuestionAsync(string subjectCode, ThiOnlineQuestionCreateReq req, string user)
    {
        var code = (subjectCode ?? "").Trim().ToUpperInvariant();
        var subj = await db.ThiOnlineSubjects.FirstOrDefaultAsync(x => x.SubjectCode == code)
            ?? throw new CarDomainException("ErrDMS.ThiOnline_SubjectNotFound", $"Không tìm thấy môn thi '{code}'.", 404);
        if (string.IsNullOrWhiteSpace(req.QuestionText))
            throw new CarDomainException("ErrDMS.ThiOnline_InvalidQuestion", "Nội dung câu hỏi không được rỗng.");

        var correct = (req.CorrectOption ?? "A").Trim().ToUpperInvariant();
        if (correct is not ("A" or "B" or "C" or "D")) correct = "A";

        var existingCount = await db.ThiOnlineQuestions.CountAsync(x => x.SubjectCode == code);
        var qCode = string.IsNullOrWhiteSpace(req.QuestionCode) ? $"{code}-Q{existingCount + 1:D2}" : req.QuestionCode.Trim().ToUpperInvariant();

        var q = new ThiOnlineQuestion
        {
            ThiOnlineSubjectId = subj.Id,
            SubjectCode = code,
            QuestionCode = qCode,
            QuestionText = req.QuestionText.Trim(),
            OptionA = req.OptionA.Trim(),
            OptionB = req.OptionB.Trim(),
            OptionC = req.OptionC.Trim(),
            OptionD = req.OptionD.Trim(),
            CorrectOption = correct,
            Points = req.Points <= 0 ? 20m : req.Points,
            Difficulty = string.IsNullOrWhiteSpace(req.Difficulty) ? "Cơ bản" : req.Difficulty.Trim(),
            FlagActive = "1"
        };
        db.ThiOnlineQuestions.Add(q);
        await db.SaveChangesAsync();
        return q;
    }

    public async Task DeleteQuestionAsync(int questionId)
    {
        var q = await db.ThiOnlineQuestions.FirstOrDefaultAsync(x => x.Id == questionId)
            ?? throw new CarDomainException("ErrDMS.ThiOnline_QuestionNotFound", $"Không tìm thấy câu hỏi #{questionId}.", 404);
        db.ThiOnlineQuestions.Remove(q);
        await db.SaveChangesAsync();
    }

    public async Task<PagedResult<ThiOnlineCandidate>> SearchCandidatesAsync(ThiOnlineFilter f)
    {
        var q = db.ThiOnlineCandidates.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.SMCode, pat)
                || EF.Functions.Like(x.FullName, pat)
                || EF.Functions.Like(x.IdentityCardNo, pat)
                || EF.Functions.Like(x.ListName, pat));
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => EF.Functions.Like(x.DealerCode, $"%{dc}%"));
        }
        if (!string.IsNullOrWhiteSpace(f.Status))
            q = q.Where(x => x.Status == f.Status.Trim());

        var (idx, sz) = ResolvePaging(f);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.LastSyncedAt).ThenBy(x => x.SMCode)
            .Skip(idx * sz).Take(sz).AsNoTracking().ToListAsync();
        return new PagedResult<ThiOnlineCandidate>(items, total, idx, sz);
    }

    /// <summary>
    /// Thực thi đầy đủ bộ luật đồng bộ 1 chiều DMS -&gt; ThiOnline (TichHopHeThong.ThiOnline.xlsx: A1-A4, B1, C1-C2).
    /// </summary>
    public async Task<SyncSalesManToThiOnlineRes> SyncSalesManAsync(SyncSalesManToThiOnlineReq req, string user)
    {
        MstSalesMan? sm = null;
        if (!string.IsNullOrWhiteSpace(req.SMCode))
            sm = await db.MstSalesMen.AsNoTracking().FirstOrDefaultAsync(x => EF.Functions.Like(x.SMCode, req.SMCode.Trim()));

        var smCode = (req.SMCode ?? sm?.SMCode ?? "").Trim().ToUpperInvariant();
        var cccd = (req.IdentityCardNo ?? sm?.IdentityCardNo ?? "").Trim();
        var dealerCode = (req.DealerCode ?? sm?.DealerCode ?? "").Trim().ToUpperInvariant();
        var dealerObj = !string.IsNullOrWhiteSpace(dealerCode)
            ? await db.MstDealers.AsNoTracking().FirstOrDefaultAsync(d => d.DealerCode == dealerCode)
            : null;
        var dealerName = req.DealerName ?? sm?.DealerName ?? dealerObj?.DealerName ?? dealerCode;
        var fullName = req.FullName ?? sm?.SMName ?? "";
        var phone = req.PhoneNo ?? sm?.SMPhoneNo ?? "";
        var email = req.Email ?? sm?.SMEmail ?? "";
        var pos = req.PositionName ?? sm?.SMTypeName ?? sm?.SMType ?? "Tư vấn bán hàng";
        var mode = (req.Mode ?? "CREATE").Trim().ToUpperInvariant();

        if (string.IsNullOrWhiteSpace(smCode) || string.IsNullOrWhiteSpace(cccd))
            throw new CarDomainException("ErrDMS.ThiOnline_InvalidCandidate", "Cần cung cấp Mã nhân viên (SMCode) và Số CMND/CCCD.");

        var byCccd = await db.ThiOnlineCandidates
            .Where(x => EF.Functions.Like(x.IdentityCardNo, cccd))
            .OrderByDescending(x => x.LastSyncedAt)
            .ToListAsync();
        var byCode = await db.ThiOnlineCandidates.FirstOrDefaultAsync(x => x.SMCode == smCode);
        var now = DateTime.UtcNow;

        if (mode == "INACTIVE")
        {
            var target = byCode ?? byCccd.FirstOrDefault();
            if (target == null)
            {
                target = new ThiOnlineCandidate
                {
                    SMCode = smCode,
                    SMHyundaiCode = sm?.SMHyundaiCode,
                    IdentityCardNo = cccd,
                    FullName = string.IsNullOrWhiteSpace(fullName) ? smCode : fullName,
                    DateOfBirth = sm?.SMDateOfBirth?.ToString("dd/MM/yyyy"),
                    Gender = sm?.SMGender == "0" ? "Nữ" : "Nam",
                    ProvinceName = sm?.ProvinceName ?? "",
                    PhoneNo = phone,
                    Email = email,
                    DealerCode = dealerCode,
                    DealerName = dealerName,
                    PositionName = pos
                };
                db.ThiOnlineCandidates.Add(target);
            }

            // Luật B1: Không xóa hẳn tài khoản iTest, gọi chliststd chuyển sang "Nhóm Xóa" và Status = 0
            target.Status = "0";
            target.ListName = DeletedGroupName;
            target.LastSyncAction = "chliststd";
            target.LastSyncResult = "CHLIST_NHOM_XOA_OK";
            target.LastSyncedAt = now;
            target.SyncedBy = user;

            var logB = new ThiOnlineSyncLog
            {
                Operation = "/api/chliststd",
                RuleCode = "RuleB1_MoveToNhomXoa",
                SMCode = smCode,
                IdentityCardNo = cccd,
                DealerCode = dealerCode,
                ResponseStatus = "SUCCESS",
                Message = $"Chuyển thí sinh '{target.FullName}' ({smCode}) về nhóm '{DeletedGroupName}' (Status=0).",
                PayloadSummary = $"std_list={smCode}, list_name={DeletedGroupName}",
                TriggeredBy = user,
                SyncedAt = now
            };
            db.ThiOnlineSyncLogs.Add(logB);
            await db.SaveChangesAsync();
            return new SyncSalesManToThiOnlineRes(logB.RuleCode, logB.Operation, logB.Message!, target, logB);
        }

        if (mode == "REACTIVATE")
        {
            var activeOther = byCccd.FirstOrDefault(x => x.Status == "1" && !string.Equals(x.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase));
            if (activeOther != null)
            {
                db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
                {
                    Operation = "/api/chliststd",
                    RuleCode = "RuleC1_BlockedActiveOtherDealer",
                    SMCode = smCode,
                    IdentityCardNo = cccd,
                    DealerCode = dealerCode,
                    ResponseStatus = "BLOCKED",
                    Message = $"Chặn kích hoạt lại: CCCD '{cccd}' đang hoạt động tại đại lý '{activeOther.DealerCode}'.",
                    TriggeredBy = user,
                    SyncedAt = now
                });
                await db.SaveChangesAsync();
                throw new CarDomainException("ErrDMS.ThiOnline_RuleC1_ActiveInOtherDealer",
                    $"Nhân viên CCCD '{cccd}' đang Active tại đại lý '{activeOther.DealerCode}'. Phải InActive ở đại lý cũ trước khi kích hoạt lại.", 409);
            }

            var target = byCode ?? byCccd.FirstOrDefault() ?? throw new CarDomainException("ErrDMS.ThiOnline_CandidateNotFound", $"Không tìm thấy thí sinh '{smCode}' để kích hoạt lại.", 404);
            target.Status = "1";
            target.DealerCode = dealerCode;
            target.DealerName = dealerName;
            target.ListName = dealerName;
            target.LastSyncAction = "chliststd";
            target.LastSyncResult = "REACTIVATE_CHLIST_OK";
            target.LastSyncedAt = now;
            target.SyncedBy = user;

            var logC2 = new ThiOnlineSyncLog
            {
                Operation = "/api/chliststd",
                RuleCode = "RuleC2_ReactivateAllowed",
                SMCode = smCode,
                IdentityCardNo = cccd,
                DealerCode = dealerCode,
                ResponseStatus = "SUCCESS",
                Message = $"Kích hoạt lại & chuyển thí sinh '{target.FullName}' vào nhóm đại lý '{dealerName}'.",
                PayloadSummary = $"std_list={smCode}, list_name={dealerName}",
                TriggeredBy = user,
                SyncedAt = now
            };
            db.ThiOnlineSyncLogs.Add(logC2);
            await db.SaveChangesAsync();
            return new SyncSalesManToThiOnlineRes(logC2.RuleCode, logC2.Operation, logC2.Message!, target, logC2);
        }

        // Mode CREATE / UPDATE (Áp dụng Luật A1 -> A4)
        var activeOtherCreate = byCccd.FirstOrDefault(x => x.Status == "1" && !string.Equals(x.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase));
        if (activeOtherCreate != null)
        {
            db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
            {
                Operation = "/api/importstd",
                RuleCode = "RuleA4_BlockedActiveOtherDealer",
                SMCode = smCode,
                IdentityCardNo = cccd,
                DealerCode = dealerCode,
                ResponseStatus = "BLOCKED",
                Message = $"Chặn tạo mới (A4): CCCD '{cccd}' đang làm việc Active tại đại lý '{activeOtherCreate.DealerCode}'.",
                TriggeredBy = user,
                SyncedAt = now
            });
            await db.SaveChangesAsync();
            throw new CarDomainException("ErrDMS.ThiOnline_RuleA4_ActiveInOtherDealer",
                $"Nhân viên CCCD '{cccd}' đang làm việc ở đại lý '{activeOtherCreate.DealerCode}'. Phải InActive từ đại lý cũ mới được thêm mới.", 409);
        }

        var inactiveSame = byCccd.FirstOrDefault(x => x.Status == "0" && string.Equals(x.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase));
        if (inactiveSame != null && mode == "CREATE" && !req.ConfirmReactivate)
        {
            db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
            {
                Operation = "/api/importstd",
                RuleCode = "RuleA2_RequireReactivate",
                SMCode = smCode,
                IdentityCardNo = cccd,
                DealerCode = dealerCode,
                ResponseStatus = "BLOCKED",
                Message = $"Luật A2: CCCD '{cccd}' đã tồn tại ở '{dealerCode}' trạng thái InActive — không tạo trùng, cần kích hoạt lại & chuyển nhóm.",
                TriggeredBy = user,
                SyncedAt = now
            });
            await db.SaveChangesAsync();
            throw new CarDomainException("ErrDMS.ThiOnline_RuleA2_ReactivateRequired",
                $"Nhân viên '{inactiveSame.FullName}' đã tồn tại ở đại lý '{dealerCode}' ở trạng thái Ngừng hoạt động. Vui lòng kích hoạt lại (chuyển nhóm từ '{DeletedGroupName}').", 409);
        }

        var inactiveOther = byCccd.FirstOrDefault(x => x.Status == "0" && !string.Equals(x.DealerCode, dealerCode, StringComparison.OrdinalIgnoreCase));
        string ruleCode;
        string apiOp;
        string msg;
        ThiOnlineCandidate entity;

        if (inactiveSame != null)
        {
            entity = inactiveSame;
            ruleCode = "RuleA2_ReactivateSameDealer";
            apiOp = "/api/chliststd";
            msg = $"Kích hoạt lại thí sinh '{entity.FullName}' (cùng đại lý {dealerCode}) và chuyển từ '{DeletedGroupName}' sang '{dealerName}'.";
        }
        else if (inactiveOther != null)
        {
            entity = inactiveOther;
            ruleCode = "RuleA3_TransferInactiveOtherDealer";
            apiOp = "/api/chliststd";
            msg = $"Điều chuyển thí sinh '{entity.FullName}' (từ trạng thái InActive đại lý cũ {inactiveOther.DealerCode}) sang nhóm đại lý '{dealerName}'.";
        }
        else if (byCode != null)
        {
            entity = byCode;
            ruleCode = "RuleUpdate_UpdateStd";
            apiOp = "/api/updatestd";
            msg = $"Cập nhật hồ sơ thí sinh '{fullName}' ({smCode}) trên hệ thống ThiOnline.";
        }
        else
        {
            entity = new ThiOnlineCandidate
            {
                SMCode = smCode,
                SMHyundaiCode = sm?.SMHyundaiCode,
                IdentityCardNo = cccd
            };
            db.ThiOnlineCandidates.Add(entity);
            ruleCode = "RuleA1_CreateNew";
            apiOp = "/api/importstd";
            msg = $"Đồng bộ tạo mới thí sinh '{fullName}' ({smCode}) vào nhóm '{dealerName}' qua {apiOp}.";
        }

        entity.SMHyundaiCode = sm?.SMHyundaiCode ?? entity.SMHyundaiCode;
        entity.FullName = string.IsNullOrWhiteSpace(fullName) ? entity.FullName : fullName.Trim();
        entity.DateOfBirth = sm?.SMDateOfBirth?.ToString("dd/MM/yyyy") ?? entity.DateOfBirth ?? "01/01/1995";
        entity.Gender = sm?.SMGender == "0" ? "Nữ" : (entity.Gender ?? "Nam");
        entity.ProvinceName = sm?.ProvinceName ?? entity.ProvinceName ?? "Hà Nội";
        entity.PhoneNo = string.IsNullOrWhiteSpace(phone) ? entity.PhoneNo : phone.Trim();
        entity.Email = string.IsNullOrWhiteSpace(email) ? entity.Email : email.Trim();
        entity.DealerCode = dealerCode;
        entity.DealerName = dealerName;
        entity.PositionName = pos;
        entity.ListName = dealerName;
        entity.Status = "1";
        entity.LastSyncAction = apiOp.Replace("/api/", "");
        entity.LastSyncResult = "SUCCESS";
        entity.LastSyncedAt = now;
        entity.SyncedBy = user;

        var log = new ThiOnlineSyncLog
        {
            Operation = apiOp,
            RuleCode = ruleCode,
            SMCode = entity.SMCode,
            IdentityCardNo = entity.IdentityCardNo,
            DealerCode = entity.DealerCode,
            ResponseStatus = "SUCCESS",
            Message = msg,
            PayloadSummary = $"{entity.SMCode},{entity.FullName},{entity.DateOfBirth},{entity.Gender},{entity.ProvinceName},{entity.PhoneNo},{entity.Email},{entity.DealerName}",
            TriggeredBy = user,
            SyncedAt = now
        };
        db.ThiOnlineSyncLogs.Add(log);
        await db.SaveChangesAsync();
        return new SyncSalesManToThiOnlineRes(ruleCode, apiOp, msg, entity, log);
    }

    public async Task<int> BatchSyncActiveSalesMenAsync(string user)
    {
        var salesmen = await db.MstSalesMen.AsNoTracking().OrderBy(x => x.SMCode).ToListAsync();
        var dealers = await db.MstDealers.AsNoTracking().ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);
        var now = DateTime.UtcNow;
        var count = 0;

        foreach (var sm in salesmen)
        {
            var dName = !string.IsNullOrWhiteSpace(sm.DealerName)
                ? sm.DealerName!
                : (dealers.TryGetValue(sm.DealerCode, out var dn) ? dn : sm.DealerCode);
            var active = sm.FlagActive == "1" && sm.SMStatus != MstSalesManConst.Status.NghiViec;
            var cand = await db.ThiOnlineCandidates.FirstOrDefaultAsync(x => x.SMCode == sm.SMCode);
            if (cand == null)
            {
                cand = new ThiOnlineCandidate { SMCode = sm.SMCode, IdentityCardNo = sm.IdentityCardNo };
                db.ThiOnlineCandidates.Add(cand);
            }
            cand.SMHyundaiCode = sm.SMHyundaiCode;
            cand.IdentityCardNo = sm.IdentityCardNo;
            cand.FullName = sm.SMName;
            cand.DateOfBirth = sm.SMDateOfBirth?.ToString("dd/MM/yyyy") ?? "01/01/1995";
            cand.Gender = sm.SMGender == "0" ? "Nữ" : "Nam";
            cand.ProvinceName = sm.ProvinceName ?? "Hà Nội";
            cand.PhoneNo = sm.SMPhoneNo;
            cand.Email = sm.SMEmail;
            cand.DealerCode = sm.DealerCode;
            cand.DealerName = dName;
            cand.PositionName = sm.SMTypeName ?? sm.SMType;
            cand.Status = active ? "1" : "0";
            cand.ListName = active ? dName : DeletedGroupName;
            cand.LastSyncAction = active ? "importstd" : "chliststd";
            cand.LastSyncResult = "BATCH_SYNC_OK";
            cand.LastSyncedAt = now;
            cand.SyncedBy = user;
            count++;
        }

        db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
        {
            Operation = "BatchSync_MstSalesMan",
            RuleCode = "BatchSync_A1_B1",
            ResponseStatus = "SUCCESS",
            Message = $"Đồng bộ hàng loạt {count} nhân sự từ Mst_SalesMan sang hệ thống ThiOnline.",
            TriggeredBy = user,
            SyncedAt = now
        });
        await db.SaveChangesAsync();
        return count;
    }

    public async Task<PagedResult<ThiOnlineExamSession>> SearchSessionsAsync(ThiOnlineFilter f)
    {
        var q = db.ThiOnlineExamSessions.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.SubjectCode))
        {
            var sc = f.SubjectCode.Trim().ToUpperInvariant();
            q = q.Where(x => x.SubjectCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TestGid, pat) || EF.Functions.Like(x.SessionName, pat));
        }

        var (idx, sz) = ResolvePaging(f);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.CreatedDate).Skip(idx * sz).Take(sz).AsNoTracking().ToListAsync();
        return new PagedResult<ThiOnlineExamSession>(items, total, idx, sz);
    }

    public async Task<ThiOnlineExamSession> CreateSessionAsync(CreateExamSessionReq req, string user)
    {
        var subjCode = (req.SubjectCode ?? "").Trim().ToUpperInvariant();
        if (!await db.ThiOnlineSubjects.AsNoTracking().AnyAsync(x => x.SubjectCode == subjCode))
            throw new CarDomainException("ErrDMS.ThiOnline_SubjectNotFound", $"Không tìm thấy môn thi '{subjCode}'.", 404);

        var gid = string.IsNullOrWhiteSpace(req.TestGid)
            ? $"S{DateTime.UtcNow:yyMMddHHmmss}"
            : req.TestGid.Trim().ToUpperInvariant();
        if (gid.Length > 16) gid = gid[..16];

        if (await db.ThiOnlineExamSessions.AsNoTracking().AnyAsync(x => x.TestGid == gid))
            throw new CarDomainException("ErrDMS.ThiOnline_SessionExist", $"Mã ca thi TestGid '{gid}' đã tồn tại.", 409);

        var session = new ThiOnlineExamSession
        {
            TestGid = gid,
            SubjectCode = subjCode,
            SessionName = string.IsNullOrWhiteSpace(req.SessionName) ? $"Đợt thi {subjCode}" : req.SessionName.Trim(),
            ExamDate = string.IsNullOrWhiteSpace(req.ExamDate) ? DateTime.Today.ToString("dd/MM/yyyy") : req.ExamDate.Trim(),
            ShiftNo = string.IsNullOrWhiteSpace(req.ShiftNo) ? "1" : req.ShiftNo.Trim(),
            RoomCode = string.IsNullOrWhiteSpace(req.RoomCode) ? "P-CSKH-01" : req.RoomCode.Trim(),
            OwnerApiUser = user,
            Status = "OPEN",
            CreatedDate = DateTime.UtcNow,
            CreatedBy = user
        };
        db.ThiOnlineExamSessions.Add(session);
        db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
        {
            Operation = "/api/importpbt",
            RuleCode = "ImportPBT",
            ResponseStatus = "SUCCESS",
            Message = $"Mở đợt thi '{session.SessionName}' ({gid}) cho môn {subjCode}.",
            TriggeredBy = user,
            SyncedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
        return session;
    }

    public async Task<PagedResult<ThiOnlineAttempt>> SearchAttemptsAsync(ThiOnlineFilter f)
    {
        var q = db.ThiOnlineAttempts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.SubjectCode))
        {
            var sc = f.SubjectCode.Trim().ToUpperInvariant();
            q = q.Where(x => x.SubjectCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(f.DealerCode))
        {
            var dc = f.DealerCode.Trim();
            q = q.Where(x => x.DealerCode != null && EF.Functions.Like(x.DealerCode, $"%{dc}%"));
        }
        if (!string.IsNullOrWhiteSpace(f.Status))
        {
            var st = f.Status.Trim().ToUpperInvariant();
            q = q.Where(x => x.Status == st);
        }
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.TestId, pat)
                || EF.Functions.Like(x.SMCode, pat)
                || (x.FullName != null && EF.Functions.Like(x.FullName, pat)));
        }

        var (idx, sz) = ResolvePaging(f);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.StartedAt).Skip(idx * sz).Take(sz).AsNoTracking().ToListAsync();
        return new PagedResult<ThiOnlineAttempt>(items, total, idx, sz);
    }

    public async Task<StartExamRes> StartExamAsync(StartExamReq req, string user)
    {
        var subjCode = (req.SubjectCode ?? "").Trim().ToUpperInvariant();
        var smCode = (req.SMCode ?? "").Trim().ToUpperInvariant();
        var subject = await db.ThiOnlineSubjects.AsNoTracking().FirstOrDefaultAsync(x => x.SubjectCode == subjCode)
            ?? throw new CarDomainException("ErrDMS.ThiOnline_SubjectNotFound", $"Không tìm thấy môn thi '{subjCode}'.", 404);

        var candidate = await db.ThiOnlineCandidates.AsNoTracking().FirstOrDefaultAsync(x => x.SMCode == smCode);
        var sm = candidate == null
            ? await db.MstSalesMen.AsNoTracking().FirstOrDefaultAsync(x => EF.Functions.Like(x.SMCode, smCode))
            : null;
        if (candidate == null && sm == null)
            throw new CarDomainException("ErrDMS.ThiOnline_CandidateNotFound", $"Không tìm thấy thí sinh/nhân viên '{smCode}'.", 404);
        if (candidate != null && candidate.Status == "0")
            throw new CarDomainException("ErrDMS.ThiOnline_CandidateInactive", $"Thí sinh '{smCode}' đang ở '{DeletedGroupName}' (ngừng hoạt động), không thể dự thi.");

        var questions = await db.ThiOnlineQuestions.AsNoTracking()
            .Where(x => x.SubjectCode == subjCode && x.FlagActive == "1")
            .OrderBy(x => x.QuestionCode)
            .ToListAsync();
        if (questions.Count == 0)
            throw new CarDomainException("ErrDMS.ThiOnline_NoQuestions", $"Môn thi '{subjCode}' chưa có ngân hàng câu hỏi.");

        var gid = string.IsNullOrWhiteSpace(req.TestGid)
            ? (await db.ThiOnlineExamSessions.AsNoTracking().Where(s => s.SubjectCode == subjCode).Select(s => s.TestGid).FirstOrDefaultAsync() ?? $"{subjCode}-2026")
            : req.TestGid.Trim().ToUpperInvariant();
        if (gid.Length > 16) gid = gid[..16];

        var testId = $"T{DateTime.UtcNow:yyMMddHHmmss}{Random.Shared.Next(10, 99)}";
        if (testId.Length > 16) testId = testId[..16];

        var attempt = new ThiOnlineAttempt
        {
            TestId = testId,
            TestGid = gid,
            SubjectCode = subjCode,
            SMCode = smCode,
            FullName = candidate?.FullName ?? sm?.SMName ?? smCode,
            DealerCode = candidate?.DealerCode ?? sm?.DealerCode ?? "",
            SeatNo = Random.Shared.Next(1, 50).ToString("D2"),
            ScoreText = "-",
            Pscores = "-",
            MaxScore = subject.MaxScore,
            Status = "IN_PROGRESS",
            Passed = false,
            StartedAt = DateTime.UtcNow
        };
        db.ThiOnlineAttempts.Add(attempt);
        await db.SaveChangesAsync();

        var pubQuestions = questions.Select(q => new ExamQuestionPublicDto(
            q.Id, q.QuestionCode, q.QuestionText, q.OptionA, q.OptionB, q.OptionC, q.OptionD, q.Points, q.Difficulty)).ToList();
        return new StartExamRes(attempt, subject, pubQuestions);
    }

    public async Task<SubmitExamRes> SubmitExamAsync(string testId, SubmitExamReq req, string user)
    {
        var tid = (testId ?? "").Trim();
        var attempt = await db.ThiOnlineAttempts.FirstOrDefaultAsync(x => x.TestId == tid)
            ?? throw new CarDomainException("ErrDMS.ThiOnline_AttemptNotFound", $"Không tìm thấy bài thi '{tid}'.", 404);
        var subject = await db.ThiOnlineSubjects.AsNoTracking().FirstOrDefaultAsync(x => x.SubjectCode == attempt.SubjectCode)
            ?? throw new CarDomainException("ErrDMS.ThiOnline_SubjectNotFound", $"Không tìm thấy môn thi '{attempt.SubjectCode}'.", 404);

        var questions = await db.ThiOnlineQuestions.AsNoTracking()
            .Where(x => x.SubjectCode == attempt.SubjectCode && x.FlagActive == "1")
            .OrderBy(x => x.QuestionCode)
            .ToListAsync();

        var answerLookup = (req.Answers ?? [])
            .GroupBy(a => a.QuestionId)
            .ToDictionary(g => g.Key, g => (g.Last().SelectedOption ?? "").Trim().ToUpperInvariant());

        decimal rawEarned = 0m;
        decimal rawMax = questions.Sum(q => q.Points);
        if (rawMax <= 0m) rawMax = questions.Count;

        var breakdown = new List<ExamGradedItem>();
        foreach (var q in questions)
        {
            answerLookup.TryGetValue(q.Id, out var chosen);
            chosen ??= "";
            var ok = string.Equals(chosen, q.CorrectOption, StringComparison.OrdinalIgnoreCase);
            var earned = ok ? q.Points : 0m;
            rawEarned += earned;
            breakdown.Add(new ExamGradedItem(q.Id, q.QuestionCode, q.QuestionText, chosen, q.CorrectOption, ok, earned, q.Points));
        }

        var scaledScore = rawMax > 0m ? Math.Round(rawEarned * subject.MaxScore / rawMax, 1) : 0m;
        var passed = scaledScore >= subject.PassScore;
        var now = DateTime.UtcNow;

        attempt.NumericScore = scaledScore;
        attempt.MaxScore = subject.MaxScore;
        attempt.ScoreText = scaledScore % 1m == 0m ? scaledScore.ToString("0") : scaledScore.ToString("0.0");
        attempt.Pscores = $"{breakdown.Count(b => b.IsCorrect)}/{questions.Count},{rawEarned:0}/{rawMax:0}";
        attempt.Passed = passed;
        attempt.Status = passed ? "PASSED" : "FAILED";
        attempt.SubmittedAt = now;
        attempt.AnswersJson = JsonSerializer.Serialize(req.Answers ?? []);

        MstSalesManCertificate? issuedCert = null;
        if (passed)
        {
            var sm = await db.MstSalesMen.Include(x => x.Certificates)
                .FirstOrDefaultAsync(x => EF.Functions.Like(x.SMCode, attempt.SMCode));
            var certNo = $"CERT-OL-{attempt.SubjectCode}-{now:yyMMdd}-{attempt.TestId}";
            if (certNo.Length > 50) certNo = certNo[..50];

            var existingCert = await db.MstSalesManCertificates.FirstOrDefaultAsync(c => c.SMCerNo == certNo);
            if (existingCert == null)
            {
                existingCert = new MstSalesManCertificate
                {
                    MstSalesManId = sm?.Id,
                    SMCerNo = certNo,
                    SMCode = attempt.SMCode,
                    SMHyundaiCode = sm?.SMHyundaiCode ?? attempt.SMCode,
                    SMName = attempt.FullName ?? sm?.SMName ?? attempt.SMCode,
                    DepartmentCode = sm?.DepartmentCode ?? "KD",
                    SMType = sm?.SMType ?? MstSalesManConst.SalesManType.TVBH,
                    DealerCode = attempt.DealerCode ?? sm?.DealerCode ?? "DL001",
                    CertificateCode = subject.CertificateCode ?? $"CC-{subject.SubjectCode}",
                    CertificateName = $"Chứng chỉ Sát hạch {subject.SubjectName} ({attempt.ScoreText}/{subject.MaxScore:0})",
                    EffStartCertificate = DateTime.Today,
                    EffEndCertificate = DateTime.Today.AddYears(2),
                    Remark = $"Cấp tự động từ ThiOnline TestId={attempt.TestId}",
                    CreateDateTime = now,
                    CreateBy = user,
                    UpdateDateTime = now,
                    UpdateBy = user,
                    LogLUDateTime = now,
                    LogLUBy = user
                };
                db.MstSalesManCertificates.Add(existingCert);
                if (sm != null)
                {
                    // EF Core relationship fixup may have already added existingCert to sm.Certificates
                    sm.Total_Certificate = sm.Certificates.Any(c => c.SMCerNo == certNo)
                        ? sm.Certificates.Count
                        : sm.Certificates.Count + 1;
                    sm.LogLUDateTime = now;
                    sm.LogLUBy = user;
                }
            }
            issuedCert = existingCert;
            attempt.IssuedCertificateNo = certNo;
        }

        db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
        {
            Operation = "/api/testscore",
            RuleCode = passed ? "ExamPassed_IssueCert" : "ExamSubmitted_Failed",
            SMCode = attempt.SMCode,
            DealerCode = attempt.DealerCode,
            ResponseStatus = "SUCCESS",
            Message = $"Chấm bài {attempt.TestId} ({attempt.SMCode}): {attempt.ScoreText}/{subject.MaxScore:0} ({attempt.Status})"
                + (issuedCert != null ? $" — Cấp chứng chỉ {issuedCert.SMCerNo}" : ""),
            PayloadSummary = $"cid={attempt.SMCode}, score={attempt.ScoreText}, pscores={attempt.Pscores}",
            TriggeredBy = user,
            SyncedAt = now
        });

        await db.SaveChangesAsync();
        return new SubmitExamRes(attempt, subject, issuedCert, breakdown);
    }

    public async Task<byte[]> RenderAttemptCertificatePdfAsync(string testId)
    {
        var attempt = await db.ThiOnlineAttempts.AsNoTracking().FirstOrDefaultAsync(x => x.TestId == testId)
            ?? throw new CarDomainException("ErrDMS.ThiOnline_AttemptNotFound", $"Không tìm thấy bài thi '{testId}'.", 404);
        var subject = await db.ThiOnlineSubjects.AsNoTracking().FirstOrDefaultAsync(x => x.SubjectCode == attempt.SubjectCode);

        var kpis = new List<DmsPdfRenderer.PdfKpiCard>
        {
            new("Thí sinh / Tư vấn viên", attempt.FullName ?? attempt.SMCode, $"Mã NV: {attempt.SMCode} · Đại lý: {attempt.DealerCode}"),
            new("Môn thi sát hạch", subject?.SubjectName ?? attempt.SubjectCode, $"Mã môn: {attempt.SubjectCode}"),
            new("Điểm đạt được", $"{attempt.ScoreText} / {attempt.MaxScore:0}", $"Thành phần: {attempt.Pscores}"),
            new("Kết quả / Chứng chỉ", attempt.Passed ? "ĐẠT CHUẨN" : "CHƯA ĐẠT", attempt.IssuedCertificateNo ?? "Chưa cấp chứng chỉ")
        };

        var rows = new List<IReadOnlyList<string>>
        {
            new[]
            {
                attempt.TestId,
                attempt.TestGid,
                attempt.SubjectCode,
                attempt.SMCode,
                attempt.FullName ?? "-",
                attempt.DealerCode ?? "-",
                attempt.ScoreText,
                attempt.Pscores,
                attempt.Status,
                attempt.IssuedCertificateNo ?? "—",
                (attempt.SubmittedAt ?? attempt.StartedAt).ToLocalTime().ToString("dd/MM/yyyy HH:mm")
            }
        };

        return DmsPdfRenderer.RenderSummaryPdf(
            "CHỨNG NHẬN KẾT QUẢ SÁT HẠCH NGHIỆP VỤ CSKH & TVBH ONLINE",
            "Hệ thống Đào tạo & Sát hạch Trực tuyến · Chuẩn tích hợp iTest & Cấp chứng chỉ Mst_SalesMan",
            kpis,
            [
                new("THÔNG TIN PHIÊN SÁT HẠCH & CHỨNG CHỈ ĐƯỢC CẤP",
                    ["TestId", "Đợt thi", "Mã môn", "Mã NV", "Họ và tên", "Đại lý", "Điểm", "Chi tiết", "Kết quả", "Số chứng chỉ", "Ngày thi"],
                    rows,
                    [1.0f, 1.0f, 0.9f, 1.0f, 1.5f, 0.8f, 0.6f, 1.0f, 0.8f, 1.5f, 1.1f])
            ],
            landscape: true);
    }

    public async Task<PagedResult<ThiOnlineSyncLog>> SearchLogsAsync(ThiOnlineFilter f)
    {
        var q = db.ThiOnlineSyncLogs.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(f.Operation))
            q = q.Where(x => EF.Functions.Like(x.Operation, $"%{f.Operation.Trim()}%"));
        if (!string.IsNullOrWhiteSpace(f.Status))
            q = q.Where(x => x.ResponseStatus == f.Status.Trim().ToUpperInvariant());
        if (!string.IsNullOrWhiteSpace(f.KeyWord))
        {
            var pat = $"%{f.KeyWord.Trim()}%";
            q = q.Where(x => (x.SMCode != null && EF.Functions.Like(x.SMCode, pat))
                || (x.Message != null && EF.Functions.Like(x.Message, pat))
                || EF.Functions.Like(x.RuleCode, pat));
        }
        var (idx, sz) = ResolvePaging(f);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(x => x.SyncedAt).Skip(idx * sz).Take(sz).AsNoTracking().ToListAsync();
        return new PagedResult<ThiOnlineSyncLog>(items, total, idx, sz);
    }

    // ═══════════════════════════════════════════════════════════════════════
    // 7 API iTest Protocol Endpoints (Hướng dẫn tích hợp.pdf)
    // ═══════════════════════════════════════════════════════════════════════

    public async Task<string> HandleItestCreateSubjAsync(string? subjName, string? subjCode, string actor)
    {
        var code = (subjCode ?? "").Trim();
        var name = (subjName ?? "").Trim();
        if (string.IsNullOrWhiteSpace(code) || string.IsNullOrWhiteSpace(name) || code.Length > 50 || name.Length > 100 || !SubjectCodeRegex().IsMatch(code))
            return "INVALID_REQUEST";
        var normCode = code.ToUpperInvariant();
        if (await db.ThiOnlineSubjects.AsNoTracking().AnyAsync(x => x.SubjectCode == normCode))
            return "SUBJ_EXIST";

        db.ThiOnlineSubjects.Add(new ThiOnlineSubject
        {
            SubjectCode = normCode,
            SubjectName = name,
            Category = "iTest Sync",
            CertificateCode = $"CC-{normCode}",
            FlagActive = "1",
            CreatedDate = DateTime.UtcNow,
            CreatedBy = actor,
            LogLUDateTime = DateTime.UtcNow,
            LogLUBy = actor
        });
        db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
        {
            Operation = "/api/createsubj",
            RuleCode = "iTest_CreateSubj",
            ResponseStatus = "CREATE_SUCCESS",
            Message = $"Tạo môn thi '{name}' ({normCode}) qua iTest API.",
            TriggeredBy = actor
        });
        await db.SaveChangesAsync();
        return "CREATE_SUCCESS";
    }

    public async Task<object> HandleItestImportStdAsync(string? stdListCsv, string? listName, string actor)
    {
        var items = (stdListCsv ?? "").Split(',', StringSplitOptions.TrimEntries);
        var grp = string.IsNullOrWhiteSpace(listName) ? "Default" : listName.Trim();
        if (items.Length < 8) return "INVALID_REQUEST";

        var ok = new List<string>();
        var fail = new List<string>();
        var now = DateTime.UtcNow;

        for (int i = 0; i + 7 < items.Length; i += 8)
        {
            var code = items[i].ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(code)) continue;
            if (await db.ThiOnlineCandidates.AnyAsync(x => x.SMCode == code))
            {
                fail.Add(code);
                continue;
            }
            db.ThiOnlineCandidates.Add(new ThiOnlineCandidate
            {
                SMCode = code,
                FullName = string.IsNullOrWhiteSpace(items[i + 1]) ? code : items[i + 1],
                DateOfBirth = items[i + 2],
                Gender = items[i + 3],
                ProvinceName = items[i + 4],
                PhoneNo = items[i + 5],
                Email = items[i + 6],
                IdentityCardNo = string.IsNullOrWhiteSpace(items[i + 7]) ? $"ID-{code}" : items[i + 7],
                DealerCode = grp.Length > 50 ? grp[..50] : grp,
                DealerName = grp,
                ListName = grp,
                Status = grp == DeletedGroupName ? "0" : "1",
                LastSyncAction = "importstd",
                LastSyncResult = "SUCCESS",
                LastSyncedAt = now,
                SyncedBy = actor
            });
            ok.Add(code);
        }

        db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
        {
            Operation = "/api/importstd",
            RuleCode = "iTest_ImportStd",
            ResponseStatus = "SUCCESS",
            Message = $"Import thí sinh vào nhóm '{grp}': thành công {ok.Count}, trùng/lỗi {fail.Count}.",
            TriggeredBy = actor,
            SyncedAt = now
        });
        await db.SaveChangesAsync();
        return new { success = string.Join(",", ok), failed = string.Join(",", fail) };
    }

    public async Task<object> HandleItestUpdateStdAsync(string? stdListCsv, string actor)
    {
        var items = (stdListCsv ?? "").Split(',', StringSplitOptions.TrimEntries);
        if (items.Length < 8) return "INVALID_REQUEST";

        var ok = new List<string>();
        var fail = new List<string>();
        var now = DateTime.UtcNow;
        for (int i = 0; i + 7 < items.Length; i += 8)
        {
            var code = items[i].ToUpperInvariant();
            var cand = await db.ThiOnlineCandidates.FirstOrDefaultAsync(x => x.SMCode == code);
            if (cand == null) { fail.Add(code); continue; }
            if (!string.IsNullOrWhiteSpace(items[i + 1])) cand.FullName = items[i + 1];
            if (!string.IsNullOrWhiteSpace(items[i + 2])) cand.DateOfBirth = items[i + 2];
            if (!string.IsNullOrWhiteSpace(items[i + 3])) cand.Gender = items[i + 3];
            if (!string.IsNullOrWhiteSpace(items[i + 4])) cand.ProvinceName = items[i + 4];
            if (!string.IsNullOrWhiteSpace(items[i + 5])) cand.PhoneNo = items[i + 5];
            if (!string.IsNullOrWhiteSpace(items[i + 6])) cand.Email = items[i + 6];
            cand.LastSyncAction = "updatestd";
            cand.LastSyncedAt = now;
            cand.SyncedBy = actor;
            ok.Add(code);
        }
        await db.SaveChangesAsync();
        return new { success = string.Join(",", ok), failed = string.Join(",", fail) };
    }

    public async Task<object> HandleItestDeleteStdAsync(string? stdListCsv, string actor)
    {
        var codes = (stdListCsv ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (codes.Length == 0) return "INVALID_REQUEST";
        var ok = new List<string>();
        var fail = new List<string>();
        foreach (var raw in codes)
        {
            var code = raw.ToUpperInvariant();
            var cand = await db.ThiOnlineCandidates.FirstOrDefaultAsync(x => x.SMCode == code);
            if (cand == null) { fail.Add(code); continue; }
            db.ThiOnlineCandidates.Remove(cand);
            ok.Add(code);
        }
        await db.SaveChangesAsync();
        return new { success = string.Join(",", ok), failed = string.Join(",", fail) };
    }

    public async Task<object> HandleItestChListStdAsync(string? stdListCsv, string? listName, string actor)
    {
        var codes = (stdListCsv ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (codes.Length == 0 || string.IsNullOrWhiteSpace(listName)) return "INVALID_REQUEST";
        var targetList = listName.Trim();
        var ok = new List<string>();
        var fail = new List<string>();
        var now = DateTime.UtcNow;

        foreach (var raw in codes)
        {
            var code = raw.ToUpperInvariant();
            var cand = await db.ThiOnlineCandidates.FirstOrDefaultAsync(x => x.SMCode == code);
            if (cand == null) { fail.Add(code); continue; }
            cand.ListName = targetList;
            cand.Status = string.Equals(targetList, DeletedGroupName, StringComparison.OrdinalIgnoreCase) ? "0" : "1";
            cand.LastSyncAction = "chliststd";
            cand.LastSyncResult = $"CHLIST->{targetList}";
            cand.LastSyncedAt = now;
            cand.SyncedBy = actor;
            ok.Add(code);
        }
        db.ThiOnlineSyncLogs.Add(new ThiOnlineSyncLog
        {
            Operation = "/api/chliststd",
            RuleCode = targetList == DeletedGroupName ? "RuleB1_MoveToNhomXoa" : "iTest_ChListStd",
            ResponseStatus = "SUCCESS",
            Message = $"Chuyển {ok.Count} thí sinh sang nhóm '{targetList}'.",
            PayloadSummary = $"std_list={string.Join(",", ok)}, list_name={targetList}",
            TriggeredBy = actor,
            SyncedAt = now
        });
        await db.SaveChangesAsync();
        return new { success = string.Join(",", ok), failed = string.Join(",", fail) };
    }

    public async Task<string> HandleItestImportPbtAsync(string? contestantListCsv, string? subjCode, string actor)
    {
        var items = (contestantListCsv ?? "").Split(',', StringSplitOptions.TrimEntries);
        var code = (subjCode ?? "").Trim().ToUpperInvariant();
        if (items.Length < 8 || string.IsNullOrWhiteSpace(code)) return "INVALID_REQUEST";
        if (!await db.ThiOnlineSubjects.AsNoTracking().AnyAsync(x => x.SubjectCode == code))
            return "SUBJ_NOTFOUND";

        var now = DateTime.UtcNow;
        for (int i = 0; i + 7 < items.Length; i += 8)
        {
            var examDate = items[i + 1];
            var shift = items[i + 2];
            var room = items[i + 3];
            var cid = items[i + 4].ToUpperInvariant();
            var seat = items[i + 5];
            var uidTest = items[i + 6];
            var uidGid = items[i + 7];
            if (uidTest.Length > 16) uidTest = uidTest[..16];
            if (uidGid.Length > 16) uidGid = uidGid[..16];

            if (!await db.ThiOnlineExamSessions.AnyAsync(s => s.TestGid == uidGid))
            {
                db.ThiOnlineExamSessions.Add(new ThiOnlineExamSession
                {
                    TestGid = uidGid,
                    SubjectCode = code,
                    SessionName = $"Đợt {items[i]} · Phòng {room}",
                    ExamDate = examDate,
                    ShiftNo = shift,
                    RoomCode = room,
                    OwnerApiUser = actor,
                    Status = "OPEN",
                    CreatedDate = now,
                    CreatedBy = actor
                });
            }
            if (!await db.ThiOnlineAttempts.AnyAsync(a => a.TestId == uidTest))
            {
                db.ThiOnlineAttempts.Add(new ThiOnlineAttempt
                {
                    TestId = uidTest,
                    TestGid = uidGid,
                    SubjectCode = code,
                    SMCode = cid,
                    SeatNo = seat,
                    ScoreText = "-",
                    Pscores = "-",
                    Status = "PENDING",
                    StartedAt = now
                });
            }
        }
        await db.SaveChangesAsync();
        return "IMPORT_SUCCESS";
    }

    public async Task<List<Dictionary<string, string>>> HandleItestTestScoreAsync(string? testId, string? testGid)
    {
        var q = db.ThiOnlineAttempts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(testId))
        {
            var tid = testId.Trim();
            q = q.Where(x => x.TestId == tid);
        }
        else if (!string.IsNullOrWhiteSpace(testGid))
        {
            var gid = testGid.Trim();
            q = q.Where(x => x.TestGid == gid);
        }
        else
        {
            return [];
        }

        var rows = await q.OrderBy(x => x.SMCode).AsNoTracking().ToListAsync();
        return rows.Select(r => new Dictionary<string, string>
        {
            ["cid"] = r.SMCode,
            ["score"] = r.ScoreText,
            ["pscores"] = r.Pscores
        }).ToList();
    }

    public async Task<byte[]> ExportExcelAsync(ThiOnlineFilter filter)
    {
        var subjects = await db.ThiOnlineSubjects.AsNoTracking().OrderBy(x => x.SubjectCode).ToListAsync();
        var candidates = await db.ThiOnlineCandidates.AsNoTracking().OrderBy(x => x.SMCode).ToListAsync();
        var attempts = await db.ThiOnlineAttempts.AsNoTracking().OrderByDescending(x => x.StartedAt).ToListAsync();
        var logs = await db.ThiOnlineSyncLogs.AsNoTracking().OrderByDescending(x => x.SyncedAt).Take(100).ToListAsync();

        using var pkg = new ExcelPackage();
        var wsAtt = pkg.Workbook.Worksheets.Add("KetQua_ThiOnline");
        ApiExportPdfController.WriteStyledTableSheet(
            wsAtt,
            "BÁO CÁO KẾT QUẢ SÁT HẠCH & CẤP CHỨNG CHỈ THI ONLINE",
            $"Tổng lượt thi: {attempts.Count} · Đạt chuẩn: {attempts.Count(a => a.Passed)}",
            ["TestId", "Đợt thi", "Mã môn", "Mã NV", "Họ và tên", "Đại lý", "Điểm", "Chi tiết", "Trạng thái", "Số chứng chỉ", "Ngày nộp"],
            attempts.Select(a => (IReadOnlyList<string>)[
                a.TestId, a.TestGid, a.SubjectCode, a.SMCode, a.FullName ?? "-", a.DealerCode ?? "-",
                a.ScoreText, a.Pscores, a.Status, a.IssuedCertificateNo ?? "—",
                (a.SubmittedAt ?? a.StartedAt).ToLocalTime().ToString("dd/MM/yyyy HH:mm")
            ]).ToList());

        var wsCand = pkg.Workbook.Worksheets.Add("ThiSinh_DongBo_iTest");
        ApiExportPdfController.WriteStyledTableSheet(
            wsCand,
            "DANH SÁCH THÍ SINH ĐỒNG BỘ 1 CHIỀU DMS -> iTEST",
            $"Tổng hồ sơ: {candidates.Count} · Hoạt động: {candidates.Count(c => c.Status == "1")} · Nhóm Xóa: {candidates.Count(c => c.ListName == DeletedGroupName)}",
            ["Mã NV", "Mã HTC", "CMND/CCCD", "Họ tên", "Đại lý", "Nhóm iTest (list_name)", "Trạng thái", "Thao tác cuối", "Ngày sync"],
            candidates.Select(c => (IReadOnlyList<string>)[
                c.SMCode, c.SMHyundaiCode ?? "-", c.IdentityCardNo, c.FullName, c.DealerCode, c.ListName,
                c.Status == "1" ? "Hoạt động" : "Ngừng (Nhóm Xóa)", c.LastSyncAction, c.LastSyncedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
            ]).ToList());

        var wsSubj = pkg.Workbook.Worksheets.Add("MonThi_NganHangCauHoi");
        ApiExportPdfController.WriteStyledTableSheet(
            wsSubj,
            "DANH MỤC MÔN THI SÁT HẠCH CSKH & TVBH",
            $"Tổng môn: {subjects.Count}",
            ["Mã môn", "Tên môn thi", "Nhóm", "Thời lượng (phút)", "Điểm đạt", "Điểm tối đa", "Mã chứng chỉ"],
            subjects.Select(s => (IReadOnlyList<string>)[
                s.SubjectCode, s.SubjectName, s.Category, s.DurationMinutes.ToString(),
                s.PassScore.ToString("N1"), s.MaxScore.ToString("N1"), s.CertificateCode ?? "-"
            ]).ToList());

        var wsLog = pkg.Workbook.Worksheets.Add("NhatKy_TichHop");
        ApiExportPdfController.WriteStyledTableSheet(
            wsLog,
            "NHẬT KÝ TÍCH HỢP API THI ONLINE",
            $"Hiển thị {logs.Count} bản ghi gần nhất",
            ["API / Thao tác", "Mã luật", "Mã NV", "CMND/CCCD", "Đại lý", "Kết quả", "Nội dung", "Thời gian"],
            logs.Select(l => (IReadOnlyList<string>)[
                l.Operation, l.RuleCode, l.SMCode ?? "-", l.IdentityCardNo ?? "-", l.DealerCode ?? "-",
                l.ResponseStatus, l.Message ?? "", l.SyncedAt.ToLocalTime().ToString("dd/MM/yyyy HH:mm")
            ]).ToList());

        return pkg.GetAsByteArray();
    }

    public async Task<byte[]> ExportPdfAsync(ThiOnlineFilter filter)
    {
        var ov = await GetOverviewAsync();
        var candidates = await db.ThiOnlineCandidates.AsNoTracking().OrderBy(x => x.SMCode).Take(40).ToListAsync();
        var attempts = await db.ThiOnlineAttempts.AsNoTracking().OrderByDescending(x => x.StartedAt).Take(40).ToListAsync();

        var kpis = new List<DmsPdfRenderer.PdfKpiCard>
        {
            new("Môn thi & Ngân hàng câu hỏi", $"{ov.TotalSubjects} môn", $"{ov.TotalQuestions} câu hỏi trắc nghiệm"),
            new("Thí sinh đồng bộ iTest", $"{ov.ActiveCandidates} Active", $"Nhóm Xóa: {ov.DeletedGroupCandidates}"),
            new("Lượt thi & Điểm", $"{ov.CompletedAttempts} bài nộp", $"Đạt: {ov.PassedAttempts} ({ov.PassRatePercent:N1}%)"),
            new("Nhật ký tích hợp", $"{ov.TotalSyncLogs} lượt", $"{ov.TotalSessions} ca/đợt thi")
        };

        var sections = new List<DmsPdfRenderer.PdfSectionTable>
        {
            new("2. KẾT QUẢ SÁT HẠCH & CẤP CHỨNG CHỈ THI ONLINE",
                ["TestId", "Mã môn", "Mã NV", "Họ và tên", "Đại lý", "Điểm", "Chi tiết", "Kết quả", "Chứng chỉ"],
                attempts.Select(a => (IReadOnlyList<string>)[
                    a.TestId, a.SubjectCode, a.SMCode, a.FullName ?? "-", a.DealerCode ?? "-",
                    a.ScoreText, a.Pscores, a.Status, a.IssuedCertificateNo ?? "—"
                ]).ToList(),
                [1.0f, 0.9f, 1.0f, 1.5f, 0.8f, 0.6f, 1.0f, 0.9f, 1.5f]),
            new("3. DANH SÁCH THÍ SINH ĐỒNG BỘ 1 CHIỀU DMS -> THI ONLINE",
                ["Mã NV", "CMND/CCCD", "Họ tên", "Đại lý", "Nhóm (list_name)", "Trạng thái", "Thao tác"],
                candidates.Select(c => (IReadOnlyList<string>)[
                    c.SMCode, c.IdentityCardNo, c.FullName, c.DealerCode, c.ListName,
                    c.Status == "1" ? "Active" : "Nhóm Xóa", c.LastSyncAction
                ]).ToList(),
                [1.1f, 1.2f, 1.6f, 0.8f, 1.8f, 0.9f, 0.9f])
        };

        return DmsPdfRenderer.RenderSummaryPdf(
            "BÁO CÁO TÍCH HỢP HỆ THỐNG THI ONLINE & CẤP CHỨNG CHỈ CSKH / TVBH",
            "Đồng bộ 1 chiều Mst_SalesMan · Quy tắc CMND A1-A4 / B1 / C1-C2 · Cổng API iTest",
            kpis,
            sections,
            landscape: true);
    }

    public async Task<ThiOnlineExamListRes> GetIntegrationExamsAsync(string? category = null, string? keyword = null)
    {
        var q = db.ThiOnlineSubjects.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(category) && !string.Equals(category, "ALL", StringComparison.OrdinalIgnoreCase))
        {
            var cat = category.Trim();
            q = q.Where(x => EF.Functions.Like(x.Category, $"%{cat}%"));
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var pat = $"%{keyword.Trim()}%";
            q = q.Where(x => EF.Functions.Like(x.SubjectCode, pat) || EF.Functions.Like(x.SubjectName, pat));
        }

        var subjects = await q.OrderBy(x => x.SubjectCode).AsNoTracking().ToListAsync();
        var questions = await db.ThiOnlineQuestions.AsNoTracking().Where(x => x.FlagActive == "1").OrderBy(x => x.QuestionCode).ToListAsync();
        var sessions = await db.ThiOnlineExamSessions.AsNoTracking().ToListAsync();
        var attempts = await db.ThiOnlineAttempts.AsNoTracking().ToListAsync();

        var items = subjects.Select(s =>
        {
            var sq = questions.Where(x => string.Equals(x.SubjectCode, s.SubjectCode, StringComparison.OrdinalIgnoreCase)).ToList();
            var ss = sessions.Count(x => string.Equals(x.SubjectCode, s.SubjectCode, StringComparison.OrdinalIgnoreCase) && x.Status == "OPEN");
            var sa = attempts.Where(x => string.Equals(x.SubjectCode, s.SubjectCode, StringComparison.OrdinalIgnoreCase) && (x.Status is "PASSED" or "FAILED")).ToList();
            var passRate = sa.Count > 0 ? Math.Round(sa.Count(a => a.Passed) * 100m / sa.Count, 1) : 0m;
            var pubQ = sq.Take(10).Select(x => new ExamQuestionPublicDto(
                x.Id, x.QuestionCode, x.QuestionText, x.OptionA, x.OptionB, x.OptionC, x.OptionD, x.Points, x.Difficulty)).ToList();
            return new ThiOnlineExamItemDto(
                s.SubjectCode,
                s.SubjectName,
                s.Category,
                s.DurationMinutes,
                s.PassScore,
                s.MaxScore,
                s.CertificateCode,
                sq.Count,
                ss,
                sa.Count,
                passRate,
                s.FlagActive,
                pubQ);
        }).ToList();

        return new ThiOnlineExamListRes(DateTime.UtcNow, items.Count, items);
    }

    public async Task<ThiOnlineResultListRes> GetIntegrationResultsAsync(
        string? dealerCode = null, string? subjectCode = null, string? smCode = null,
        bool? passed = null, int page = 1, int pageSize = 20)
    {
        var q = db.ThiOnlineAttempts.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(dealerCode))
        {
            var dc = dealerCode.Trim();
            q = q.Where(x => x.DealerCode != null && EF.Functions.Like(x.DealerCode, $"%{dc}%"));
        }
        if (!string.IsNullOrWhiteSpace(subjectCode))
        {
            var sc = subjectCode.Trim().ToUpperInvariant();
            q = q.Where(x => x.SubjectCode == sc);
        }
        if (!string.IsNullOrWhiteSpace(smCode))
        {
            var sm = smCode.Trim();
            q = q.Where(x => EF.Functions.Like(x.SMCode, $"%{sm}%"));
        }
        if (passed.HasValue)
            q = q.Where(x => x.Passed == passed.Value);

        var allRows = await q.OrderByDescending(x => x.SubmittedAt ?? x.StartedAt).AsNoTracking().ToListAsync();
        var subjects = await db.ThiOnlineSubjects.AsNoTracking()
            .ToDictionaryAsync(x => x.SubjectCode, x => x.SubjectName, StringComparer.OrdinalIgnoreCase);
        var dealers = await db.MstDealers.AsNoTracking()
            .ToDictionaryAsync(x => x.DealerCode, x => x.DealerName, StringComparer.OrdinalIgnoreCase);

        var p = page < 1 ? 1 : page;
        var sz = pageSize <= 0 ? 20 : Math.Min(pageSize, 200);
        var total = allRows.Count;
        var passedCnt = allRows.Count(x => x.Passed);
        var failedCnt = allRows.Count(x => x.Status == "FAILED");
        var certs = allRows.Count(x => !string.IsNullOrWhiteSpace(x.IssuedCertificateNo));
        var passRate = (passedCnt + failedCnt) > 0 ? Math.Round(passedCnt * 100m / (passedCnt + failedCnt), 1) : 0m;

        var paged = allRows.Skip((p - 1) * sz).Take(sz).Select(a => new ThiOnlineResultItemDto(
            a.TestId,
            a.TestGid,
            a.SubjectCode,
            subjects.TryGetValue(a.SubjectCode, out var sn) ? sn : a.SubjectCode,
            a.SMCode,
            a.FullName ?? a.SMCode,
            a.DealerCode ?? "-",
            dealers.TryGetValue(a.DealerCode ?? "", out var dn) ? dn : (a.DealerCode ?? "-"),
            a.NumericScore,
            a.MaxScore,
            a.ScoreText,
            a.Status,
            a.Passed,
            a.IssuedCertificateNo,
            a.StartedAt,
            a.SubmittedAt)).ToList();

        return new ThiOnlineResultListRes(
            DateTime.UtcNow,
            total,
            passedCnt,
            failedCnt,
            passRate,
            certs,
            p,
            sz,
            paged);
    }

    public async Task<SubmitExamRes> SubmitIntegrationExamAsync(IntegrationSubmitExamReq req, string user)
    {
        if (req == null)
            throw new CarDomainException("ErrDMS.ThiOnline_InvalidSubmit", "Dữ liệu nộp bài thi không hợp lệ.");

        string testId;
        string subjectCode;
        if (!string.IsNullOrWhiteSpace(req.TestId))
        {
            testId = req.TestId.Trim();
            var existing = await db.ThiOnlineAttempts.AsNoTracking().FirstOrDefaultAsync(x => x.TestId == testId)
                ?? throw new CarDomainException("ErrDMS.ThiOnline_AttemptNotFound", $"Không tìm thấy bài thi '{testId}'.", 404);
            subjectCode = existing.SubjectCode;
        }
        else
        {
            if (string.IsNullOrWhiteSpace(req.SubjectCode) || string.IsNullOrWhiteSpace(req.SMCode))
                throw new CarDomainException("ErrDMS.ThiOnline_MissingExamInfo", "Cần cung cấp TestId hoặc (SubjectCode + SMCode) để nộp bài thi.");
            var started = await StartExamAsync(new StartExamReq
            {
                SubjectCode = req.SubjectCode,
                SMCode = req.SMCode,
                TestGid = req.TestGid
            }, user);
            testId = started.Attempt.TestId;
            subjectCode = started.Subject.SubjectCode;
        }

        var questions = await db.ThiOnlineQuestions.AsNoTracking()
            .Where(x => x.SubjectCode == subjectCode && x.FlagActive == "1")
            .ToListAsync();
        var codeToId = questions.ToDictionary(x => x.QuestionCode, x => x.Id, StringComparer.OrdinalIgnoreCase);

        var mappedAnswers = new List<ExamAnswerItem>();
        foreach (var ans in req.Answers ?? [])
        {
            var qid = ans.QuestionId ?? 0;
            if (qid <= 0 && !string.IsNullOrWhiteSpace(ans.QuestionCode) && codeToId.TryGetValue(ans.QuestionCode.Trim(), out var resolved))
                qid = resolved;
            if (qid > 0)
                mappedAnswers.Add(new ExamAnswerItem { QuestionId = qid, SelectedOption = ans.SelectedOption });
        }

        return await SubmitExamAsync(testId, new SubmitExamReq { Answers = mappedAnswers }, user);
    }
}
