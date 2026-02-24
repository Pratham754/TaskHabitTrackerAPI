using System.Text.Json.Serialization;

namespace TaskHabitTracker.Api.Models;

public class Habit
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int UserId { get; set; }
    public int CurrentStreak { get; set; } = 0;
    public DateTime? LastCompletedAt { get; set; }
    
    [JsonIgnore]
    public User User { get; set; } = null!;
    public List<HabitLog> Logs { get; set; } = new();
}