using EuroTraining.Api.Data;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/materials")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminMaterialsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    private static readonly string[] AllowedTypes =
    {
        "application/pdf",
        "application/msword",
        "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
        "application/vnd.ms-powerpoint",
        "application/vnd.openxmlformats-officedocument.presentationml.presentation"
    };

    public AdminMaterialsController(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    [HttpGet]
    public async Task<ActionResult<List<MaterialDto>>> GetMaterials([FromQuery] int courseId)
    {
        var materials = await _db.Set<CourseMaterial>()
            .Where(m => m.CourseId == courseId)
            .OrderByDescending(m => m.UploadedAt)
            .ToListAsync();

        return materials.Select(Map).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<MaterialDto>> UploadMaterial(
        [FromForm] int courseId,
        [FromForm] string title,
        [FromForm] string? description,
        [FromForm] IFormFile file)
    {
        var course = await _db.Courses.FindAsync(courseId);
        if (course == null)
            return NotFound(new ProblemDetails { Title = "Cursul nu a fost găsit.", Status = 404 });

        if (string.IsNullOrWhiteSpace(title))
            return BadRequest(new ProblemDetails { Title = "Titlul este obligatoriu.", Status = 400 });

        if (file == null || file.Length == 0)
            return BadRequest(new ProblemDetails { Title = "Fișierul este obligatoriu.", Status = 400 });

        if (file.Length > 20 * 1024 * 1024)
            return BadRequest(new ProblemDetails { Title = "Fișierul depășește limita de 20MB.", Status = 400 });

        if (!AllowedTypes.Contains(file.ContentType))
            return BadRequest(new ProblemDetails { Title = "Tipul de fișier nu este permis. Sunt acceptate PDF, DOC, DOCX, PPT și PPTX.", Status = 400 });

        var uploadFolder = Path.Combine(_env.WebRootPath, "materials", courseId.ToString());
        Directory.CreateDirectory(uploadFolder);

        var storedName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadFolder, storedName);

        await using (var stream = System.IO.File.Create(filePath))
        {
            await file.CopyToAsync(stream);
        }

        var relativePath = Path.Combine("materials", courseId.ToString(), storedName);

        var material = new CourseMaterial
        {
            CourseId = courseId,
            Title = title,
            Description = description,
            FileName = file.FileName,
            StoragePath = relativePath,
            ContentType = file.ContentType,
            SizeBytes = file.Length,
            UploadedAt = DateTime.UtcNow
        };

        _db.Set<CourseMaterial>().Add(material);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetMaterials), new { courseId }, Map(material));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMaterial(int id)
    {
        var material = await _db.Set<CourseMaterial>().FindAsync(id);
        if (material == null)
            return NotFound(new ProblemDetails { Title = "Materialul nu a fost găsit.", Status = 404 });

        var filePath = Path.Combine(_env.WebRootPath, material.StoragePath);
        if (System.IO.File.Exists(filePath))
            System.IO.File.Delete(filePath);

        _db.Set<CourseMaterial>().Remove(material);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static MaterialDto Map(CourseMaterial m) =>
        new MaterialDto(
            m.Id, m.CourseId, m.Title, m.Description, m.FileName,
            m.ContentType, m.SizeBytes,
            "/" + m.StoragePath.Replace("\\", "/"),
            m.UploadedAt
        );
}
