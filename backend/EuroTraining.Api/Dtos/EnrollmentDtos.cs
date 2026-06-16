using System.ComponentModel.DataAnnotations;

namespace EuroTraining.Api.Dtos;

public record EnrollmentCreateDto(
    [Required] int CourseSeriesId,
    [Required] string FullName,
    [Required, StringLength(13, MinimumLength = 13)] string Cnp,
    [Required, EmailAddress] string Email,
    [Required] string Phone,
    [Required] string EducationLevel,
    string? Address,
    [Required] bool ConsentGdpr,
    string? VoucherCode = null
);

public record EnrollmentCreatedDto(
    Guid PublicRef,
    string Status,
    string StatusLabel
);

public record EnrollmentStatusDto(
    Guid PublicRef,
    string Status,
    string StatusLabel,
    string CourseName,
    string BranchName,
    DateOnly SeriesStartDate,
    DateTime CreatedAt,
    string? RejectionReason,
    PaymentPlanDto? PaymentPlan,
    int DiscountPercent
);

public record EnrollmentAdminDto(
    int Id,
    Guid PublicRef,
    string Status,
    string StatusLabel,
    StudentInfoDto Student,
    string CourseName,
    string BranchName,
    DateOnly SeriesStartDate,
    bool ConsentGdpr,
    DateTime CreatedAt,
    string? RejectionReason,
    List<DocumentDto> Documents
);

public record StudentInfoDto(
    string FullName,
    string Cnp,
    string Email,
    string Phone,
    string EducationLevel,
    string EducationLevelLabel,
    string? Address
);

public record DocumentDto(
    int Id,
    string Type,
    string FileName,
    string ContentType,
    long SizeBytes,
    string Status,
    DateTime UploadedAt
);

public record EnrollmentRejectDto(
    [Required] string Reason
);
