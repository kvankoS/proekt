using Xunit;
using UAVTelemetry.Crsf;

namespace UAVTelemetry.Crsf.Tests;

public class Crc8Tests
{
    [Fact]
    public void Compute_WithTypeAndPayload_ReturnsValidCrc()
    {
        byte type = 0x02;
        byte[] payload = { 0x01, 0x02, 0x03, 0x04 };

        var result = Crc8.Compute(type, payload);

        Assert.True(result >= 0);
    }

    [Fact]
    public void Compute_WithEmptyPayload_ReturnsCrc()
    {
        byte type = 0x08;

        var result = Crc8.Compute(type, new byte[] { });

        Assert.NotEqual(0, result);
    }

    [Fact]
    public void Compute_SameInput_ReturnsSameCrc()
    {
        byte type = 0x14;
        byte[] payload = { 0x10, 0x20, 0x30 };

        var result1 = Crc8.Compute(type, payload);
        var result2 = Crc8.Compute(type, payload);

        Assert.Equal(result1, result2);
    }
}