namespace EuroTraining.Api.Domain.Entities;

public class Invoice
{
    public int Id { get; set; }
    public int InstallmentId { get; set; }
    public Installment Installment { get; set; } = null!;
    public string Number { get; set; } = string.Empty;
    public DateTime IssuedAt { get; set; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Issued;
}
