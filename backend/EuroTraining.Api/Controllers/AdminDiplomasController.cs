using EuroTraining.Api.Data;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/diplomas")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminDiplomasController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminDiplomasController(AppDbContext db)
    {
        _db = db;
    }

    // Centralized ANC diploma register (MEX-04 / MEX-07).
    [HttpGet]
    public async Task<ActionResult<List<DiplomaDto>>> GetDiplomas([FromQuery] int? branch, [FromQuery] string? q)
    {
        var query = _db.Diplomas
            .Include(d => d.Student)
            .Include(d => d.Course)
            .Include(d => d.Branch)
            .AsQueryable();

        if (branch.HasValue)
            query = query.Where(d => d.BranchId == branch.Value);

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            query = query.Where(d =>
                d.Number.Contains(term) ||
                d.Student.FullName.Contains(term) ||
                d.Student.Cnp.Contains(term));
        }

        var diplomas = await query.OrderByDescending(d => d.IssuedAt).ThenByDescending(d => d.Id).ToListAsync();

        return diplomas.Select(Map).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DiplomaDto>> GetDiploma(int id)
    {
        var diploma = await _db.Diplomas
            .Include(d => d.Student)
            .Include(d => d.Course)
            .Include(d => d.Branch)
            .FirstOrDefaultAsync(d => d.Id == id);

        if (diploma == null)
            return NotFound(new ProblemDetails { Title = "Diploma nu a fost găsită.", Status = 404 });

        return Map(diploma);
    }

    private static DiplomaDto Map(Domain.Entities.Diploma d) =>
        new DiplomaDto(
            d.Id, d.PublicRef, d.Number, d.SeriesNumber, d.VerificationCode,
            d.Student.FullName, d.Student.Cnp, d.Course.Name,
            Labels.ForProgramType(d.Course.ProgramType),
            d.CorCode, d.Branch.Name, d.IssuedAt
        );
}
