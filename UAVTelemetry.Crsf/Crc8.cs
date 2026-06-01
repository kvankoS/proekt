namespace UAVTelemetry.Crsf;

public static class Crc8
{
    private static readonly byte[] Table = new byte[256];

    static Crc8()
    {
        const byte poly = 0xD5;
        for (int i = 0; i < 256; i++)
        {
            byte crc = (byte)i;
            for (int j = 0; j < 8; j++)
                crc = (crc & 0x80) != 0 ? (byte)((crc << 1) ^ poly) : (byte)(crc << 1);
            Table[i] = crc;
        }
    }

    public static byte Compute(byte type, ReadOnlySpan<byte> payload)
    {
        byte crc = type;
        foreach (byte b in payload)
            crc = Table[(crc ^ b) & 0xFF];
        return crc;
    }

    public static byte Compute(ReadOnlySpan<byte> data)
    {
        byte crc = 0;
        foreach (byte b in data)
            crc = Table[(crc ^ b) & 0xFF];
        return crc;
    }
}