namespace EuroTraining.Api.Domain.Entities;

public class Enrollment
{
    public int Id { get; set; }
    public Guid PublicRef { get; set; }
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;
    public int CourseSeriesId { get; set; }
    public CourseSeries CourseSeries { get; set; } = null!;
    public EnrollmentStatus Status { get; set; } = EnrollmentStatus.Pending;
    public bool ConsentGdpr { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DecidedAt { get; set; }

    // Optional voucher applied at enrollment (campaign 50% etc.)
    public int? VoucherId { get; set; }
    public Voucher? Voucher { get; set; }
    public int DiscountPercent { get; set; }

    public ICollection<EnrollmentDocument> Documents { get; set; } = new List<EnrollmentDocument>();
    public PaymentPlan? PaymentPlan { get; set; }
}
