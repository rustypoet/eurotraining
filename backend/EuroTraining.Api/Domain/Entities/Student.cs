namespace EuroTraining.Api.Domain.Entities;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Cnp { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public EducationLevel EducationLevel { get; set; }
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; }
}
