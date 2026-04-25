using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using SyriaTourism.API.Data;
using SyriaTourism.API.DTOs;
using SyriaTourism.API.Models;
using SyriaTourism.API.Services;

namespace SyriaTourism.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly SyriaTourismDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IConfiguration _config;

    public AuthController(SyriaTourismDbContext context, IJwtService jwtService, IConfiguration config)
    {
        _context = context;
        _jwtService = jwtService;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.Fail(
                string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));

     
        if (await _context.Users.AnyAsync(u => u.Email == dto.Email.ToLower()))
            return Conflict(ApiResponse<AuthResponseDto>.Fail("Email already registered"));

        if (await _context.Users.AnyAsync(u => u.Username == dto.Username.ToLower()))
            return Conflict(ApiResponse<AuthResponseDto>.Fail("Username already taken"));

        var user = new AppUser
        {
            Username = dto.Username.ToLower(),
            Email = dto.Email.ToLower(),
            PasswordHash = HashPassword(dto.Password),
            Role = "User"
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var token = _jwtService.GenerateToken(user);
        var expiryMinutes = int.Parse(_config["Jwt:ExpiryMinutes"] ?? "60");

        return Ok(ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
        }, "Registration successful"));
    }

    
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponseDto>>> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<AuthResponseDto>.Fail("Invalid request data"));

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == dto.Email.ToLower() && u.IsActive);

        if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            return Unauthorized(ApiResponse<AuthResponseDto>.Fail("Invalid email or password"));

        user.LastLoginAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        var token = _jwtService.GenerateToken(user);
        var expiryMinutes = int.Parse(_config["Jwt:ExpiryMinutes"] ?? "60");

        return Ok(ApiResponse<AuthResponseDto>.Ok(new AuthResponseDto
        {
            Token = token,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expiryMinutes)
        }, "Login successful"));
    }

    [HttpGet("profile")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<object>>> GetProfile()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Users.FindAsync(userId);

        if (user == null || !user.IsActive)
            return NotFound(ApiResponse<object>.Fail("User not found"));

        return Ok(ApiResponse<object>.Ok(new
        {
            user.Id,
            user.Username,
            user.Email,
            user.Role,
            user.CreatedAt,
            user.LastLoginAt
        }));
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<ActionResult<ApiResponse<string>>> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail(
                string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage))));

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var user = await _context.Users.FindAsync(userId);

        if (user == null)
            return NotFound(ApiResponse<string>.Fail("User not found"));

        if (!VerifyPassword(dto.CurrentPassword, user.PasswordHash))
            return BadRequest(ApiResponse<string>.Fail("Current password is incorrect"));

        user.PasswordHash = HashPassword(dto.NewPassword);
        await _context.SaveChangesAsync();

        return Ok(ApiResponse<string>.Ok("Password changed", "Password changed successfully"));
    }

    private static string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        
        var saltedPassword = password + "SyriaTourism_Salt_2024";
        var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(saltedPassword));
        return Convert.ToBase64String(bytes);
    }

    private static bool VerifyPassword(string password, string hash)
        => HashPassword(password) == hash;
}
