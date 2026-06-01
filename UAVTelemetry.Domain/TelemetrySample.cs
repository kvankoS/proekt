using System;

namespace UAVTelemetry.Domain;

public class TelemetrySample
{
    public long Id { get; set; }
    public Guid SessionId { get; set; }
    public DateTime Timestamp { get; set; }
    public int ElapsedMs { get; set; }

    // GPS
    public double? Altitude { get; set; }
    public double? VerticalSpeed { get; set; }
    public double? GroundSpeed { get; set; }  // ← это скорость
    public double? Heading { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public int? Satellites { get; set; }

    // Battery
    public double? BatteryVoltage { get; set; }  // ← это напряжение
    public double? BatteryCurrent { get; set; }
    public int? CapacityUsedMah { get; set; }
    public int? BatteryRemainingPct { get; set; }

    // Attitude
    public double? Pitch { get; set; }
    public double? Roll { get; set; }
    public double? Yaw { get; set; }

    // Link
    public int? RssiDbm { get; set; }
    public int? LinkQuality { get; set; }  // ← это качество сигнала
    public int? Snr { get; set; }

    // Flight
    public string? FlightMode { get; set; }
    public bool IsArmed { get; set; }

    // Вспомогательные свойства для удобства (не сохраняются в БД)
    public double? Speed => GroundSpeed;
    public double? Voltage => BatteryVoltage;
    public int? SignalQuality => LinkQuality;

    public virtual Session? Session { get; set; }
}