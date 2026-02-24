using System.Text.Json.Serialization;

namespace TaskHabitTracker.Api.Models;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public bool IsCompleted { get; set; }
    public int UserId { get; set; }
    
    [JsonIgnore]
    public User User { get; set; } = null!;
}