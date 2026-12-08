using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MiniDMS.Models.Entities;

/// <summary>
/// Môn thi / Kỳ sát hạch chứng chỉ CSKH &amp; TVBH (API.ThiOnline — iTest /api/createsubj).
/// Quy ước iTest: subj_code tối đa 50 ký tự ([A-Za-z0-9-]), subj_name tối đa 100 ký tự.
/// </summary>
public class ThiOnlineSubject : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(50)]
    public string SubjectCode { get; set; } = "";

    [Required, MaxLength(100)]
    public string SubjectName { get; set; } = "";

    [MaxLength(60)]
    public string Category { get; set; } = "TVBH";

    public int DurationMinutes { get; set; } = 30;
    public decimal PassScore { get; set; } = 80m;
    public decimal MaxScore { get; set; } = 100m;

    /// <summary>Mã chứng chỉ trong Mst_SalesManTypeCertificate được cấp tự động khi đạt chuẩn.</summary>
    [MaxLength(50)]
    public string? CertificateCode { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? CreatedBy { get; set; }

    public DateTime LogLUDateTime { get; set; } = DateTime.UtcNow;
    [MaxLength(100)]
    public string? LogLUBy { get; set; }

    [JsonIgnore]
    public List<ThiOnlineQuestion> Questions { get; set; } = [];
}

/// <summary>
/// Ngân hàng câu hỏi trắc nghiệm sát hạch CSKH &amp; Tư vấn bán hàng.
/// </summary>
public class ThiOnlineQuestion : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    public int ThiOnlineSubjectId { get; set; }
    [JsonIgnore]
    public ThiOnlineSubject? Subject { get; set; }

    [Required, MaxLength(50)]
    public string SubjectCode { get; set; } = "";

    [Required, MaxLength(40)]
    public string QuestionCode { get; set; } = "";

    [Required, MaxLength(600)]
    public string QuestionText { get; set; } = "";

    [Required, MaxLength(300)]
    public string OptionA { get; set; } = "";

    [Required, MaxLength(300)]
    public string OptionB { get; set; } = "";

    [Required, MaxLength(300)]
    public string OptionC { get; set; } = "";

    [Required, MaxLength(300)]
    public string OptionD { get; set; } = "";

    /// <summary>Đáp án đúng: A | B | C | D.</summary>
    [Required, MaxLength(5)]
    public string CorrectOption { get; set; } = "A";

    public decimal Points { get; set; } = 20m;

    [MaxLength(30)]
    public string Difficulty { get; set; } = "Cơ bản";

    [Required, MaxLength(5)]
    public string FlagActive { get; set; } = "1";
}

/// <summary>
/// Tài khoản thí sinh đồng bộ 1 chiều từ Mst_SalesMan sang hệ thống ThiOnline (iTest /api/importstd, updatestd, chliststd, deletestd).
/// Khi nhân viên nghỉ việc (InActive), trường ListName chuyển về "Nhóm Xóa" theo TichHopHeThong.ThiOnline.xlsx.
/// </summary>
public class ThiOnlineCandidate : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(50)]
    public string SMCode { get; set; } = "";

    [MaxLength(50)]
    public string? SMHyundaiCode { get; set; }

    [Required, MaxLength(50)]
    public string IdentityCardNo { get; set; } = "";

    [Required, MaxLength(150)]
    public string FullName { get; set; } = "";

    [MaxLength(30)]
    public string? DateOfBirth { get; set; }

    [MaxLength(20)]
    public string? Gender { get; set; }

    [MaxLength(150)]
    public string? ProvinceName { get; set; }

    [MaxLength(50)]
    public string? PhoneNo { get; set; }

    [MaxLength(150)]
    public string? Email { get; set; }

    [Required, MaxLength(50)]
    public string DealerCode { get; set; } = "";

    [MaxLength(200)]
    public string? DealerName { get; set; }

    [MaxLength(120)]
    public string? PositionName { get; set; }

    /// <summary>Tên danh sách / nhóm iTest (list_name). Khi nghỉ việc: "Nhóm Xóa".</summary>
    [Required, MaxLength(200)]
    public string ListName { get; set; } = "";

    /// <summary>Trạng thái trên ThiOnline: 1 = Active, 0 = InActive ("Nhóm Xóa").</summary>
    [Required, MaxLength(5)]
    public string Status { get; set; } = "1";

    [MaxLength(40)]
    public string LastSyncAction { get; set; } = "importstd";

    [MaxLength(80)]
    public string LastSyncResult { get; set; } = "SUCCESS";

    public DateTime LastSyncedAt { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? SyncedBy { get; set; }
}

