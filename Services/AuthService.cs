using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using TaskHabitTracker.Api.Data;
using TaskHabitTracker.Api.Models;

namespace TaskHabitTracker.Api.Services;

public interface IAuthService
{
    Task<string> RegisterAsync(string email, string password, string name);
    Task<string?> LoginAsync(string email, string password);
}

public class AuthService(AppDbContext context, IConfiguration config) : IAuthService
{
    private static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(bytes);
    }

    private string GenerateJwtToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        
        var claims = new[] {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email)
        };

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"], 
            audience: config["Jwt:Issuer"], 
            claims: claims, 
            expires: DateTime.UtcNow.AddHours(1), 
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<string> RegisterAsync(string email, string password, string name)
    {
        if (await context.Users.AnyAsync(u => u.Email == email)) 
            throw new Exception("Email already exists");
        
        var user = new User { Email = email,Name = name, PasswordHash = HashPassword(password) };
        
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return GenerateJwtToken(user);
    }

    public async Task<string?> LoginAsync(string email, string password)
    {
        var user = await context.Users.FirstOrDefaultAsync(u => u.Email == email);
        if (user == null || user.PasswordHash != HashPassword(password)) 
            return null;
        
        return GenerateJwtToken(user);
    }
}