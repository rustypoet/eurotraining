namespace EuroTraining.Api.Domain.Entities;

public class Trainer
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Specializations { get; set; } = string.Empty;
    public string? Certifications { get; set; }
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
}
