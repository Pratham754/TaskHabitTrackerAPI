using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskHabitTracker.Api.Services;
using TaskHabitTracker.Api.Services.Interfaces;
using TaskHabitTracker.Api.DTOs.Auth;
using TaskHabitTracker.Api.DTOs.Tasks;
using TaskHabitTracker.Api.DTOs.Habits;

namespace TaskHabitTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto req)
    {
        try
        {
            var token = await authService.RegisterAsync(req.Email, req.Password, req.Name);
            return Ok(new AuthResponseDto { Token = token });
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto req)
    {
        var token = await authService.LoginAsync(req.Email, req.Password);
        if (token == null) return Unauthorized();

        return Ok(new AuthResponseDto { Token = token });
    }
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController(ITrackerService tracker) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto req)
    {
        var response = await tracker.CreateTaskAsync(UserId, req.Title);
        return Ok(response);
    }
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var response = await tracker.GetTasksAsync(UserId);
        return Ok(response);
    }
    [HttpPut("{id}/complete")] public async Task<IActionResult> Complete(int id) { await tracker.CompleteTaskAsync(UserId, id); return Ok(); }
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await tracker.DeleteTaskAsync(UserId, id); return Ok(); }
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HabitController(ITrackerService tracker) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHabitDto req)
    {
        var response = await tracker.CreateHabitAsync(UserId, req.Name);
        return Ok(response);
    }
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var response = await tracker.GetHabitsAsync(UserId);
        return Ok(response);
    }
    [HttpPost("{id}/log")]
    public async Task<IActionResult> Log(int id)
    {
        await tracker.LogHabitAsync(UserId, id, DateTime.UtcNow);
        return Ok();
    }
}