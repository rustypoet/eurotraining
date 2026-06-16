using System.Globalization;
using System.Text;
using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/reports")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminReportsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminReportsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("financial")]
    public async Task<ActionResult<FinancialReportDto>> GetFinancial()
    {
        // Pull installments with branch + course via PaymentPlan -> Enrollment -> CourseSeries.
        var rows = await _db.Installments
            .Select(i => new
            {
                i.Amount,
                i.Status,
                i.PaidAt,
                BranchName = i.PaymentPlan.Enrollment.CourseSeries.Branch.Name,
                CourseName = i.PaymentPlan.Enrollment.CourseSeries.Course.Name
            })
            .ToListAsync();

        var totalCollected = rows
            .Where(r => r.Status == InstallmentStatus.Paid)
            .Sum(r => r.Amount);

        var totalOutstanding = rows
            .Where(r => r.Status != InstallmentStatus.Paid)
            .Sum(r => r.Amount);

        var paidInstallments = rows.Count(r => r.Status == InstallmentStatus.Paid);
        var overdueInstallments = rows.Count(r => r.Status == InstallmentStatus.Overdue);

        var revenueByBranch = rows
            .GroupBy(r => r.BranchName)
            .Select(g => new RevenueByBranchDto(
                g.Key,
                g.Where(r => r.Status == InstallmentStatus.Paid).Sum(r => r.Amount),
                g.Where(r => r.Status != InstallmentStatus.Paid).Sum(r => r.Amount)
            ))
            .OrderByDescending(b => b.Collected)
            .ToList();

        var revenueByCourse = rows
            .GroupBy(r => r.CourseName)
            .Select(g => new RevenueByCourseDto(
                g.Key,
                g.Where(r => r.Status == InstallmentStatus.Paid).Sum(r => r.Amount),
                g.Where(r => r.Status != InstallmentStatus.Paid).Sum(r => r.Amount)
            ))
            .OrderByDescending(c => c.Collected)
            .Take(10)
            .ToList();

        // Last 12 months (current month inclusive), collected per month from PaidAt.
        var now = DateTime.UtcNow;
        var firstMonth = new DateTime(now.Year, now.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-11);

        var paidByMonth = rows
            .Where(r => r.Status == InstallmentStatus.Paid && r.PaidAt.HasValue)
            .GroupBy(r => r.PaidAt!.Value.ToString("yyyy-MM", CultureInfo.InvariantCulture))
            .ToDictionary(g => g.Key, g => g.Sum(r => r.Amount));

        var revenueByMonth = new List<RevenueByMonthDto>();
        for (var i = 0; i < 12; i++)
        {
            var month = firstMonth.AddMonths(i);
            var key = month.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            revenueByMonth.Add(new RevenueByMonthDto(
                key,
                paidByMonth.TryGetValue(key, out var sum) ? sum : 0m
            ));
        }

        return Ok(new FinancialReportDto(
            revenueByBranch,
            revenueByMonth,
            revenueByCourse,
            totalCollected,
            totalOutstanding,
            paidInstallments,
            overdueInstallments
        ));
    }

    [HttpGet("enrollments")]
    public async Task<ActionResult<EnrollmentReportDto>> GetEnrollments()
    {
        var rows = await _db.Enrollments
            .Select(e => new
            {
                e.Status,
                BranchName = e.CourseSeries.Branch.Name,
                Domain = e.CourseSeries.Course.Domain
            })
            .ToListAsync();

        var byStatus = rows
            .GroupBy(r => r.Status)
            .Select(g => new EnrollmentByStatusDto(
                g.Key.ToString(),
                Labels.ForEnrollmentStatus(g.Key),
                g.Count()
            ))
            .OrderByDescending(s => s.Count)
            .ToList();

        var byBranch = rows
            .GroupBy(r => r.BranchName)
            .Select(g => new EnrollmentByBranchDto(g.Key, g.Count()))
            .OrderByDescending(b => b.Count)
            .ToList();

        var byDomain = rows
            .GroupBy(r => r.Domain)
            .Select(g => new EnrollmentByDomainDto(
                g.Key.ToString(),
                Labels.ForDomain(g.Key),
                g.Count()
            ))
            .OrderByDescending(d => d.Count)
            .ToList();

        var totalStudents = await _db.Students.CountAsync();

        return Ok(new EnrollmentReportDto(byStatus, byBranch, byDomain, totalStudents));
    }

    [HttpGet("diplomas/export")]
    public async Task<IActionResult> ExportDiplomas()
    {
        var diplomas = await _db.Diplomas
            .Include(d => d.Student)
            .Include(d => d.Course)
            .Include(d => d.Branch)
            .OrderBy(d => d.IssuedAt)
            .ThenBy(d => d.Number)
            .ToListAsync();

        var sb = new StringBuilder();
        AppendCsvRow(sb, "Nr", "Serie", "Titular", "CNP", "Curs", "CodCOR", "Sucursala", "DataEmiterii");

        foreach (var d in diplomas)
        {
            AppendCsvRow(sb,
                d.Number,
                d.SeriesNumber,
                d.Student.FullName,
                d.Student.Cnp,
                d.Course.Name,
                d.CorCode ?? "",
                d.Branch.Name,
                d.IssuedAt.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
        }

        return CsvFile(sb, "registru-diplome-ANC.csv");
    }

    [HttpGet("financial/export")]
    public async Task<IActionResult> ExportFinancial()
    {
        var installments = await _db.Installments
            .Include(i => i.PaymentPlan)
                .ThenInclude(pp => pp.Enrollment)
                    .ThenInclude(e => e.Student)
            .Include(i => i.PaymentPlan)
                .ThenInclude(pp => pp.Enrollment)
                    .ThenInclude(e => e.CourseSeries)
                        .ThenInclude(s => s.Course)
            .Include(i => i.PaymentPlan)
                .ThenInclude(pp => pp.Enrollment)
                    .ThenInclude(e => e.CourseSeries)
                        .ThenInclude(s => s.Branch)
            .OrderBy(i => i.DueDate)
            .ToListAsync();

        var sb = new StringBuilder();
        AppendCsvRow(sb, "Student", "Curs", "Sucursala", "Rata", "Suma", "Scadent", "Status", "DataPlatii");

        foreach (var i in installments)
        {
            var enrollment = i.PaymentPlan.Enrollment;
            var rataLabel = i.Sequence == 0 ? "Avans" : $"Rata {i.Sequence}";
            AppendCsvRow(sb,
                enrollment.Student.FullName,
                enrollment.CourseSeries.Course.Name,
                enrollment.CourseSeries.Branch.Name,
                rataLabel,
                i.Amount.ToString("0.00", CultureInfo.InvariantCulture),
                i.DueDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                Labels.ForInstallmentStatus(i.Status),
                i.PaidAt.HasValue ? i.PaidAt.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : "");
        }

        return CsvFile(sb, "situatie-financiara.csv");
    }

    // --- CSV helpers ---

    private static void AppendCsvRow(StringBuilder sb, params string[] fields)
    {
        for (var i = 0; i < fields.Length; i++)
        {
            if (i > 0) sb.Append(';');
            sb.Append(QuoteCsv(fields[i]));
        }
        sb.Append("\r\n");
    }

    private static string QuoteCsv(string value)
    {
        value ??= "";
        var escaped = value.Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }

    private FileContentResult CsvFile(StringBuilder sb, string fileName)
    {
        var bom = new byte[] { 0xEF, 0xBB, 0xBF };
        var body = Encoding.UTF8.GetBytes(sb.ToString());
        var bytes = new byte[bom.Length + body.Length];
        Buffer.BlockCopy(bom, 0, bytes, 0, bom.Length);
        Buffer.BlockCopy(body, 0, bytes, bom.Length, body.Length);
        return File(bytes, "text/csv", fileName);
    }
}
