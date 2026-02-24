namespace TaskHabitTracker.Api.Services.Interfaces;

public interface IAuthService
{
    Task<string> RegisterAsync(string email, string password, string name);
    Task<string?> LoginAsync(string email, string password);
}