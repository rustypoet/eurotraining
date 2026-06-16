using System.ComponentModel.DataAnnotations;

namespace EuroTraining.Api.Dtos;

public record LeadCreateDto(
    [Required] string FullName,
    [Required, EmailAddress] string Email,
    [Required] string Phone,
    int? CourseId,
    int? BranchId,
    string? Message
);

public record LeadDto(
    int Id,
    string FullName,
    string Email,
    string Phone,
    string? CourseName,
    string? BranchName,
    string? Message,
    string Status,
    string StatusLabel,
    string? Notes,
    DateTime CreatedAt
);

public record LeadStatusUpdateDto(
    [Required] string Status,
    string? Notes
);
