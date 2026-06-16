using EuroTraining.Api.Data;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/verify")]
public class VerifyController : ControllerBase
{
    private readonly AppDbContext _db;

    public VerifyController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("{verificationCode}")]
    public async Task<ActionResult<DiplomaVerificationDto>> Verify(string verificationCode)
    {
        var diploma = await _db.Diplomas
            .Include(d => d.Student)
            .Include(d => d.Course)
            .FirstOrDefaultAsync(d => d.VerificationCode == verificationCode);

        if (diploma == null)
            return Ok(new DiplomaVerificationDto(false, null, null, null, null, null, null, null));

        return Ok(new DiplomaVerificationDto(
            true,
            diploma.Student.FullName,
            diploma.Course.Name,
            Labels.ForProgramType(diploma.Course.ProgramType),
            diploma.SeriesNumber,
            diploma.Number,
            diploma.IssuedAt,
            diploma.CorCode
        ));
    }
}
