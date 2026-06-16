using System.ComponentModel.DataAnnotations;

namespace EuroTraining.Api.Dtos;

// --- Public (candidate-facing) ---

// Options = [OptionA, OptionB, OptionC, OptionD]; the correct answer is NOT exposed.
public record QuizQuestionPublicDto(
    int Id,
    string Text,
    string[] Options
);

public record QuizDto(
    int CourseId,
    string CourseName,
    List<QuizQuestionPublicDto> Questions
);

public record QuizAnswerDto(
    int QuestionId,
    int Selected
);

public record QuizSubmitDto(
    List<QuizAnswerDto> Answers
);

public record QuizQuestionResultDto(
    int QuestionId,
    bool IsCorrect,
    int CorrectOption,
    string? Explanation
);

public record QuizResultDto(
    int Total,
    int Correct,
    List<QuizQuestionResultDto> Results
);

// --- Admin (question-bank management) ---

public record QuizQuestionAdminDto(
    int Id,
    int CourseId,
    string Text,
    string OptionA,
    string OptionB,
    string OptionC,
    string OptionD,
    int CorrectOption,
    string? Explanation
);

public record QuizQuestionCreateDto(
    [Required] int CourseId,
    [Required] string Text,
    [Required] string OptionA,
    [Required] string OptionB,
    [Required] string OptionC,
    [Required] string OptionD,
    [Range(1, 4)] int CorrectOption,
    string? Explanation
);
