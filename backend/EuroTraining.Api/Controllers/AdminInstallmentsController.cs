using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/installments")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminInstallmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PaymentPlanService _paymentPlanService;

    public AdminInstallmentsController(AppDbContext db, PaymentPlanService paymentPlanService)
    {
        _db = db;
        _paymentPlanService = paymentPlanService;
    }

    [HttpGet]
    public async Task<ActionResult<List<InstallmentRowDto>>> GetInstallments([FromQuery] string? status)
    {
        var query = _db.Installments
            .Include(i => i.PaymentPlan)
                .ThenInclude(pp => pp.Enrollment)
                    .ThenInclude(e => e.Student)
            .Include(i => i.PaymentPlan)
                .ThenInclude(pp => pp.Enrollment)
                    .ThenInclude(e => e.CourseSeries)
                        .ThenInclude(s => s.Course)
            .Include(i => i.PaymentPlan)
                .ThenInclude(pp => pp.Enrollment)
                    .ThenInclude(e => e.CourseSeries)
                        .ThenInclude(s => s.Branch)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<InstallmentStatus>(status, out var statusEnum))
            query = query.Where(i => i.Status == statusEnum);

        var installments = await query.OrderBy(i => i.DueDate).ToListAsync();

        return installments.Select(i => new InstallmentRowDto(
            i.Id,
            i.PaymentPlan.Enrollment.PublicRef,
            i.PaymentPlan.Enrollment.Student.FullName,
            i.PaymentPlan.Enrollment.CourseSeries.Course.Name,
            i.PaymentPlan.Enrollment.CourseSeries.Branch.Name,
            i.Sequence,
            i.Amount,
            i.DueDate,
            i.Status.ToString(),
            Labels.ForInstallmentStatus(i.Status),
            i.PaidAt
        )).ToList();
    }

    [HttpPost("{id:int}/pay")]
    public async Task<ActionResult<InstallmentDto>> PayInstallment(int id, [FromBody] InstallmentPayDto dto)
    {
        var installment = await _db.Installments.FindAsync(id);
        if (installment == null)
            return NotFound(new ProblemDetails { Title = "Rata nu a fost găsită.", Status = 404 });

        if (installment.Status == InstallmentStatus.Paid)
            return BadRequest(new ProblemDetails { Title = "Rata a fost deja plătită.", Status = 400 });

        if (!Enum.TryParse<PaymentMethod>(dto.Method, out var method))
            return BadRequest(new ProblemDetails { Title = "Metodă de plată invalidă.", Status = 400 });

        var invoice = await _paymentPlanService.MarkPaidAsync(installment, method);

        // Installment was loaded without includes — fetch the recipient via a minimal projection.
        var recipient = await _db.Installments
            .Where(i => i.Id == id)
            .Select(i => new
            {
                Email = i.PaymentPlan.Enrollment.Student.Email,
                CourseName = i.PaymentPlan.Enrollment.CourseSeries.Course.Name,
                i.PaymentPlan.Enrollment.PublicRef
            })
            .FirstAsync();

        await NotificationOutbox.RecordAsync(
            _db,
            NotificationType.InstallmentPaid,
            NotificationChannel.Email,
            recipient.Email,
            "Confirmare plată rată",
            $"Plata în valoare de {installment.Amount} lei pentru cursul \"{recipient.CourseName}\" a fost înregistrată. " +
            $"Factură: {invoice.Number}.",
            recipient.PublicRef.ToString());

        return new InstallmentDto(
            installment.Id,
            installment.Sequence,
            installment.Amount,
            installment.DueDate,
            installment.Status.ToString(),
            Labels.ForInstallmentStatus(installment.Status),
            installment.PaidAt
        );
    }
}
