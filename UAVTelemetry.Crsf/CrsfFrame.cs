using System;

namespace UAVTelemetry.Crsf;

public readonly struct CrsfFrame
{
    public CrsfFrameType Type { get; }
    public byte[] Payload { get; }

    public CrsfFrame(CrsfFrameType type, byte[] payload)
    {
        Type = type;
        Payload = payload;
    }
}