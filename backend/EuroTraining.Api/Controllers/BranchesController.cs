using EuroTraining.Api.Data;
using EuroTraining.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/branches")]
public class BranchesController : ControllerBase
{
    private readonly AppDbContext _db;

    public BranchesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<BranchDto>>> GetBranches()
    {
        var branches = await _db.Branches.ToListAsync();

        return branches.Select(b => new BranchDto(
            b.Id, b.Name, b.City, b.Address, b.Phone, b.Email, b.Schedule, b.IsHeadquarters
        )).ToList();
    }
}
