using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CoursesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<CourseListItemDto>>> GetCourses(
        [FromQuery] string? domain,
        [FromQuery] int? branch,
        [FromQuery] string? programType,
        [FromQuery] string? q)
    {
        var query = _db.Courses
            .Include(c => c.Series)
            .AsQueryable();

        query = query.Where(c => c.IsActive);

        if (!string.IsNullOrWhiteSpace(domain) && Enum.TryParse<CourseDomain>(domain, out var domainEnum))
            query = query.Where(c => c.Domain == domainEnum);

        if (!string.IsNullOrWhiteSpace(programType) && Enum.TryParse<ProgramType>(programType, out var ptEnum))
            query = query.Where(c => c.ProgramType == ptEnum);

        if (branch.HasValue)
            query = query.Where(c => c.Series.Any(s => s.BranchId == branch.Value));

        if (!string.IsNullOrWhiteSpace(q))
        {
            var ql = q.ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(ql) ||
                c.ShortDescription.ToLower().Contains(ql) ||
                c.Description.ToLower().Contains(ql));
        }

        var courses = await query.ToListAsync();

        return courses.Select(c =>
        {
            var openSeries = c.Series.Where(s => s.Status == SeriesStatus.Open || s.Status == SeriesStatus.InProgress).ToList();
            return new CourseListItemDto(
                c.Id, c.Slug, c.Name,
                c.Domain.ToString(), Labels.ForDomain(c.Domain),
                c.DurationLabel,
                c.ProgramType.ToString(), Labels.ForProgramType(c.ProgramType),
                c.StudyRequirement.ToString(), Labels.ForEducationLevel(c.StudyRequirement),
                c.Price, c.DownPayment, c.InstallmentCount,
                c.ShortDescription, c.IsActive,
                openSeries.Count,
                openSeries.Count > 0 ? openSeries.Min(s => s.Capacity - s.SeatsTaken) : 0
            );
        }).ToList();
    }

    [HttpGet("{slug}")]
    public async Task<ActionResult<CourseDetailDto>> GetCourse(string slug)
    {
        var course = await _db.Courses
            .Include(c => c.Series)
                .ThenInclude(s => s.Branch)
            .Include(c => c.Series)
                .ThenInclude(s => s.Trainer)
            .FirstOrDefaultAsync(c => c.Slug == slug);

        if (course == null)
            return NotFound(new ProblemDetails { Title = "Cursul nu a fost găsit.", Status = 404 });

        var openSeries = course.Series
            .Where(s => s.Status == SeriesStatus.Open || s.Status == SeriesStatus.InProgress)
            .ToList();

        var installmentAmount = course.InstallmentCount > 0
            ? Math.Round((course.Price - course.DownPayment) / course.InstallmentCount, 2)
            : 0;

        return new CourseDetailDto(
            course.Id, course.Slug, course.Name,
            course.Domain.ToString(), Labels.ForDomain(course.Domain),
            course.DurationLabel,
            course.ProgramType.ToString(), Labels.ForProgramType(course.ProgramType),
            course.StudyRequirement.ToString(), Labels.ForEducationLevel(course.StudyRequirement),
            course.Price, course.DownPayment, course.InstallmentCount,
            course.ShortDescription, course.IsActive,
            openSeries.Count,
            openSeries.Count > 0 ? openSeries.Min(s => s.Capacity - s.SeatsTaken) : 0,
            course.CorCode,
            course.Description,
            course.TheoryHours, course.PracticeHours,
            course.Competencies,
            installmentAmount,
            course.Series.Select(s => MapSeries(s, course.Name)).ToList()
        );
    }

    [HttpGet("{id:int}/series")]
    public async Task<ActionResult<List<CourseSeriesDto>>> GetCourseSeries(int id)
    {
        var course = await _db.Courses.FindAsync(id);
        if (course == null)
            return NotFound(new ProblemDetails { Title = "Cursul nu a fost găsit.", Status = 404 });

        var series = await _db.CourseSeries
            .Include(s => s.Branch)
            .Include(s => s.Trainer)
            .Where(s => s.CourseId == id &&
                (s.Status == SeriesStatus.Open || s.Status == SeriesStatus.InProgress))
            .ToListAsync();

        return series.Select(s => MapSeries(s, course.Name)).ToList();
    }

    private static CourseSeriesDto MapSeries(Domain.Entities.CourseSeries s, string courseName) =>
        new CourseSeriesDto(
            s.Id, s.CourseId, courseName,
            s.BranchId, s.Branch?.Name ?? "",
            s.StartDate, s.EndDate,
            s.Capacity, s.SeatsTaken, s.Capacity - s.SeatsTaken,
            s.Status.ToString(), Labels.ForSeriesStatus(s.Status),
            s.Trainer?.FullName
        );
}
