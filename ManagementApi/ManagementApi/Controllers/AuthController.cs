using ManagementApi.DTOs.Auth;
using ManagementApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ManagementApi.Controllers;

[ApiController]
[Route("management/v1/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        try
        {
            var origin = Request.Headers["Origin"].ToString();
            var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var method = Request.Method;
            var path = Request.Path;

            Console.WriteLine($"Login request: Origin={origin}, IP={remoteIp}, Method={method}, Path={path}");

            var (success, token) = await _authService.LoginAsync(request.Email, request.Password);

            if (!success || token == null)
                return Unauthorized(new { message = "Credenciales inválidas" });

            return Ok(new LoginResponseDto(token));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Login error: {ex}");
            return StatusCode(500, ex.Message);
        }
    }
}
