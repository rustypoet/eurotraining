using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminDashboardController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminDashboardController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        var now = DateTime.UtcNow;
        var startOfMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc);

        var totalCourses = await _db.Courses.CountAsync(c => c.IsActive);
        var activeSeries = await _db.CourseSeries.CountAsync(s =>
            s.Status == SeriesStatus.Open || s.Status == SeriesStatus.InProgress);
        var pendingEnrollments = await _db.Enrollments.CountAsync(e => e.Status == EnrollmentStatus.Pending);
        var approvedThisMonth = await _db.Enrollments.CountAsync(e =>
            e.Status == EnrollmentStatus.Approved && e.DecidedAt >= startOfMonth);
        var totalStudents = await _db.Students.CountAsync();
        var totalLeads = await _db.Leads.CountAsync();
        var overdueInstallments = await _db.Installments.CountAsync(i => i.Status == InstallmentStatus.Overdue);

        var revenueThisMonth = await _db.Installments
            .Where(i => i.Status == InstallmentStatus.Paid && i.PaidAt >= startOfMonth)
            .SumAsync(i => (decimal?)i.Amount) ?? 0;

        var leadsByStatus = await _db.Leads
            .GroupBy(l => l.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        return Ok(new DashboardDto(
            totalCourses, activeSeries, pendingEnrollments, approvedThisMonth,
            totalStudents, totalLeads, overdueInstallments, revenueThisMonth,
            new LeadsByStatusDto(
                leadsByStatus.FirstOrDefault(l => l.Status == LeadStatus.Interesat)?.Count ?? 0,
                leadsByStatus.FirstOrDefault(l => l.Status == LeadStatus.Contactat)?.Count ?? 0,
                leadsByStatus.FirstOrDefault(l => l.Status == LeadStatus.Inscris)?.Count ?? 0,
                leadsByStatus.FirstOrDefault(l => l.Status == LeadStatus.Abandonat)?.Count ?? 0
            )
        ));
    }
}
