using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/enrollments")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public EnrollmentsController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpPost]
    public async Task<ActionResult<EnrollmentCreatedDto>> CreateEnrollment([FromBody] EnrollmentCreateDto dto)
    {
        if (!dto.ConsentGdpr)
            return BadRequest(new ProblemDetails { Title = "Consimțământul GDPR este obligatoriu.", Status = 400 });

        if (!Enum.TryParse<EducationLevel>(dto.EducationLevel, out var eduLevel))
            return BadRequest(new ProblemDetails { Title = "Nivel de educație invalid.", Status = 400 });

        var series = await _db.CourseSeries
            .Include(s => s.Course)
            .FirstOrDefaultAsync(s => s.Id == dto.CourseSeriesId);

        if (series == null)
            return NotFound(new ProblemDetails { Title = "Seria nu a fost găsită.", Status = 404 });

        // Optional voucher: validate and reserve a use.
        Voucher? voucher = null;
        if (!string.IsNullOrWhiteSpace(dto.VoucherCode))
        {
            var code = dto.VoucherCode.Trim().ToUpperInvariant();
            voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Code == code);
            var (usable, message) = VoucherPolicy.Evaluate(voucher, DateOnly.FromDateTime(DateTime.UtcNow));
            if (!usable)
                return BadRequest(new ProblemDetails { Title = message, Status = 400 });
        }

        var student = new Student
        {
            FullName = dto.FullName,
            Cnp = dto.Cnp,
            Email = dto.Email,
            Phone = dto.Phone,
            EducationLevel = eduLevel,
            Address = dto.Address,
            CreatedAt = DateTime.UtcNow
        };
        _db.Students.Add(student);
        await _db.SaveChangesAsync();

        var isFull = series.SeatsTaken >= series.Capacity;
        var status = isFull ? EnrollmentStatus.Waitlisted : EnrollmentStatus.Pending;

        var enrollment = new Enrollment
        {
            PublicRef = Guid.NewGuid(),
            StudentId = student.Id,
            CourseSeriesId = series.Id,
            Status = status,
            ConsentGdpr = dto.ConsentGdpr,
            CreatedAt = DateTime.UtcNow,
            VoucherId = voucher?.Id,
            DiscountPercent = voucher?.DiscountPercent ?? 0
        };

        if (!isFull)
            series.SeatsTaken++;

        if (voucher != null)
        {
            voucher.UsedCount++;
            if (voucher.UsedCount >= voucher.MaxUses)
                voucher.Status = VoucherStatus.Used;
        }

        _db.Enrollments.Add(enrollment);
        await _db.SaveChangesAsync();

        await NotificationOutbox.RecordAsync(
            _db,
            NotificationType.EnrollmentReceived,
            NotificationChannel.Email,
            student.Email,
            "Confirmare înscriere",
            $"Înscrierea dumneavoastră la cursul \"{series.Course.Name}\" a fost primită. " +
            $"Puteți urmări statusul folosind referința {enrollment.PublicRef}.",
            enrollment.PublicRef.ToString());

        return CreatedAtAction(nameof(GetEnrollmentStatus), new { publicRef = enrollment.PublicRef },
            new EnrollmentCreatedDto(enrollment.PublicRef, enrollment.Status.ToString(), Labels.ForEnrollmentStatus(enrollment.Status)));
    }

    [HttpGet("{publicRef:guid}")]
    public async Task<ActionResult<EnrollmentStatusDto>> GetEnrollmentStatus(Guid publicRef)
    {
        var enrollment = await _db.Enrollments
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Course)
            .Include(e => e.CourseSeries)
                .ThenInclude(s => s.Branch)
            .Include(e => e.PaymentPlan)
                .ThenInclude(pp => pp != null ? pp.Installments : null)
            .FirstOrDefaultAsync(e => e.PublicRef == publicRef);

        if (enrollment == null)
            return NotFound(new ProblemDetails { Title = "Înscrierea nu a fost găsită.", Status = 404 });

        PaymentPlanDto? paymentPlanDto = null;
        if (enrollment.PaymentPlan != null)
        {
            paymentPlanDto = new PaymentPlanDto(
                enrollment.PaymentPlan.Id,
                enrollment.PaymentPlan.TotalAmount,
                enrollment.PaymentPlan.DownPayment,
                enrollment.PaymentPlan.InstallmentCount,
                enrollment.PaymentPlan.Installments.OrderBy(i => i.Sequence).Select(i => new InstallmentDto(
                    i.Id, i.Sequence, i.Amount, i.DueDate,
                    i.Status.ToString(), Labels.ForInstallmentStatus(i.Status),
                    i.PaidAt
                )).ToList()
            );
        }

        return new EnrollmentStatusDto(
            enrollment.PublicRef,
            enrollment.Status.ToString(),
            Labels.ForEnrollmentStatus(enrollment.Status),
            enrollment.CourseSeries.Course.Name,
            enrollment.CourseSeries.Branch.Name,
            enrollment.CourseSeries.StartDate,
            enrollment.CreatedAt,
            enrollment.RejectionReason,
            paymentPlanDto,
            enrollment.DiscountPercent
        );
    }

    [HttpPost("{publicRef:guid}/documents")]
    public async Task<ActionResult<DocumentDto>> UploadDocument(
        Guid publicRef,
        [FromForm] IFormFile file,
        [FromForm] string type)
    {
        var enrollment = await _db.Enrollments
            .FirstOrDefaultAsync(e => e.PublicRef == publicRef);

        if (enrollment == null)
            return NotFound(new ProblemDetails { Title = "Înscrierea nu a fost găsită.", Status = 404 });

        if (file.Length > 5 * 1024 * 1024)
            return BadRequest(new ProblemDetails { Title = "Fișierul depășește limita de 5MB.", Status = 400 });

        var allowedTypes = new[] { "application/pdf", "image/jpeg", "image/png" };
        if (!allowedTypes.Contains(file.ContentType))
            return BadRequest(new ProblemDetails { Title = "Tipul de fișier nu este permis. Sunt acceptate PDF, JPG și PNG.", Status = 400 });

        if (!Enum.TryParse<DocumentType>(type, out var docType))
            return BadRequest(new ProblemDetails { Title = "Tipul documentului este invalid.", Status = 400 });

        var uploadFolder = Path.Combine(_env.WebRootPath, "uploads", publicRef.ToString());
        Directory.CreateDirectory(uploadFolder);

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadFolder, fileName);

        await using var stream = System.IO.File.Create(filePath);
        await file.CopyToAsync(stream);

        var relativePath = Path.Combine("uploads", publicRef.ToString(), fileName);

        var doc = new EnrollmentDocument
        {
            EnrollmentId = enrollment.Id,
            Type = docType,
            FileName = file.FileName,
            StoragePath = relativePath,
            ContentType = file.ContentType,
            SizeBytes = file.Length,
            Status = DocumentStatus.Pending,
            UploadedAt = DateTime.UtcNow
        };

        _db.EnrollmentDocuments.Add(doc);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(UploadDocument), new { publicRef },
            new DocumentDto(doc.Id, doc.Type.ToString(), doc.FileName, doc.ContentType, doc.SizeBytes, doc.Status.ToString(), doc.UploadedAt));
    }
}
