using Microsoft.EntityFrameworkCore;
using TaskHabitTracker.Api.Data;
using TaskHabitTracker.Api.Models;
using TaskHabitTracker.Api.Services.Interfaces;
using TaskHabitTracker.Api.DTOs.Tasks;
using TaskHabitTracker.Api.DTOs.Habits;

namespace TaskHabitTracker.Api.Services;

public class TrackerService(AppDbContext context) : ITrackerService
{
    public async Task<TaskResponseDto> CreateTaskAsync(int userId, string title)
    {
        var task = new TaskItem { Title = title, UserId = userId };

        context.Tasks.Add(task);
        await context.SaveChangesAsync();

        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            IsCompleted = task.IsCompleted
        };
    }

    public async Task<List<TaskResponseDto>> GetTasksAsync(int userId)
    {
        var tasks = await context.Tasks
            .Where(t => t.UserId == userId)
            .ToListAsync();

        return tasks.Select(t => new TaskResponseDto
        {
            Id = t.Id,
            Title = t.Title,
            IsCompleted = t.IsCompleted
        }).ToList();
    }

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

    public async Task<HabitResponseDto> CreateHabitAsync(int userId, string name)
    {
        var habit = new Habit
        {
            Name = name,
            UserId = userId,
            CurrentStreak = 0
        };

        context.Habits.Add(habit);
        await context.SaveChangesAsync();

        return new HabitResponseDto
        {
            Id = habit.Id,
            Name = habit.Name,
            CurrentStreak = habit.CurrentStreak,
            LastCompletedAt = habit.LastCompletedAt
        };
    }

    public async Task<List<HabitResponseDto>> GetHabitsAsync(int userId)
    {
        var habits = await context.Habits
            .Where(h => h.UserId == userId)
            .ToListAsync();

        return habits.Select(h => new HabitResponseDto
        {
            Id = h.Id,
            Name = h.Name,
            CurrentStreak = h.CurrentStreak,
            LastCompletedAt = h.LastCompletedAt
        }).ToList();
    }

    public async Task LogHabitAsync(int userId, int habitId, DateTime date)
    {
        var habit = await context.Habits.FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId);
        if (habit == null) return;

        var today = date.Date;
        var lastCompletion = habit.LastCompletedAt?.Date;

        if (lastCompletion == today) return;

        if (lastCompletion == today.AddDays(-1)) { habit.CurrentStreak++; }
        else { habit.CurrentStreak = 1; }

        habit.LastCompletedAt = today;

        context.HabitLogs.Add(new HabitLog { HabitId = habitId, Date = date });
        await context.SaveChangesAsync();
    }
}