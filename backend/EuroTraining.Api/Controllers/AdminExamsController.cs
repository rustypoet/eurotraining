using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/exams")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminExamsController : ControllerBase
{
    private const decimal PassingGrade = 5m;

    private readonly AppDbContext _db;
    private readonly DiplomaService _diplomaService;

    public AdminExamsController(AppDbContext db, DiplomaService diplomaService)
    {
        _db = db;
        _diplomaService = diplomaService;
    }

    [HttpGet]
    public async Task<ActionResult<List<ExamDto>>> GetExams([FromQuery] int? seriesId)
    {
        var query = _db.Exams
            .Include(x => x.CourseSeries).ThenInclude(s => s.Course)
            .Include(x => x.CourseSeries).ThenInclude(s => s.Branch)
            .AsQueryable();

        if (seriesId.HasValue)
            query = query.Where(x => x.CourseSeriesId == seriesId.Value);

        var exams = await query.OrderByDescending(x => x.ScheduledAt).ToListAsync();

        var result = new List<ExamDto>();
        foreach (var exam in exams)
        {
            var candidateCount = await _db.Enrollments.CountAsync(e =>
                e.CourseSeriesId == exam.CourseSeriesId && e.Status == EnrollmentStatus.Approved);
            var gradedCount = await _db.ExamResults.CountAsync(er => er.ExamId == exam.Id);
            var passedCount = await _db.ExamResults.CountAsync(er => er.ExamId == exam.Id && er.Passed);

            result.Add(MapExam(exam, candidateCount, gradedCount, passedCount));
        }

        return result;
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExamDetailDto>> GetExam(int id)
    {
        var exam = await _db.Exams
            .Include(x => x.CourseSeries).ThenInclude(s => s.Course)
            .Include(x => x.CourseSeries).ThenInclude(s => s.Branch)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (exam == null)
            return NotFound(new ProblemDetails { Title = "Examenul nu a fost găsit.", Status = 404 });

        var courseId = exam.CourseSeries.CourseId;

        // Candidates = students with an approved enrollment in this exam's series.
        var candidates = await _db.Enrollments
            .Where(e => e.CourseSeriesId == exam.CourseSeriesId && e.Status == EnrollmentStatus.Approved)
            .Include(e => e.Student)
            .Select(e => e.Student)
            .ToListAsync();

        var results = await _db.ExamResults.Where(er => er.ExamId == exam.Id).ToListAsync();
        var diplomas = await _db.Diplomas.Where(d => d.CourseId == courseId).ToListAsync();

        var candidateDtos = candidates
            .DistinctBy(s => s.Id)
            .OrderBy(s => s.FullName)
            .Select(s =>
            {
                var r = results.FirstOrDefault(er => er.StudentId == s.Id);
                var dip = diplomas.FirstOrDefault(d => d.StudentId == s.Id);
                return new ExamCandidateDto(
                    s.Id, s.FullName, s.Cnp,
                    r != null,
                    r?.TheoryGrade, r?.PracticeGrade, r?.FinalGrade,
                    r?.Passed ?? false,
                    dip != null, dip?.Number, dip?.VerificationCode
                );
            })
            .ToList();

        return new ExamDetailDto(
            exam.Id, exam.CourseSeriesId,
            exam.CourseSeries.Course.Name, exam.CourseSeries.Branch.Name,
            exam.CourseSeries.StartDate, exam.ScheduledAt, exam.Location, exam.CommissionInfo,
            candidateDtos.Count,
            candidateDtos.Count(c => c.HasResult),
            candidateDtos.Count(c => c.Passed),
            candidateDtos
        );
    }

    [HttpPost]
    public async Task<ActionResult<ExamDto>> CreateExam([FromBody] ExamCreateDto dto)
    {
        var series = await _db.CourseSeries
            .Include(s => s.Course)
            .Include(s => s.Branch)
            .FirstOrDefaultAsync(s => s.Id == dto.CourseSeriesId);

        if (series == null)
            return NotFound(new ProblemDetails { Title = "Seria de curs nu a fost găsită.", Status = 404 });

        var exam = new Exam
        {
            CourseSeriesId = dto.CourseSeriesId,
            ScheduledAt = DateTime.SpecifyKind(dto.ScheduledAt, DateTimeKind.Utc),
            Location = dto.Location,
            CommissionInfo = dto.CommissionInfo
        };

        _db.Exams.Add(exam);
        await _db.SaveChangesAsync();

        exam.CourseSeries = series;
        var candidateCount = await _db.Enrollments.CountAsync(e =>
            e.CourseSeriesId == exam.CourseSeriesId && e.Status == EnrollmentStatus.Approved);

        return CreatedAtAction(nameof(GetExam), new { id = exam.Id },
            MapExam(exam, candidateCount, 0, 0));
    }

    [HttpPost("{id:int}/grade")]
    public async Task<ActionResult<ExamCandidateDto>> GradeCandidate(int id, [FromBody] ExamGradeDto dto)
    {
        var exam = await _db.Exams.FindAsync(id);
        if (exam == null)
            return NotFound(new ProblemDetails { Title = "Examenul nu a fost găsit.", Status = 404 });

        var isCandidate = await _db.Enrollments.AnyAsync(e =>
            e.CourseSeriesId == exam.CourseSeriesId
            && e.StudentId == dto.StudentId
            && e.Status == EnrollmentStatus.Approved);
        if (!isCandidate)
            return BadRequest(new ProblemDetails { Title = "Cursantul nu este înscris la această serie.", Status = 400 });

        var finalGrade = Math.Round((dto.TheoryGrade + dto.PracticeGrade) / 2m, 2);
        var passed = finalGrade >= PassingGrade;

        var result = await _db.ExamResults
            .FirstOrDefaultAsync(er => er.ExamId == id && er.StudentId == dto.StudentId);

        if (result == null)
        {
            result = new ExamResult { ExamId = id, StudentId = dto.StudentId };
            _db.ExamResults.Add(result);
        }

        result.TheoryGrade = dto.TheoryGrade;
        result.PracticeGrade = dto.PracticeGrade;
        result.FinalGrade = finalGrade;
        result.Passed = passed;

        await _db.SaveChangesAsync();

        var courseId = await _db.CourseSeries
            .Where(s => s.Id == exam.CourseSeriesId)
            .Select(s => s.CourseId)
            .FirstAsync();

        var student = await _db.Students.FindAsync(dto.StudentId);
        var diploma = await _db.Diplomas
            .FirstOrDefaultAsync(d => d.StudentId == dto.StudentId && d.CourseId == courseId);

        return new ExamCandidateDto(
            student!.Id, student.FullName, student.Cnp,
            true, result.TheoryGrade, result.PracticeGrade, result.FinalGrade, result.Passed,
            diploma != null, diploma?.Number, diploma?.VerificationCode
        );
    }

    [HttpPost("{id:int}/issue-diploma")]
    public async Task<ActionResult<DiplomaDto>> IssueDiploma(int id, [FromBody] DiplomaIssueDto dto)
    {
        var exam = await _db.Exams
            .Include(x => x.CourseSeries).ThenInclude(s => s.Course)
            .Include(x => x.CourseSeries).ThenInclude(s => s.Branch)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (exam == null)
            return NotFound(new ProblemDetails { Title = "Examenul nu a fost găsit.", Status = 404 });

        var result = await _db.ExamResults
            .FirstOrDefaultAsync(er => er.ExamId == id && er.StudentId == dto.StudentId);
        if (result == null || !result.Passed)
            return BadRequest(new ProblemDetails
            {
                Title = "Diploma se poate emite doar pentru un cursant admis la examen.",
                Status = 400
            });

        var course = exam.CourseSeries.Course;
        var branch = exam.CourseSeries.Branch;

        var existing = await _db.Diplomas
            .FirstOrDefaultAsync(d => d.StudentId == dto.StudentId && d.CourseId == course.Id);
        if (existing != null)
            return BadRequest(new ProblemDetails
            {
                Title = $"Diploma a fost deja emisă (nr. {existing.Number}).",
                Status = 400
            });

        var student = await _db.Students.FindAsync(dto.StudentId);
        if (student == null)
            return NotFound(new ProblemDetails { Title = "Cursantul nu a fost găsit.", Status = 404 });

        var diploma = await _diplomaService.IssueAsync(student, course, branch);

        await NotificationOutbox.RecordAsync(
            _db,
            NotificationType.DiplomaIssued,
            NotificationChannel.Email,
            student.Email,
            "Diplomă emisă",
            $"Diploma nr. {diploma.Number} pentru cursul \"{course.Name}\" a fost emisă. " +
            $"Cod de verificare: {diploma.VerificationCode}.",
            diploma.VerificationCode);

        var dto_out = new DiplomaDto(
            diploma.Id, diploma.PublicRef, diploma.Number, diploma.SeriesNumber, diploma.VerificationCode,
            student.FullName, student.Cnp, course.Name, Labels.ForProgramType(course.ProgramType),
            diploma.CorCode, branch.Name, diploma.IssuedAt
        );

        return Created($"/api/admin/diplomas/{diploma.Id}", dto_out);
    }

    private static ExamDto MapExam(Exam exam, int candidateCount, int gradedCount, int passedCount) =>
        new ExamDto(
            exam.Id, exam.CourseSeriesId,
            exam.CourseSeries.Course.Name, exam.CourseSeries.Branch.Name,
            exam.CourseSeries.StartDate, exam.ScheduledAt, exam.Location, exam.CommissionInfo,
            candidateCount, gradedCount, passedCount
        );
}
