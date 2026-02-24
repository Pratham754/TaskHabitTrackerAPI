namespace TaskHabitTracker.Api.Services.Interfaces;

using TaskHabitTracker.Api.Models;

public interface ITrackerService
{
    Task<TaskItem> CreateTaskAsync(int userId, string title);
    Task<List<TaskItem>> GetTasksAsync(int userId);
    Task CompleteTaskAsync(int userId, int taskId);
    Task DeleteTaskAsync(int userId, int taskId);

    Task<Habit> CreateHabitAsync(int userId, string name);
    Task<List<Habit>> GetHabitsAsync(int userId);
    Task LogHabitAsync(int userId, int habitId, DateTime date);
}