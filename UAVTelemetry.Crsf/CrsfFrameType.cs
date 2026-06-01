namespace UAVTelemetry.Crsf;

public enum CrsfFrameType : byte
{
    Gps = 0x02,
    Variometer = 0x07,
    BatterySensor = 0x08,
    BaroAltitude = 0x09,
    LinkStatistics = 0x14,
    Attitude = 0x1E,
    FlightMode = 0x21,
    DeviceInfo = 0x29
}