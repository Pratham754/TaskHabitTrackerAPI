namespace TaskHabitTracker.Api.DTOs.Habits;

public class HabitResponseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int CurrentStreak { get; set; }
    public DateTime? LastCompletedAt { get; set; }
}