/// <summary>
/// Ca thi / Đợt thi &amp; Phòng thi (iTest /api/importpbt — test_gid tối đa 16 ký tự).
/// </summary>
public class ThiOnlineExamSession : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>UID đợt/phòng thi (Ghi chú 2, tối đa 16 ký tự theo spec iTest).</summary>
    [Required, MaxLength(16)]
    public string TestGid { get; set; } = "";

    [Required, MaxLength(50)]
    public string SubjectCode { get; set; } = "";

    [Required, MaxLength(200)]
    public string SessionName { get; set; } = "";

    [Required, MaxLength(30)]
    public string ExamDate { get; set; } = "";

    [MaxLength(20)]
    public string ShiftNo { get; set; } = "1";

    [MaxLength(40)]
    public string RoomCode { get; set; } = "P-CSKH-01";

    [MaxLength(100)]
    public string? OwnerApiUser { get; set; }

    [Required, MaxLength(20)]
    public string Status { get; set; } = "OPEN";

    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

    [MaxLength(100)]
    public string? CreatedBy { get; set; }
}

/// <summary>
/// Bài thi trực tuyến &amp; Kết quả chấm điểm / Cấp chứng chỉ (iTest /api/testscore — test_id tối đa 16 ký tự).
/// </summary>
public class ThiOnlineAttempt : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    /// <summary>UID bài thi (Ghi chú 1, tối đa 16 ký tự).</summary>
    [Required, MaxLength(16)]
    public string TestId { get; set; } = "";

    [Required, MaxLength(16)]
    public string TestGid { get; set; } = "";

    [Required, MaxLength(50)]
    public string SubjectCode { get; set; } = "";

    /// <summary>Mã thí sinh (cid) ánh xạ với Mst_SalesMan.SMCode.</summary>
    [Required, MaxLength(50)]
    public string SMCode { get; set; } = "";

    [MaxLength(150)]
    public string? FullName { get; set; }

    [MaxLength(50)]
    public string? DealerCode { get; set; }

    [MaxLength(20)]
    public string? SeatNo { get; set; }

    /// <summary>Điểm quy đổi hoặc '-' nếu chưa nộp bài (theo format iTest /api/testscore).</summary>
    [Required, MaxLength(20)]
    public string ScoreText { get; set; } = "-";

    /// <summary>Chi tiết điểm thành phần theo spec iTest ("22/50,33/50,100/150" hoặc "-").</summary>
    [Required, MaxLength(100)]
    public string Pscores { get; set; } = "-";

    public decimal NumericScore { get; set; }
    public decimal MaxScore { get; set; } = 100m;

    /// <summary>Trạng thái: IN_PROGRESS | PASSED | FAILED | PENDING.</summary>
    [Required, MaxLength(20)]
    public string Status { get; set; } = "IN_PROGRESS";

    public bool Passed { get; set; }

    [MaxLength(60)]
    public string? IssuedCertificateNo { get; set; }

    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SubmittedAt { get; set; }

    public string? AnswersJson { get; set; }
}

/// <summary>
/// Nhật ký tích hợp 1 chiều DMS -&gt; ThiOnline &amp; iTest API calls (kèm trace Rule A1-A4, B1, C1-C2).
/// </summary>
public class ThiOnlineSyncLog : IOrgOwned
{
    public int Id { get; set; }
    public Guid OrgId { get; set; }

    [Required, MaxLength(60)]
    public string Operation { get; set; } = "";

    [MaxLength(40)]
    public string RuleCode { get; set; } = "";

    [MaxLength(50)]
    public string? SMCode { get; set; }

    [MaxLength(50)]
    public string? IdentityCardNo { get; set; }

    [MaxLength(50)]
    public string? DealerCode { get; set; }

    [Required, MaxLength(20)]
    public string ResponseStatus { get; set; } = "SUCCESS";

    [MaxLength(500)]
    public string? Message { get; set; }

    [MaxLength(1000)]
    public string? PayloadSummary { get; set; }

    [MaxLength(100)]
    public string? TriggeredBy { get; set; }

    public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
}
