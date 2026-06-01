using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UAVTelemetry.Application.Abstractions;  // ← правильно: Abstractions, не Services
using UAVTelemetry.Shared.Dtos;

namespace UAVTelemetry.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;  // ← исправлено: подчеркивание в начале

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);
        if (result == null)
            return Unauthorized(new { message = "Неверный логин или пароль" });

        return Ok(result);
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequestDto refreshRequestDto)
    {
        var result = await _authService.RefreshAsync(refreshRequestDto);
        if (result == null)
            return Unauthorized(new { message = "Неверный refresh токен" });

        return Ok(result);
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout([FromBody] string refreshToken)
    {
        await _authService.LogoutAsync(refreshToken);
        return Ok(new { message = "Выход выполнен" });
    }
}