using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;

namespace EuroTraining.Api.Services;

public class PaymentPlanService
{
    private readonly AppDbContext _db;

    public PaymentPlanService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<PaymentPlan> CreatePlanAsync(Enrollment enrollment, Course course)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);

        // Apply any voucher discount captured on the enrollment.
        var factor = (100m - enrollment.DiscountPercent) / 100m;
        var totalAmount = Math.Round(course.Price * factor, 2);
        var downPayment = Math.Round(course.DownPayment * factor, 2);
        var installmentCount = course.InstallmentCount;

        var plan = new PaymentPlan
        {
            EnrollmentId = enrollment.Id,
            TotalAmount = totalAmount,
            DownPayment = downPayment,
            InstallmentCount = installmentCount,
            CreatedAt = DateTime.UtcNow,
            Installments = new List<Installment>()
        };

        // Sequence 0 = avans / down payment
        plan.Installments.Add(new Installment
        {
            Sequence = 0,
            Amount = downPayment,
            DueDate = today,
            Status = InstallmentStatus.Pending
        });

        // Remaining installments
        var remaining = totalAmount - downPayment;
        var perInstallment = Math.Round(remaining / installmentCount, 2);
        var totalSoFar = downPayment;

        for (int i = 1; i <= installmentCount; i++)
        {
            decimal amount;
            if (i == installmentCount)
            {
                // Last installment absorbs rounding
                amount = totalAmount - totalSoFar;
            }
            else
            {
                amount = perInstallment;
                totalSoFar += perInstallment;
            }

            plan.Installments.Add(new Installment
            {
                Sequence = i,
                Amount = amount,
                DueDate = today.AddMonths(i),
                Status = InstallmentStatus.Pending
            });
        }

        _db.PaymentPlans.Add(plan);
        await _db.SaveChangesAsync();

        return plan;
    }

    public async Task<Invoice> MarkPaidAsync(Installment installment, PaymentMethod method)
    {
        installment.Status = InstallmentStatus.Paid;
        installment.PaidAt = DateTime.UtcNow;
        installment.PaymentMethod = method;

        // Generate invoice number: ET-{year}-{6-digit counter}
        var year = DateTime.UtcNow.Year;
        var count = await Task.FromResult(_db.Invoices.Count()) + 1;
        var invoiceNumber = $"ET-{year}-{count:D6}";

        var invoice = new Invoice
        {
            InstallmentId = installment.Id,
            Number = invoiceNumber,
            IssuedAt = DateTime.UtcNow,
            Amount = installment.Amount,
            Status = InvoiceStatus.Issued
        };

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();

        return invoice;
    }
}
