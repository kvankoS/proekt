using System;

namespace UAVTelemetry.Domain;

public class PortConfiguration
{
    public int Id { get; set; } = 1;
    public string PortName { get; set; } = "SIMULATOR";
    public int BaudRate { get; set; } = 400000;
    public bool AutoConnect { get; set; } = true;
    public DateTime? LastConnectedAt { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}