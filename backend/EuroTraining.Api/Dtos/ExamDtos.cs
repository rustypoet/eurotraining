using System.ComponentModel.DataAnnotations;

namespace EuroTraining.Api.Dtos;

public record ExamDto(
    int Id,
    int CourseSeriesId,
    string CourseName,
    string BranchName,
    DateOnly SeriesStartDate,
    DateTime ScheduledAt,
    string Location,
    string? CommissionInfo,
    int CandidateCount,
    int GradedCount,
    int PassedCount
);

public record ExamCreateDto(
    [Required] int CourseSeriesId,
    [Required] DateTime ScheduledAt,
    [Required] string Location,
    string? CommissionInfo
);

public record ExamCandidateDto(
    int StudentId,
    string StudentName,
    string Cnp,
    bool HasResult,
    decimal? TheoryGrade,
    decimal? PracticeGrade,
    decimal? FinalGrade,
    bool Passed,
    bool HasDiploma,
    string? DiplomaNumber,
    string? DiplomaVerificationCode
);

public record ExamDetailDto(
    int Id,
    int CourseSeriesId,
    string CourseName,
    string BranchName,
    DateOnly SeriesStartDate,
    DateTime ScheduledAt,
    string Location,
    string? CommissionInfo,
    int CandidateCount,
    int GradedCount,
    int PassedCount,
    List<ExamCandidateDto> Candidates
);

public record ExamGradeDto(
    [Required] int StudentId,
    [Required, Range(1, 10)] decimal TheoryGrade,
    [Required, Range(1, 10)] decimal PracticeGrade
);

public record DiplomaIssueDto(
    [Required] int StudentId
);

public record DiplomaDto(
    int Id,
    Guid PublicRef,
    string Number,
    string SeriesNumber,
    string VerificationCode,
    string StudentName,
    string Cnp,
    string CourseName,
    string ProgramTypeLabel,
    string? CorCode,
    string BranchName,
    DateOnly IssuedAt
);
