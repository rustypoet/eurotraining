using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/leads")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminLeadsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminLeadsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<LeadDto>>> GetLeads([FromQuery] string? status)
    {
        var query = _db.Leads
            .Include(l => l.Course)
            .Include(l => l.Branch)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<LeadStatus>(status, out var statusEnum))
            query = query.Where(l => l.Status == statusEnum);

        var leads = await query.OrderByDescending(l => l.CreatedAt).ToListAsync();

        return leads.Select(l => LeadsController.MapLead(l, l.Course?.Name, l.Branch?.Name)).ToList();
    }

    [HttpPost("{id:int}/status")]
    public async Task<ActionResult<LeadDto>> UpdateLeadStatus(int id, [FromBody] LeadStatusUpdateDto dto)
    {
        var lead = await _db.Leads
            .Include(l => l.Course)
            .Include(l => l.Branch)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lead == null)
            return NotFound(new ProblemDetails { Title = "Lead-ul nu a fost găsit.", Status = 404 });

        if (!Enum.TryParse<LeadStatus>(dto.Status, out var statusEnum))
            return BadRequest(new ProblemDetails { Title = "Status invalid.", Status = 400 });

        lead.Status = statusEnum;
        if (dto.Notes != null) lead.Notes = dto.Notes;

        await _db.SaveChangesAsync();

        return LeadsController.MapLead(lead, lead.Course?.Name, lead.Branch?.Name);
    }
}
