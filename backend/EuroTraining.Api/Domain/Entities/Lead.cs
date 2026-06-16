namespace EuroTraining.Api.Domain.Entities;

public class Lead
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public int? CourseId { get; set; }
    public Course? Course { get; set; }
    public int? BranchId { get; set; }
    public Branch? Branch { get; set; }
    public string? Message { get; set; }
    public LeadStatus Status { get; set; } = LeadStatus.Interesat;
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? OperatorId { get; set; }
    public User? Operator { get; set; }
}
