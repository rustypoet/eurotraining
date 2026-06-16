using EuroTraining.Api.Data;
using EuroTraining.Api.Domain;
using EuroTraining.Api.Domain.Entities;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/admin/vouchers")]
[Authorize(Policy = "AdminOrOperator")]
public class AdminVouchersController : ControllerBase
{
    private const string CodeAlphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789"; // no ambiguous chars

    private readonly AppDbContext _db;

    public AdminVouchersController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<VoucherDto>>> GetVouchers()
    {
        var vouchers = await _db.Vouchers.OrderByDescending(v => v.Id).ToListAsync();
        return vouchers.Select(Map).ToList();
    }

    // Generate one or more unique campaign codes (MCR-03).
    [HttpPost]
    public async Task<ActionResult<List<VoucherDto>>> GenerateVouchers([FromBody] VoucherCreateDto dto)
    {
        var existing = await _db.Vouchers.Select(v => v.Code).ToListAsync();
        var taken = new HashSet<string>(existing, StringComparer.OrdinalIgnoreCase);

        var created = new List<Voucher>();
        var prefix = string.IsNullOrWhiteSpace(dto.Prefix)
            ? string.Empty
            : dto.Prefix.Trim().ToUpperInvariant() + "-";

        for (var i = 0; i < dto.Count; i++)
        {
            string code;
            do
            {
                code = prefix + RandomCode(8);
            } while (taken.Contains(code));
            taken.Add(code);

            created.Add(new Voucher
            {
                Code = code,
                DiscountPercent = dto.DiscountPercent,
                Description = dto.Description,
                Status = VoucherStatus.Active,
                ExpiresAt = dto.ExpiresAt,
                MaxUses = dto.MaxUses,
                UsedCount = 0,
                CreatedAt = DateTime.UtcNow
            });
        }

        _db.Vouchers.AddRange(created);
        await _db.SaveChangesAsync();

        return Created("/api/admin/vouchers", created.Select(Map).ToList());
    }

    [HttpPost("{id:int}/disable")]
    public async Task<ActionResult<VoucherDto>> DisableVoucher(int id)
    {
        var voucher = await _db.Vouchers.FindAsync(id);
        if (voucher == null)
            return NotFound(new ProblemDetails { Title = "Voucherul nu a fost găsit.", Status = 404 });

        voucher.Status = VoucherStatus.Disabled;
        await _db.SaveChangesAsync();
        return Map(voucher);
    }

    private static string RandomCode(int length)
    {
        var bytes = System.Security.Cryptography.RandomNumberGenerator.GetBytes(length);
        var chars = new char[length];
        for (var i = 0; i < length; i++)
            chars[i] = CodeAlphabet[bytes[i] % CodeAlphabet.Length];
        return new string(chars);
    }

    private static VoucherDto Map(Voucher v) =>
        new VoucherDto(
            v.Id, v.Code, v.DiscountPercent, v.Description,
            v.Status.ToString(), VoucherPolicy.ForStatus(v.Status),
            v.ExpiresAt, v.MaxUses, v.UsedCount, v.CreatedAt
        );
}
