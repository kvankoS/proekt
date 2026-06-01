using System;

namespace UAVTelemetry.Crsf;

public interface ICrsfFrameParser
{
    void Feed(ReadOnlySpan<byte> data, Action<CrsfFrame> onFrame);
    void Reset();
}

public class CrsfFrameParser : ICrsfFrameParser
{
    private readonly byte[] _buffer = new byte[256];
    private int _length = 0;
    private const byte Sync = 0xC8;

    public void Feed(ReadOnlySpan<byte> data, Action<CrsfFrame> onFrame)
    {
        if (_length + data.Length > _buffer.Length)
            ShiftBuffer();

        data.CopyTo(_buffer.AsSpan(_length));
        _length += data.Length;

        while (TryExtractFrame(out var frame))
            onFrame(frame);
    }

    public void Reset()
    {
        _length = 0;
        Array.Clear(_buffer, 0, _buffer.Length);
    }

    private bool TryExtractFrame(out CrsfFrame frame)
    {
        frame = default;

        int syncIdx = Array.IndexOf(_buffer, Sync, 0, _length);
        if (syncIdx < 0)
        {
            _length = 0;
            return false;
        }

        if (syncIdx > 0)
            ShiftLeft(syncIdx);

        if (_length < 4)
            return false;

        int len = _buffer[1];
        if (len < 2 || len > 62)
        {
            ShiftLeft(1);
            return false;
        }

        if (_length < 2 + len)
            return false;

        byte type = _buffer[2];
        var payload = _buffer.AsSpan(3, len - 2);
        byte crc = _buffer[2 + len - 1];

        if (Crc8.Compute(type, payload) != crc)
        {
            ShiftLeft(1);
            return false;
        }

        frame = new CrsfFrame((CrsfFrameType)type, payload.ToArray());
        ShiftLeft(2 + len);
        return true;
    }

    private void ShiftLeft(int count)
    {
        if (count >= _length)
        {
            _length = 0;
            return;
        }

        _buffer.AsSpan(count, _length - count).CopyTo(_buffer);
        _length -= count;
    }

    private void ShiftBuffer()
    {
        if (_length > 0)
            _buffer.AsSpan(0, _length).CopyTo(_buffer);
    }
}