using UAVTelemetry.Domain;

namespace UAVTelemetry.Application.Abstractions;

public interface IJwtTokenService
{
    string GenerateAccessToken(ApplicationUser user);
    string GenerateRefreshToken();
}