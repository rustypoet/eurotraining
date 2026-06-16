using System.ComponentModel.DataAnnotations;

namespace EuroTraining.Api.Dtos;

public record LoginRequestDto(
    [Required, EmailAddress] string Email,
    [Required] string Password
);

public record AuthResponseDto(
    string Token,
    DateTime ExpiresAt,
    UserInfoDto User
);

public record UserInfoDto(
    int Id,
    string FullName,
    string Email,
    string Role,
    int? BranchId
);

public record DashboardDto(
    int TotalCourses,
    int ActiveSeries,
    int PendingEnrollments,
    int ApprovedThisMonth,
    int TotalStudents,
    int TotalLeads,
    int OverdueInstallments,
    decimal RevenueThisMonth,
    LeadsByStatusDto LeadsByStatus
);

public record LeadsByStatusDto(
    int Interesat,
    int Contactat,
    int Inscris,
    int Abandonat
);

public record DiplomaVerificationDto(
    bool Valid,
    string? StudentName,
    string? CourseName,
    string? ProgramTypeLabel,
    string? SeriesNumber,
    string? Number,
    DateOnly? IssuedAt,
    string? CorCode
);

public record SeriesCreateDto(
    [Required] int CourseId,
    [Required] int BranchId,
    [Required] DateOnly StartDate,
    [Required] DateOnly EndDate,
    [Required] int Capacity,
    int? TrainerId
);
