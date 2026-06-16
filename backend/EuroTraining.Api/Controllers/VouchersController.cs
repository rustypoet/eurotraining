using EuroTraining.Api.Data;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/vouchers")]
public class VouchersController : ControllerBase
{
    private readonly AppDbContext _db;

    public VouchersController(AppDbContext db)
    {
        _db = db;
    }

    // Public validation used by the enrollment form (always 200; valid:false if unusable).
    [HttpGet("{code}")]
    public async Task<ActionResult<VoucherValidationDto>> Validate(string code)
    {
        var normalized = code.Trim().ToUpperInvariant();
        var voucher = await _db.Vouchers.FirstOrDefaultAsync(v => v.Code == normalized);
        var (usable, message) = VoucherPolicy.Evaluate(voucher, DateOnly.FromDateTime(DateTime.UtcNow));

        return Ok(new VoucherValidationDto(
            usable,
            normalized,
            usable ? voucher!.DiscountPercent : 0,
            message
        ));
    }
}
