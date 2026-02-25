using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Logging;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TaskHabitTracker.Api.Data;
using TaskHabitTracker.Api.Models;
using TaskHabitTracker.Api.Services.Interfaces;

namespace TaskHabitTracker.Api.Services;

public class AuthService( AppDbContext context, IConfiguration config, ILogger<AuthService> logger) : IAuthService
{
    private readonly AppDbContext _context = context;
    private readonly IConfiguration _config = config;
    private readonly ILogger<AuthService> _logger = logger;

    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Issuer"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<string> RegisterAsync(string email, string password, string name)
    {
        _logger.LogInformation("Register attempt for Email {Email}", email);

        if (await _context.Users.AnyAsync(u => u.Email == email))
        {
            _logger.LogWarning("Registration failed. Email already exists: {Email}", email);
            throw new Exception("Email already exists");
        }

        var user = new User
        {
            Email = email,
            Name = name,
            PasswordHash = HashPassword(password)
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        _logger.LogInformation("User registered successfully. UserId {UserId}", user.Id);
        return GenerateJwtToken(user);
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        _logger.LogInformation("Login attempt for Email {Email}", email);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

        if (user == null)
        {
            _logger.LogWarning("Login failed. Email not found: {Email}", email);
            return null;
        }

        if (user.PasswordHash != HashPassword(password))
        {
            _logger.LogWarning("Login failed. Invalid password for Email {Email}", email);
            return null;
        }

        _logger.LogInformation("Login successful. UserId {UserId}", user.Id);
        return GenerateJwtToken(user);
    }
}