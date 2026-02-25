using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using TaskHabitTracker.Api.Services.Interfaces;
using TaskHabitTracker.Api.DTOs.Auth;
using TaskHabitTracker.Api.DTOs.Tasks;
using TaskHabitTracker.Api.DTOs.Habits;

namespace TaskHabitTracker.Api.Controllers;

#region AuthController

[ApiController]
[Route("api/[controller]")]
public class AuthController(IAuthService authService, ILogger<AuthController> logger) : ControllerBase
{
    private readonly IAuthService _authService = authService;
    private readonly ILogger<AuthController> _logger = logger;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequestDto req)
    {
        _logger.LogInformation("Register endpoint called for Email {Email}", req.Email);

        try
        {
            var token = await _authService.RegisterAsync(req.Email, req.Password, req.Name);
            return Created("", new AuthResponseDto { Token = token }); // 201
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Registration failed for Email {Email}", req.Email);
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto req)
    {
        _logger.LogInformation("Login endpoint called for Email {Email}", req.Email);
        var token = await _authService.LoginAsync(req.Email, req.Password);

        if (token == null)
        {
            _logger.LogWarning("Unauthorized login attempt for Email {Email}", req.Email);
            return Unauthorized();
        }

        return Ok(new AuthResponseDto { Token = token });
    }
}

#endregion

#region TaskController

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TaskController(ITrackerService tracker, ILogger<TaskController> logger) : ControllerBase
{
    private readonly ITrackerService _tracker = tracker;
    private readonly ILogger<TaskController> _logger = logger;

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto req)
    {
        _logger.LogInformation("Create task endpoint called by UserId {UserId}", UserId);
        var response = await _tracker.CreateTaskAsync(UserId, req.Title);
        return Created("", response); // 201
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        _logger.LogInformation("Get tasks endpoint called by UserId {UserId}", UserId);
        var response = await _tracker.GetTasksAsync(UserId);
        return Ok(response);
    }

    [HttpPut("{id}/complete")]
    public async Task<IActionResult> Complete(int id)
    {
        _logger.LogInformation("Complete task endpoint called. UserId {UserId}, TaskId {TaskId}", UserId, id);
        await _tracker.CompleteTaskAsync(UserId, id);
        return NoContent(); // 204
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        _logger.LogInformation("Delete task endpoint called. UserId {UserId}, TaskId {TaskId}", UserId, id);
        await _tracker.DeleteTaskAsync(UserId, id);
        return NoContent(); // 204
    }
}

#endregion

#region HabitController

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class HabitController(ITrackerService tracker, ILogger<HabitController> logger) : ControllerBase
{
    private readonly ITrackerService _tracker = tracker;
    private readonly ILogger<HabitController> _logger = logger;

    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateHabitDto req)
    {
        _logger.LogInformation("Create habit endpoint called by UserId {UserId}", UserId);
        var response = await _tracker.CreateHabitAsync(UserId, req.Name);
        return Created("", response); // 201
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        _logger.LogInformation("Get habits endpoint called by UserId {UserId}", UserId);
        var response = await _tracker.GetHabitsAsync(UserId);
        return Ok(response);
    }

    [HttpPost("{id}/log")]
    public async Task<IActionResult> Log(int id)
    {
        _logger.LogInformation("Log habit endpoint called. UserId {UserId}, HabitId {HabitId}", UserId, id);
        await _tracker.LogHabitAsync(UserId, id, DateTime.UtcNow);
        return NoContent(); // 204
    }
}

#endregion