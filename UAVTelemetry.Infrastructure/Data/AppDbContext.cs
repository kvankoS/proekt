using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UAVTelemetry.Domain;

namespace UAVTelemetry.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Session> Sessions { get; set; }
    public DbSet<TelemetrySample> TelemetrySamples { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<PortConfiguration> PortConfigurations { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Session>().HasIndex(s => s.PilotId);
        builder.Entity<Session>().HasIndex(s => s.StartedAt);
        builder.Entity<TelemetrySample>().HasIndex(s => s.SessionId);
        builder.Entity<RefreshToken>().HasIndex(rt => rt.Token).IsUnique();

        builder.Entity<PortConfiguration>()
            .HasData(new PortConfiguration { Id = 1, PortName = "SIMULATOR", BaudRate = 400000, AutoConnect = true });
    }
}