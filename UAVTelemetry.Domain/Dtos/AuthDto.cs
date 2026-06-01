namespace UAVTelemetry.Shared.Dtos;

public class LoginDto
{
    public string Username { get; set; } = "";
    public string Password { get; set; } = "";
}

public class RefreshRequestDto
{
    public string RefreshToken { get; set; } = "";
}

public class AuthResponseDto
{
    public string AccessToken { get; set; } = "";
    public string RefreshToken { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "";
}