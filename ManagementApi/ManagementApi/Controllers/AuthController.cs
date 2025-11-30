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
    [AllowAnonymous] // Este endpoint es público
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var (success, token) = await _authService.LoginAsync(request.Email, request.Password);

        if (!success || token == null) return Unauthorized(new { message = "Credenciales inválidas" });

        return Ok(new LoginResponseDto(token));
    }
}
