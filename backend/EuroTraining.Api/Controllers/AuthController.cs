using EuroTraining.Api.Data;
using EuroTraining.Api.Dtos;
using EuroTraining.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EuroTraining.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly JwtTokenService _jwtService;
    private readonly CurrentUser _currentUser;

    public AuthController(AppDbContext db, JwtTokenService jwtService, CurrentUser currentUser)
    {
        _db = db;
        _jwtService = jwtService;
        _currentUser = currentUser;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Unauthorized(new ProblemDetails { Title = "Email sau parolă incorectă.", Status = 401 });

        var (token, expiresAt) = _jwtService.GenerateToken(user);

        return Ok(new AuthResponseDto(
            token,
            expiresAt,
            new UserInfoDto(user.Id, user.FullName, user.Email, user.Role.ToString(), user.BranchId)
        ));
    }

    [HttpGet("me")]
    [Authorize(Policy = "AdminOrOperator")]
    public async Task<ActionResult<UserInfoDto>> Me()
    {
        var userId = _currentUser.Id;
        if (userId == null) return Unauthorized();

        var user = await _db.Users.FindAsync(userId);
        if (user == null) return Unauthorized();

        return Ok(new UserInfoDto(user.Id, user.FullName, user.Email, user.Role.ToString(), user.BranchId));
    }
}
