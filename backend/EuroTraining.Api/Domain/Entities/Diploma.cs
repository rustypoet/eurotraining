namespace EuroTraining.Api.Domain.Entities;

public class Diploma
{
    public int Id { get; set; }
    public Guid PublicRef { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    public string SeriesNumber { get; set; } = string.Empty;
    public string Number { get; set; } = string.Empty;
    public string? CorCode { get; set; }
    public DateOnly IssuedAt { get; set; }
    public string VerificationCode { get; set; } = string.Empty;
}
