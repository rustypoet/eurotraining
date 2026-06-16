using EuroTraining.Api.Data;
using EuroTraining.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Services;

/// <summary>
/// Issues ANC diplomas with centralized per-branch + per-year numbering
/// (MEX-03 / MEX-04) and a unique public verification code used in the QR URL (MEX-05).
/// </summary>
public class DiplomaService
{
    private readonly AppDbContext _db;

    public DiplomaService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<Diploma> IssueAsync(Student student, Course course, Branch branch)
    {
        var year = DateTime.UtcNow.Year;
        var code = BranchCode(branch);

        // Sequential numbering scoped to branch + year (centralized ANC register).
        var prefix = $"ET-{code}-{year}-";
        var seq = await _db.Diplomas.CountAsync(d => d.BranchId == branch.Id && d.Number.StartsWith(prefix)) + 1;

        var diploma = new Diploma
        {
            PublicRef = Guid.NewGuid(),
            StudentId = student.Id,
            CourseId = course.Id,
            BranchId = branch.Id,
            SeriesNumber = $"{code}-{year}",
            Number = $"{prefix}{seq:D4}",
            CorCode = course.CorCode,
            IssuedAt = DateOnly.FromDateTime(DateTime.UtcNow),
            VerificationCode = await GenerateVerificationCodeAsync()
        };

        _db.Diplomas.Add(diploma);
        await _db.SaveChangesAsync();

        return diploma;
    }

    private async Task<string> GenerateVerificationCodeAsync()
    {
        for (var attempt = 0; attempt < 5; attempt++)
        {
            var candidate = Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();
            if (!await _db.Diplomas.AnyAsync(d => d.VerificationCode == candidate))
                return candidate;
        }
        // Extremely unlikely; fall back to a full guid (still unique).
        return Guid.NewGuid().ToString("N").ToUpperInvariant();
    }

    private static string BranchCode(Branch branch) => branch.City switch
    {
        "Timișoara" => "TM",
        "Arad" => "AR",
        "Oradea" => "OR",
        "Satu Mare" => "SM",
        _ => new string(branch.City.Where(char.IsLetter).Take(2).ToArray()).ToUpperInvariant()
    };
}
