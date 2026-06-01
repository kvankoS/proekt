using Xunit;
using System.Collections.Generic;
using UAVTelemetry.Crsf;

namespace UAVTelemetry.Crsf.Tests;

public class CrsfFrameParserTests
{
    private byte[] BuildFrame(CrsfFrameType type, byte[] payload)
    {
        int len = 2 + payload.Length;
        var frame = new List<byte> { 0xC8, (byte)len, (byte)type };
        frame.AddRange(payload);
        frame.Add(Crc8.Compute((byte)type, payload));
        return frame.ToArray();
    }

    [Fact]
    public void Parse_SingleValidFrame_CallsOnFrame()
    {
        var parser = new CrsfFrameParser();
        var frames = new List<CrsfFrame>();

        var frameBytes = BuildFrame(CrsfFrameType.Gps, new byte[] { 0x01, 0x02, 0x03 });

        parser.Feed(frameBytes, f => frames.Add(f));

        Assert.Single(frames);
        Assert.Equal(CrsfFrameType.Gps, frames[0].Type);
    }

    [Fact]
    public void Parse_SplitFrame_CallsOnFrame()
    {
        var parser = new CrsfFrameParser();
        var frames = new List<CrsfFrame>();

        var fullFrame = BuildFrame(CrsfFrameType.BatterySensor, new byte[] { 0x05, 0x06 });
        var firstHalf = fullFrame[..^5];
        var secondHalf = fullFrame[^5..];

        parser.Feed(firstHalf, f => frames.Add(f));
        Assert.Empty(frames);

        parser.Feed(secondHalf, f => frames.Add(f));
        Assert.Single(frames);
    }

    [Fact]
    public void Parse_GarbageBeforeFrame_StillParses()
    {
        var parser = new CrsfFrameParser();
        var frames = new List<CrsfFrame>();

        var garbage = new byte[] { 0xFF, 0x00, 0xFF, 0x00 };
        var validFrame = BuildFrame(CrsfFrameType.Attitude, new byte[] { 0x10, 0x20 });

        var combined = new byte[garbage.Length + validFrame.Length];
        garbage.CopyTo(combined, 0);
        validFrame.CopyTo(combined, garbage.Length);

        parser.Feed(combined, f => frames.Add(f));

        Assert.Single(frames);
    }

    [Fact]
    public void Parse_InvalidCrc_NoFrame()
    {
        var parser = new CrsfFrameParser();
        var frames = new List<CrsfFrame>();

        var frame = BuildFrame(CrsfFrameType.LinkStatistics, new byte[] { 0x01 });
        frame[^1] ^= 0xFF;

        parser.Feed(frame, f => frames.Add(f));

        Assert.Empty(frames);
    }

    [Fact]
    public void Parse_TwoFramesInOneFeed_BothDetected()
    {
        var parser = new CrsfFrameParser();
        var frames = new List<CrsfFrame>();

        var frame1 = BuildFrame(CrsfFrameType.Gps, new byte[] { 0x11 });
        var frame2 = BuildFrame(CrsfFrameType.FlightMode, new byte[] { 0x22 });

        var combined = new byte[frame1.Length + frame2.Length];
        frame1.CopyTo(combined, 0);
        frame2.CopyTo(combined, frame1.Length);

        parser.Feed(combined, f => frames.Add(f));

        Assert.Equal(2, frames.Count);
    }

    [Fact]
    public void Reset_ClearsBuffer()
    {
        var parser = new CrsfFrameParser();
        var frames = new List<CrsfFrame>();

        var partialFrame = new byte[] { 0xC8, 0x05 };
        parser.Feed(partialFrame, f => frames.Add(f));

        parser.Reset();

        var fullFrame = BuildFrame(CrsfFrameType.Gps, new byte[] { 0x01 });
        parser.Feed(fullFrame, f => frames.Add(f));

        Assert.Single(frames);
    }
}