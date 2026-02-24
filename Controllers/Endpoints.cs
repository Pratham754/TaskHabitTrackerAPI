using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskHabitTracker.Api.Services;

namespace TaskHabitTracker.Api.Controllers;

public record RegisterRequest(string Email, string Password, string Name);
public record LoginRequest(string Email, string Password);
public record CreateRequest(string Name);

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest req)
    {
        try 
        { 
            var token = await authService.RegisterAsync(req.Email, req.Password, req.Name);
            return Ok(new { token }); 
        }
        catch (Exception ex) { return BadRequest(ex.Message); }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest req)
    {
        var token = await authService.LoginAsync(req.Email, req.Password);
        return token == null ? Unauthorized() : Ok(new { token });
    }
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController(ITrackerService tracker) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost] public async Task<IActionResult> Create([FromBody] CreateRequest req) => Ok(await tracker.CreateTaskAsync(UserId, req.Name));
    [HttpGet] public async Task<IActionResult> Get() => Ok(await tracker.GetTasksAsync(UserId));
    [HttpPut("{id}/complete")] public async Task<IActionResult> Complete(int id) { await tracker.CompleteTaskAsync(UserId, id); return Ok(); }
    [HttpDelete("{id}")] public async Task<IActionResult> Delete(int id) { await tracker.DeleteTaskAsync(UserId, id); return Ok(); }
}

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HabitController(ITrackerService tracker) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost] public async Task<IActionResult> Create([FromBody] CreateRequest req) => Ok(await tracker.CreateHabitAsync(UserId, req.Name));
    [HttpGet] public async Task<IActionResult> Get() => Ok(await tracker.GetHabitsAsync(UserId));
    
    [HttpPost("{id}/log")] 
    public async Task<IActionResult> Log(int id) 
    { 
        // We pass UTC now to the service to handle the streak calculation
        await tracker.LogHabitAsync(UserId, id, DateTime.UtcNow); 
        return Ok(); 
    }
}