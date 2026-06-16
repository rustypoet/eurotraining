namespace EuroTraining.Api.Domain.Entities;

public class Branch
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Schedule { get; set; } = string.Empty;
    public bool IsHeadquarters { get; set; }

    public ICollection<CourseSeries> Series { get; set; } = new List<CourseSeries>();
    public ICollection<Trainer> Trainers { get; set; } = new List<Trainer>();
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}
