using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/leads")]
public class LeadsController : ControllerBase
{
    private readonly AppDbContext _db;

    public LeadsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<ActionResult<LeadDto>> CreateLead([FromBody] LeadCreateDto dto)
    {
        var lead = new Lead
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            CourseId = dto.CourseId,
            BranchId = dto.BranchId,
            Message = dto.Message,
            Status = LeadStatus.Interesat,
            CreatedAt = DateTime.UtcNow
        };

        _db.Leads.Add(lead);
        await _db.SaveChangesAsync();

        // Load nav props for response
        string? courseName = null;
        string? branchName = null;
        if (lead.CourseId.HasValue)
            courseName = (await _db.Courses.FindAsync(lead.CourseId.Value))?.Name;
        if (lead.BranchId.HasValue)
            branchName = (await _db.Branches.FindAsync(lead.BranchId.Value))?.Name;

        return CreatedAtAction(nameof(CreateLead), MapLead(lead, courseName, branchName));
    }

    public static LeadDto MapLead(Lead l, string? courseName, string? branchName) =>
        new LeadDto(
            l.Id, l.FullName, l.Email, l.Phone,
            courseName, branchName,
            l.Message,
            l.Status.ToString(), Labels.ForLeadStatus(l.Status),
            l.Notes, l.CreatedAt
        );
}
