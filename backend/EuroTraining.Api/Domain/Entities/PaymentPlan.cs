namespace EuroTraining.Api.Domain.Entities;

public class PaymentPlan
{
    public int Id { get; set; }
    public int EnrollmentId { get; set; }
    public Enrollment Enrollment { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public decimal DownPayment { get; set; }
    public int InstallmentCount { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<Installment> Installments { get; set; } = new List<Installment>();
}
