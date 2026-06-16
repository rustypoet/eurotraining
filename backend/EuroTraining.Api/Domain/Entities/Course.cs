namespace EuroTraining.Api.Domain.Entities;

public class Course
{
    public int Id { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public CourseDomain Domain { get; set; }
    public string DurationLabel { get; set; } = string.Empty;
    public ProgramType ProgramType { get; set; }
    public EducationLevel StudyRequirement { get; set; }
    public string? CorCode { get; set; }
    public string ShortDescription { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int TheoryHours { get; set; }
    public int PracticeHours { get; set; }
    public string[] Competencies { get; set; } = Array.Empty<string>();
    public decimal Price { get; set; }
    public decimal DownPayment { get; set; }
    public int InstallmentCount { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<CourseSeries> Series { get; set; } = new List<CourseSeries>();
}
