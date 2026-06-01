using UAVTelemetry.Shared.Dtos;

namespace UAVTelemetry.Application.Abstractions;

public interface IAuthService
{
    Task<AuthResponseDto?> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto?> RefreshAsync(RefreshRequestDto refreshRequestDto);
    Task LogoutAsync(string refreshToken);
}