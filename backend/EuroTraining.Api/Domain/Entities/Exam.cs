namespace EuroTraining.Api.Domain.Entities;

public class Exam
{
    public int Id { get; set; }
    public int CourseSeriesId { get; set; }
    public CourseSeries CourseSeries { get; set; } = null!;
    public DateTime ScheduledAt { get; set; }
    public string Location { get; set; } = string.Empty;
    public string? CommissionInfo { get; set; }
}
