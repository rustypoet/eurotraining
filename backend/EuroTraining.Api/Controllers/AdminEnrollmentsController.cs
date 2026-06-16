using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/enrollments")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminEnrollmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly PaymentPlanService _paymentPlanService;

    public AdminEnrollmentsController(AppDbContext db, PaymentPlanService paymentPlanService)
    {
        _db = db;
        _paymentPlanService = paymentPlanService;
    }

    [HttpGet]
    public async Task<ActionResult<List<EnrollmentAdminDto>>> GetEnrollments([FromQuery] string? status)
    {
        var query = _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Course)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Branch)
            .Include(e => e.Documents)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<EnrollmentStatus>(status, out var statusEnum))
            query = query.Where(e => e.Status == statusEnum);

        var enrollments = await query.OrderByDescending(e => e.CreatedAt).ToListAsync();

        return enrollments.Select(MapEnrollment).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EnrollmentAdminDto>> GetEnrollment(int id)
    {
        var enrollment = await _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Course)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Branch)
            .Include(e => e.Documents)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            return NotFound(new ProblemDetails { Title = "Înscrierea nu a fost găsită.", Status = 404 });

        return MapEnrollment(enrollment);
    }

    [HttpPost("{id:int}/approve")]
    public async Task<ActionResult<EnrollmentAdminDto>> ApproveEnrollment(int id)
    {
        var enrollment = await _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Course)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Branch)
            .Include(e => e.Documents)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            return NotFound(new ProblemDetails { Title = "Înscrierea nu a fost găsită.", Status = 404 });

        enrollment.Status = EnrollmentStatus.Approved;
        enrollment.DecidedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        // Create payment plan
        await _paymentPlanService.CreatePlanAsync(enrollment, enrollment.CourseSeries.Course);

        await NotificationOutbox.RecordAsync(
            _db,
            NotificationType.EnrollmentApproved,
            NotificationChannel.Email,
            enrollment.Student.Email,
            "Înscriere aprobată",
            $"Înscrierea dumneavoastră la cursul \"{enrollment.CourseSeries.Course.Name}\" a fost aprobată. " +
            "A fost generat un plan de plată cu ratele aferente.",
            enrollment.PublicRef.ToString());

        // Reload
        await _db.Entry(enrollment).ReloadAsync();

        return MapEnrollment(enrollment);
    }

    [HttpPost("{id:int}/reject")]
    public async Task<ActionResult<EnrollmentAdminDto>> RejectEnrollment(int id, [FromBody] EnrollmentRejectDto dto)
    {
        var enrollment = await _db.Enrollments
            .Include(e => e.Student)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Course)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Branch)
            .Include(e => e.Documents)
            .Include(e => e.Voucher)
            .FirstOrDefaultAsync(e => e.Id == id);

        if (enrollment == null)
            return NotFound(new ProblemDetails { Title = "Înscrierea nu a fost găsită.", Status = 404 });

        enrollment.Status = EnrollmentStatus.Rejected;
        enrollment.RejectionReason = dto.Reason;
        enrollment.DecidedAt = DateTime.UtcNow;

        // Free a seat if it was taken
        if (enrollment.CourseSeries.SeatsTaken > 0)
            enrollment.CourseSeries.SeatsTaken--;

        // Release the reserved voucher use back to the pool.
        if (enrollment.Voucher != null)
        {
            if (enrollment.Voucher.UsedCount > 0)
                enrollment.Voucher.UsedCount--;
            if (enrollment.Voucher.Status == VoucherStatus.Used && enrollment.Voucher.UsedCount < enrollment.Voucher.MaxUses)
                enrollment.Voucher.Status = VoucherStatus.Active;
        }

        await _db.SaveChangesAsync();

        await NotificationOutbox.RecordAsync(
            _db,
            NotificationType.EnrollmentRejected,
            NotificationChannel.Email,
            enrollment.Student.Email,
            "Înscriere respinsă",
            $"Înscrierea dumneavoastră la cursul \"{enrollment.CourseSeries.Course.Name}\" a fost respinsă. " +
            $"Motiv: {enrollment.RejectionReason}",
            enrollment.PublicRef.ToString());

        return MapEnrollment(enrollment);
    }

    private static EnrollmentAdminDto MapEnrollment(Domain.Entities.Enrollment e) =>
        new EnrollmentAdminDto(
            e.Id,
            e.PublicRef,
            e.Status.ToString(),
            Labels.ForEnrollmentStatus(e.Status),
            new StudentInfoDto(
                e.Student.FullName,
                e.Student.Cnp,
                e.Student.Email,
                e.Student.Phone,
                e.Student.EducationLevel.ToString(),
                Labels.ForEducationLevel(e.Student.EducationLevel),
                e.Student.Address
            ),
            e.CourseSeries.Course.Name,
            e.CourseSeries.Branch.Name,
            e.CourseSeries.StartDate,
            e.ConsentGdpr,
            e.CreatedAt,
            e.RejectionReason,
            e.Documents.Select(d => new DocumentDto(
                d.Id, d.Type.ToString(), d.FileName, d.ContentType, d.SizeBytes, d.Status.ToString(), d.UploadedAt
            )).ToList()
        );
}
