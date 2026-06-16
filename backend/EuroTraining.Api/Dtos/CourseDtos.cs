namespace EuroTraining.Api.Dtos;

public record CourseListItemDto(
    int Id,
    string Slug,
    string Name,
    string Domain,
    string DomainLabel,
    string DurationLabel,
    string ProgramType,
    string ProgramTypeLabel,
    string StudyRequirement,
    string StudyRequirementLabel,
    decimal Price,
    decimal DownPayment,
    int InstallmentCount,
    string ShortDescription,
    bool IsActive,
    int OpenSeriesCount,
    int MinAvailableSeats
);

public record CourseDetailDto(
    int Id,
    string Slug,
    string Name,
    string Domain,
    string DomainLabel,
    string DurationLabel,
    string ProgramType,
    string ProgramTypeLabel,
    string StudyRequirement,
    string StudyRequirementLabel,
    decimal Price,
    decimal DownPayment,
    int InstallmentCount,
    string ShortDescription,
    bool IsActive,
    int OpenSeriesCount,
    int MinAvailableSeats,
    string? CorCode,
    string Description,
    int TheoryHours,
    int PracticeHours,
    string[] Competencies,
    decimal InstallmentAmount,
    List<CourseSeriesDto> Series
);

public record CourseSeriesDto(
    int Id,
    int CourseId,
    string CourseName,
    int BranchId,
    string BranchName,
    DateOnly StartDate,
    DateOnly EndDate,
    int Capacity,
    int SeatsTaken,
    int SeatsAvailable,
    string Status,
    string StatusLabel,
    string? TrainerName
);

public record BranchDto(
    int Id,
    string Name,
    string City,
    string Address,
    string Phone,
    string Email,
    string Schedule,
    bool IsHeadquarters
);

public record DomainDto(
    string Value,
    string Label,
    int CourseCount
);
