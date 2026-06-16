namespace EuroTraining.Api.Dtos;

public record FinancialReportDto(
    List<RevenueByBranchDto> RevenueByBranch,
    List<RevenueByMonthDto> RevenueByMonth,
    List<RevenueByCourseDto> RevenueByCourse,
    decimal TotalCollected,
    decimal TotalOutstanding,
    int PaidInstallments,
    int OverdueInstallments
);

public record RevenueByBranchDto(
    string BranchName,
    decimal Collected,
    decimal Outstanding
);

public record RevenueByMonthDto(
    string Month,
    decimal Collected
);

public record RevenueByCourseDto(
    string CourseName,
    decimal Collected,
    decimal Outstanding
);

public record EnrollmentReportDto(
    List<EnrollmentByStatusDto> ByStatus,
    List<EnrollmentByBranchDto> ByBranch,
    List<EnrollmentByDomainDto> ByDomain,
    int TotalStudents
);

public record EnrollmentByStatusDto(
    string Status,
    string StatusLabel,
    int Count
);

public record EnrollmentByBranchDto(
    string BranchName,
    int Count
);

public record EnrollmentByDomainDto(
    string Domain,
    string DomainLabel,
    int Count
);
