namespace EuroTraining.Api.Domain.Entities;

public class CourseSeries
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public Course Course { get; set; } = null!;
    public int BranchId { get; set; }
    public Branch Branch { get; set; } = null!;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public int Capacity { get; set; }
    public int SeatsTaken { get; set; }
    public SeriesStatus Status { get; set; }
    public int? TrainerId { get; set; }
    public Trainer? Trainer { get; set; }

    public int SeatsAvailable => Capacity - SeatsTaken;
}
