using Microsoft.AspNetCore.Identity;

namespace UAVTelemetry.Domain;

public class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Pilot;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public enum UserRole
{
    Pilot = 0,
    Technician = 1,
    Administrator = 2
}