using EuroTraining.Api.Data;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class MaterialsController : ControllerBase
{
    private readonly AppDbContext _db;

    public MaterialsController(AppDbContext db)
    {
        _db = db;
    }

    // Public listing of didactic materials for a course.
    // NOTE (MCD-01): in production downloads should be gated by an authenticated,
    // enrolled student. For the MVP the listing and download links are public.
    [HttpGet("{slug}/materials")]
    public async Task<ActionResult<List<MaterialDto>>> GetCourseMaterials(string slug)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Slug == slug);
        if (course == null)
            return NotFound(new ProblemDetails { Title = "Cursul nu a fost găsit.", Status = 404 });

        var materials = await _db.Set<CourseMaterial>()
            .Where(m => m.CourseId == course.Id)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        return materials.Select(m => new MaterialDto(
            m.Id, m.CourseId, m.Title, m.Description, m.FileName,
            m.ContentType, m.SizeBytes,
            "/" + m.StoragePath.Replace("\\", "/"),
            m.UploadedAt
        )).ToList();
    }
}
