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
[Route("api/admin/series")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminSeriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminSeriesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<CourseSeriesDto>>> GetSeries()
    {
        var series = await _db.CourseSeries
            .Include(s => s.Course)
            .Include(s => s.Branch)
            .Include(s => s.Trainer)
            .OrderByDescending(s => s.StartDate)
            .ToListAsync();

        return series.Select(s => new CourseSeriesDto(
            s.Id, s.CourseId, s.Course.Name,
            s.BranchId, s.Branch.Name,
            s.StartDate, s.EndDate,
            s.Capacity, s.SeatsTaken, s.Capacity - s.SeatsTaken,
            s.Status.ToString(), Labels.ForSeriesStatus(s.Status),
            s.Trainer?.FullName
        )).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<CourseSeriesDto>> CreateSeries([FromBody] SeriesCreateDto dto)
    {
        var course = await _db.Courses.FindAsync(dto.CourseId);
        if (course == null)
            return NotFound(new ProblemDetails { Title = "Cursul nu a fost găsit.", Status = 404 });

        var branch = await _db.Branches.FindAsync(dto.BranchId);
        if (branch == null)
            return NotFound(new ProblemDetails { Title = "Sediul nu a fost găsit.", Status = 404 });

        Trainer? trainer = null;
        if (dto.TrainerId.HasValue)
        {
            trainer = await _db.Trainers.FindAsync(dto.TrainerId.Value);
            if (trainer == null)
                return NotFound(new ProblemDetails { Title = "Formatorul nu a fost găsit.", Status = 404 });
        }

        var series = new CourseSeries
        {
            CourseId = dto.CourseId,
            BranchId = dto.BranchId,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Capacity = dto.Capacity,
            SeatsTaken = 0,
            Status = SeriesStatus.Open,
            TrainerId = dto.TrainerId
        };

        _db.CourseSeries.Add(series);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSeries), new CourseSeriesDto(
            series.Id, series.CourseId, course.Name,
            series.BranchId, branch.Name,
            series.StartDate, series.EndDate,
            series.Capacity, series.SeatsTaken, series.Capacity,
            series.Status.ToString(), Labels.ForSeriesStatus(series.Status),
            trainer?.FullName
        ));
    }
}
