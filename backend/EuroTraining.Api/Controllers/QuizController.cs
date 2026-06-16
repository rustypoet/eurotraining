using EuroTraining.Api.Data;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class QuizController : ControllerBase
{
    private const int QuestionCount = 10;

    private readonly AppDbContext _db;

    public QuizController(AppDbContext db)
    {
        _db = db;
    }

    // GET api/courses/{slug}/quiz — up to 10 questions, WITHOUT the correct answers.
    [HttpGet("{slug}/quiz")]
    public async Task<ActionResult<QuizDto>> GetQuiz(string slug)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Slug == slug);
        if (course == null)
            return NotFound(new ProblemDetails { Title = "Cursul nu a fost găsit.", Status = 404 });

        var questions = await _db.Set<QuizQuestion>()
            .Where(q => q.CourseId == course.Id)
            .OrderBy(q => q.Id)
            .Take(QuestionCount)
            .ToListAsync();

        var publicQuestions = questions.Select(q => new QuizQuestionPublicDto(
            q.Id,
            q.Text,
            new[] { q.OptionA, q.OptionB, q.OptionC, q.OptionD }
        )).ToList();

        return new QuizDto(course.Id, course.Name, publicQuestions);
    }

    // POST api/courses/{slug}/quiz/submit — grade the candidate's answers.
    [HttpPost("{slug}/quiz/submit")]
    public async Task<ActionResult<QuizResultDto>> SubmitQuiz(string slug, [FromBody] QuizSubmitDto dto)
    {
        var course = await _db.Courses.FirstOrDefaultAsync(c => c.Slug == slug);
        if (course == null)
            return NotFound(new ProblemDetails { Title = "Cursul nu a fost găsit.", Status = 404 });

        var answers = dto.Answers ?? new List<QuizAnswerDto>();
        var questionIds = answers.Select(a => a.QuestionId).Distinct().ToList();

        var questions = await _db.Set<QuizQuestion>()
            .Where(q => q.CourseId == course.Id && questionIds.Contains(q.Id))
            .ToDictionaryAsync(q => q.Id);

        var results = new List<QuizQuestionResultDto>();
        var correct = 0;

        foreach (var answer in answers)
        {
            if (!questions.TryGetValue(answer.QuestionId, out var question))
                continue;

            var isCorrect = answer.Selected == question.CorrectOption;
            if (isCorrect) correct++;

            results.Add(new QuizQuestionResultDto(
                question.Id,
                isCorrect,
                question.CorrectOption,
                question.Explanation
            ));
        }

        return new QuizResultDto(results.Count, correct, results);
    }
}
