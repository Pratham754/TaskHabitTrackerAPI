using System.Text.Json.Serialization;

namespace TaskHabitTracker.Api.Models;

public class HabitLog
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public int HabitId { get; set; }
    
    [JsonIgnore]
    public Habit Habit { get; set; } = null!;
}