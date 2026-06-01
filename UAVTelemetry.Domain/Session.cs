using System;
using System.Collections.Generic;

namespace UAVTelemetry.Domain;

public class Session
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "";
    public Guid? PilotId { get; set; }
    public string DroneInventoryNumber { get; set; } = "";
    public DateTime StartedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EndedAt { get; set; }
    public string SourcePort { get; set; } = "";
    public int BaudRate { get; set; } = 400000;
    public int SampleCount { get; set; }
    public int DurationSeconds { get; set; }
    public string? Notes { get; set; }

    public virtual ICollection<TelemetrySample> TelemetrySamples { get; set; } = new List<TelemetrySample>();

    public void Complete(int sampleCount)
    {
        EndedAt = DateTime.UtcNow;
        SampleCount = sampleCount;
        DurationSeconds = (int)(EndedAt.Value - StartedAt).TotalSeconds;
    }
}