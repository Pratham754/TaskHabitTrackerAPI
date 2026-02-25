using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TaskHabitTracker.Api.Data;
using TaskHabitTracker.Api.Models;
using TaskHabitTracker.Api.Services.Interfaces;
using TaskHabitTracker.Api.DTOs.Tasks;
using TaskHabitTracker.Api.DTOs.Habits;

namespace TaskHabitTracker.Api.Services;

public class TrackerService( AppDbContext context, ILogger<TrackerService> logger) : ITrackerService
{
    private readonly AppDbContext _context = context;
    private readonly ILogger<TrackerService> _logger = logger;

    public async Task<TaskResponseDto> CreateTaskAsync(int userId, string title)
    {
        _logger.LogInformation("Creating task for UserId {UserId}", userId);

        var task = new TaskItem
        {
            Title = title,
            UserId = userId
        };

        _context.Tasks.Add(task);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Task created successfully. TaskId {TaskId}, UserId {UserId}", task.Id, userId);

        return new TaskResponseDto
        {
            Id = task.Id,
            Title = task.Title,
            IsCompleted = task.IsCompleted
        };
    }

    public async Task<List<TaskResponseDto>> GetTasksAsync(int userId)
    {
        _logger.LogInformation("Fetching tasks for UserId {UserId}", userId);

        var tasks = await _context.Tasks.Where(t => t.UserId == userId).ToListAsync();

        return tasks.Select(t => new TaskResponseDto
        {
            Id = t.Id,
            Title = t.Title,
            IsCompleted = t.IsCompleted
        }).ToList();
    }

    public async Task CompleteTaskAsync(int userId, int taskId)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task == null)
        {
            _logger.LogWarning("Task not found while completing. UserId {UserId}, TaskId {TaskId}", userId, taskId);
            throw new Exception("Task not found");
        }

        task.IsCompleted = true;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Task marked as completed. UserId {UserId}, TaskId {TaskId}", userId, taskId);
    }

    public async Task DeleteTaskAsync(int userId, int taskId)
    {
        var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.UserId == userId);

        if (task == null)
        {
            _logger.LogWarning("Task not found while deleting. UserId {UserId}, TaskId {TaskId}", userId, taskId);
            throw new Exception("Task not found");
        }

        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Task deleted successfully. UserId {UserId}, TaskId {TaskId}", userId, taskId);
    }

    public async Task<HabitResponseDto> CreateHabitAsync(int userId, string name)
    {
        _logger.LogInformation("Creating habit for UserId {UserId}", userId);

        var habit = new Habit
        {
            Name = name,
            UserId = userId,
            CurrentStreak = 0
        };

        _context.Habits.Add(habit);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Habit created successfully. HabitId {HabitId}, UserId {UserId}", habit.Id, userId);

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
        _logger.LogInformation("Fetching habits for UserId {UserId}", userId);

        var habits = await _context.Habits.Where(h => h.UserId == userId).ToListAsync();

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
        var habit = await _context.Habits.FirstOrDefaultAsync(h => h.Id == habitId && h.UserId == userId);

        if (habit == null)
        {
            _logger.LogWarning("Habit not found while logging. UserId {UserId}, HabitId {HabitId}", userId, habitId);
            return;
        }

        var today = date.Date;
        var lastCompletion = habit.LastCompletedAt?.Date;

        if (lastCompletion == today)
        {
            _logger.LogInformation("Habit already logged today. UserId {UserId}, HabitId {HabitId}", userId, habitId);
            return;
        }

        if (lastCompletion == today.AddDays(-1)) { habit.CurrentStreak++; }
        else { habit.CurrentStreak = 1; }

        habit.LastCompletedAt = today;

        _context.HabitLogs.Add(new HabitLog
        {
            HabitId = habitId,
            Date = date
        });

        await _context.SaveChangesAsync();

        _logger.LogInformation("Habit logged successfully. UserId {UserId}, HabitId {HabitId}, CurrentStreak {Streak}",userId, habitId, habit.CurrentStreak);
    }
}