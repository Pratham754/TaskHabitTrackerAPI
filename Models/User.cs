namespace TaskHabitTracker.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
    public List<TaskItem> Tasks { get; set; } = new();
    public List<Habit> Habits { get; set; } = new();
}