using EuroTraining.Api.Data;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/quiz-questions")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminQuizController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminQuizController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<QuizQuestionAdminDto>>> GetQuestions([FromQuery] int? courseId)
    {
        var query = _db.Set<QuizQuestion>().AsQueryable();
        if (courseId.HasValue)
            query = query.Where(q => q.CourseId == courseId.Value);

        var questions = await query
            .OrderBy(q => q.Id)
            .ToListAsync();

        return questions.Select(MapAdmin).ToList();
    }

    [HttpPost]
    public async Task<ActionResult<QuizQuestionAdminDto>> CreateQuestion([FromBody] QuizQuestionCreateDto dto)
    {
        var course = await _db.Courses.FindAsync(dto.CourseId);
        if (course == null)
            return NotFound(new ProblemDetails { Title = "Cursul nu a fost găsit.", Status = 404 });

        if (dto.CorrectOption < 1 || dto.CorrectOption > 4)
            return BadRequest(new ProblemDetails { Title = "Răspunsul corect trebuie să fie între 1 și 4.", Status = 400 });

        var question = new QuizQuestion
        {
            CourseId = dto.CourseId,
            Text = dto.Text,
            OptionA = dto.OptionA,
            OptionB = dto.OptionB,
            OptionC = dto.OptionC,
            OptionD = dto.OptionD,
            CorrectOption = dto.CorrectOption,
            Explanation = dto.Explanation
        };

        _db.Set<QuizQuestion>().Add(question);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetQuestions), new { courseId = question.CourseId }, MapAdmin(question));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteQuestion(int id)
    {
        var question = await _db.Set<QuizQuestion>().FindAsync(id);
        if (question == null)
            return NotFound(new ProblemDetails { Title = "Întrebarea nu a fost găsită.", Status = 404 });

        _db.Set<QuizQuestion>().Remove(question);
        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static QuizQuestionAdminDto MapAdmin(QuizQuestion q) =>
        new QuizQuestionAdminDto(
            q.Id, q.CourseId, q.Text,
            q.OptionA, q.OptionB, q.OptionC, q.OptionD,
            q.CorrectOption, q.Explanation
        );
}
