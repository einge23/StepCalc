namespace StepCalc.Protocol.Utilities;

public static class ByteUtils
{
    public static ushort ReadUInt16LittleEndian(ReadOnlySpan<byte> data, int offset)
    {
        EnsureLength(data, offset, 2);

        return (ushort)(data[offset] | (data[offset + 1] << 8));
    }

    public static ushort ReadUInt16BigEndian(ReadOnlySpan<byte> data, int offset)
    {
        EnsureLength(data, offset, 2);

        return (ushort)((data[offset] << 8) | data[offset + 1]);
    }

    public static int ReadUInt24BigEndian(ReadOnlySpan<byte> data, int offset)
    {
        EnsureLength(data, offset, 3);

        return (data[offset] << 16)
               | (data[offset + 1] << 8)
               | data[offset + 2];
    }

    public static int ReadUInt24LittleEndian(ReadOnlySpan<byte> data, int offset)
    {
        EnsureLength(data, offset, 3);

        return data[offset]
               | (data[offset + 1] << 8)
               | (data[offset + 2] << 16);
    }

    private static void EnsureLength(ReadOnlySpan<byte> data, int offset, int requiredLength)
    {
        if (offset < 0 || data.Length < offset + requiredLength)
        {
            throw new ArgumentOutOfRangeException(
                nameof(offset),
                $"Need {requiredLength} bytes at offset {offset}, but packet length is {data.Length}.");
        }
    }
}