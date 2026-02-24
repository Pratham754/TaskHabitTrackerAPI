using Microsoft.EntityFrameworkCore;
using TaskHabitTracker.Api.Data;
using TaskHabitTracker.Api.Models;

namespace TaskHabitTracker.Api.Services;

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

public class TrackerService(AppDbContext context) : ITrackerService
{
    public async Task<TaskItem> CreateTaskAsync(int userId, string title)
    {
        var task = new TaskItem { Title = title, UserId = userId };
        context.Tasks.Add(task);
        await context.SaveChangesAsync();
        return task;
    }

    public Task<List<TaskItem>> GetTasksAsync(int userId) =>
        context.Tasks.Where(t => t.UserId == userId).ToListAsync();

    public async Task CompleteTaskAsync(int userId, int taskId)
    {
        var task = await context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId)
                   ?? throw new Exception("Task not found");
        task.IsCompleted = true;
        await context.SaveChangesAsync();
    }

    public async Task DeleteTaskAsync(int userId, int taskId)
    {
        var task = await context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId)
                   ?? throw new Exception("Task not found");
        context.Tasks.Remove(task);
        await context.SaveChangesAsync();
    }

    public async Task<Habit> CreateHabitAsync(int userId, string name)
    {
        var habit = new Habit { Name = name, UserId = userId, CurrentStreak = 0 };
        context.Habits.Add(habit);
        await context.SaveChangesAsync();
        return habit;
    }

    public Task<List<Habit>> GetHabitsAsync(int userId) =>
        context.Habits.Include(h => h.Logs).Where(h => h.UserId == userId).ToListAsync();

    public async Task LogHabitAsync(int userId, int habitId, DateTime date)
    {
        var habit = await context.Habits.FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId);
        if (habit == null) return;

        var today = date.Date;
        var lastCompletion = habit.LastCompletedAt?.Date;

        // 1. If already logged today, do nothing (prevents double-counting)
        if (lastCompletion == today) return;

        // 2. Streak Calculation Logic
        if (lastCompletion == today.AddDays(-1)) 
        { 
            // If they did it yesterday, streak continues
            habit.CurrentStreak++; 
        }
        else 
        { 
            // If they missed a day or this is their first time, streak is 1
            habit.CurrentStreak = 1; 
        }

        habit.LastCompletedAt = today;
        
        // 3. Add to the permanent history log
        context.HabitLogs.Add(new HabitLog { HabitId = habitId, Date = date });
        await context.SaveChangesAsync();
    }
}