using Microsoft.AspNetCore.Mvc;
using MockBankingApplication.Auth.Services;

namespace MockBankingApplication.Auth.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    // 🌟 Injecting our clean new UserService layer
    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        var success = await _userService.RegisterUserAsync(request.Username, request.Password);
        if (!success)
        {
            return BadRequest("Username is already taken.");
        }

        return Ok(new { message = "Registration successful!" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var token = await _userService.LoginAsync(request.Username, request.Password);
        if (token == null)
        {
            return Unauthorized("Invalid username or password.");
        }

        return Ok(new { token });
    }

    public record RegisterRequest(string Username, string Password);
    public record LoginRequest(string Username, string Password);
}