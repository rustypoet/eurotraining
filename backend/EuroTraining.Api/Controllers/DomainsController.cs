using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/domains")]
public class DomainsController : ControllerBase
{
    private readonly AppDbContext _db;

    public DomainsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<DomainDto>>> GetDomains()
    {
        var courseCounts = await _db.Courses
            .Where(c => c.IsActive)
            .GroupBy(c => c.Domain)
            .Select(g => new { Domain = g.Key, Count = g.Count() })
            .ToListAsync();

        var allDomains = Enum.GetValues<CourseDomain>();

        return allDomains.Select(d =>
        {
            var count = courseCounts.FirstOrDefault(c => c.Domain == d)?.Count ?? 0;
            return new DomainDto(d.ToString(), Labels.ForDomain(d), count);
        }).ToList();
    }
}
