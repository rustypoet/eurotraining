using System.ComponentModel.DataAnnotations;

namespace EuroTraining.Api.Dtos;

public record PaymentPlanDto(
    int Id,
    decimal TotalAmount,
    decimal DownPayment,
    int InstallmentCount,
    List<InstallmentDto> Installments
);

public record InstallmentDto(
    int Id,
    int Sequence,
    decimal Amount,
    DateOnly DueDate,
    string Status,
    string StatusLabel,
    DateTime? PaidAt
);

public record InstallmentRowDto(
    int Id,
    Guid EnrollmentPublicRef,
    string StudentName,
    string CourseName,
    string BranchName,
    int Sequence,
    decimal Amount,
    DateOnly DueDate,
    string Status,
    string StatusLabel,
    DateTime? PaidAt
);

public record InstallmentPayDto(
    [Required] string Method
);
